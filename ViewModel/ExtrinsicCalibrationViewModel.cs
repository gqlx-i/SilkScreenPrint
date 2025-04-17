using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace IModule.FDLPT.ViewModel
{
    public partial class ExtrinsicCalibrationViewModel : ObservableRecipient
    {
        private string _calibrationFilePath = Path.Combine(CommonInfo.CalibrationFileDirectory, "ExtrinsicData.json");
        #region ObservableProperty
        [ObservableProperty]
        private TableId _selectedTableId;
        [ObservableProperty]
        private TableSide _selectedTableSide;
        [ObservableProperty]
        private List<ObjectSelect<CameraId>> _cameras;

        /// <summary>
        /// 所选台盘变化
        /// </summary>
        /// <param name="value"></param>
        partial void OnSelectedTableIdChanged(TableId value)
        {
            //更新台盘外参
            GlobalService.CameraCalibrationData.CamToExtrinsicCalibration.TryGetValue(value, out var tableExtrinsicData);
            CurrentTableExtrinsicData = tableExtrinsicData;
            //更新台面外参
            CurrentTableExtrinsicData.TableSideExtrinsicDatas.TryGetValue(SelectedTableSide, out var tableSideExtrinsicData);
            CurrentTableSideExtrinsicData = tableSideExtrinsicData;
        }
        /// <summary>
        /// 所选台面变化
        /// </summary>
        /// <param name="value"></param>
        partial void OnSelectedTableSideChanging(TableSide value)
        {
            //更新台面外参
            CurrentTableExtrinsicData.TableSideExtrinsicDatas.TryGetValue(value, out var tableSideExtrinsicData);
            CurrentTableSideExtrinsicData = tableSideExtrinsicData;
            //更新相机组
            Cameras = CurrentTableSideExtrinsicData.CameraExtrinsicDatas.Select(o => new ObjectSelect<CameraId>(o.CameraId)).ToList();
        }

        [ObservableProperty]
        private TableExtrinsicData _currentTableExtrinsicData;
        [ObservableProperty]
        private TableSideExtrinsicData _currentTableSideExtrinsicData;
        #endregion

        public HWindow HWindow1 { get; set; }
        public HWindow HWindow2 { get; set; }
        public HWindow HWindow3 { get; set; }

        private List<HImage> HImages;

        //创建取消令牌
        private CancellationTokenSource cts = new CancellationTokenSource();
        public ExtrinsicCalibrationViewModel()
        {
            //更新当前台盘外参
            GlobalService.CameraCalibrationData.CamToExtrinsicCalibration.TryGetValue(SelectedTableId, out var tableExtrinsicData);
            CurrentTableExtrinsicData = tableExtrinsicData;
            //更新当前台面外参
            CurrentTableExtrinsicData.TableSideExtrinsicDatas.TryGetValue(SelectedTableSide, out var tableSideExtrinsicData);
            CurrentTableSideExtrinsicData = tableSideExtrinsicData;
            //更新相机组
            Cameras = CurrentTableSideExtrinsicData.CameraExtrinsicDatas.Select(o => new ObjectSelect<CameraId>(o.CameraId)).ToList();
        }

        #region Method
        /// <summary>
        /// 吸真空
        /// </summary>
        [RelayCommand]
        public void OpenVacuum()
        {
            try
            {
                // TODO: 实现吸真空控制
                LogManager.GetInstance().Log(ELogType.Info, "打开真空");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"吸真空失败: {ex.Message}");
                LogManager.GetInstance().Log(ELogType.Error, $"吸真空失败: {ex.Message}");
            }
        }
        /// <summary>
        /// 破真空
        /// </summary>
        [RelayCommand]
        public void CloseVacuum()
        {
            try
            {
                // TODO: 实现破真空控制
                LogManager.GetInstance().Log(ELogType.Debug, "关闭真空");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"破真空失败: {ex.Message}");
                LogManager.GetInstance().Log(ELogType.Error, $"破真空失败: {ex.Message}");
            }
        }
        /// <summary>
        /// 转动转台
        /// </summary>
        [RelayCommand]
        public void RotateTurntable()
        {
            try
            {
                // TODO: 实现转台控制
                LogManager.GetInstance().Log(ELogType.Debug, "转台旋转");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"转台旋转失败: {ex.Message}");
                LogManager.GetInstance().Log(ELogType.Error, $"转台旋转失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 开始采集数据
        /// </summary>
        /// <returns></returns>
        [RelayCommand]
        public async Task StartCapture()
        {
            try
            {
                if (CurrentTableSideExtrinsicData == null)
                {
                    MessageBox.Show("请先选择台面！");
                    return;
                }

                // 获取选中的相机
                var selectedCameras = Cameras.Where(c => c.IsChecked).ToList();
                if (!selectedCameras.Any())
                {
                    MessageBox.Show("请至少选择一个相机！");
                    return;
                }

                LogManager.GetInstance().Log(ELogType.Debug, $"开始采集，选中相机数量：{selectedCameras.Count}");

                var tasks = selectedCameras.Select(async camera =>
                {
                    try
                    {
                        // 检查是否取消
                        if (cts.Token.IsCancellationRequested)
                        {
                            LogManager.GetInstance().Log(ELogType.Info, $"相机 {camera.Obj} 采集已取消");
                            return;
                        }

                        LogManager.GetInstance().Log(ELogType.Debug, $"正在处理相机 {camera.Obj}");

                        // 获取当前相机的标定数据
                        var cameraData = CurrentTableSideExtrinsicData.CameraExtrinsicDatas.FirstOrDefault(o => o.CameraId == camera.Obj);
                        if (cameraData == null)
                        {
                            LogManager.GetInstance().Log(ELogType.Error, $"未找到相机 {camera.Obj} 的数据");
                            return;
                        }

                        // 同时获取图像点和物理坐标
                        var pointRC = await CaptureImagePoint(camera.Obj);
                        
                        // 检查是否取消
                        if (cts.Token.IsCancellationRequested) return;
                        
                        var pointXY = await GetCurrentPosition();

                        LogManager.GetInstance().Log(ELogType.Debug, 
                            $"相机 {camera.Obj} 获取数据：PointRC({pointRC.Row}, {pointRC.Column}), PointXY({pointXY.X}, {pointXY.Y}, {pointXY.R})");

                        // 创建新的标定点
                        var point = new CalibrationPoint
                        {
                            Index = cameraData.CalibrationPoints.Count + 1,
                            CaptureTime = DateTime.Now,
                            PointRC = pointRC,
                            PointXY = pointXY
                        };

                        // 在UI线程上添加数据
                        await Application.Current.Dispatcher.InvokeAsync(() =>
                        {
                            try
                            {
                                cameraData.CalibrationPoints.Add(point);
                                OnPropertyChanged(nameof(CurrentTableSideExtrinsicData));
                                LogManager.GetInstance().Log(ELogType.Debug,
                                    $"相机 {camera.Obj} 添加标定点 {point.Index} 成功");
                            }
                            catch (Exception ex)
                            {
                                LogManager.GetInstance().Log(ELogType.Error,
                                    $"相机 {camera.Obj} 添加标定点失败: {ex.Message}");
                                throw;
                            }
                        }, System.Windows.Threading.DispatcherPriority.Normal, cts.Token);
                    }
                    catch (OperationCanceledException)
                    {
                        LogManager.GetInstance().Log(ELogType.Info,
                            $"相机 {camera.Obj} 采集已取消");
                    }
                    catch (Exception ex)
                    {
                        LogManager.GetInstance().Log(ELogType.Error,
                            $"相机 {camera.Obj} 采集失败: {ex.Message}\n{ex.StackTrace}");
                        if (!cts.Token.IsCancellationRequested)
                        {
                            throw;
                        }
                    }
                });

                try
                {
                    // 等待所有任务完成或取消
                    await Task.WhenAll(tasks);
                    
                    if (cts.Token.IsCancellationRequested)
                    {
                        LogManager.GetInstance().Log(ELogType.Info, "采集已取消");
                    }
                    else
                    {
                        LogManager.GetInstance().Log(ELogType.Debug, "所有相机采集完成");
                    }
                }
                catch (OperationCanceledException)
                {
                    LogManager.GetInstance().Log(ELogType.Info, "采集已取消");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"采集数据失败: {ex.Message}");
                LogManager.GetInstance().Log(ELogType.Error, $"采集数据失败: {ex.Message}\n{ex.StackTrace}");
            }
        }

        /// <summary>
        /// 停止采集数据
        /// </summary>
        [RelayCommand]
        public void StopCapture()
        {
            try
            {
                if (!cts.IsCancellationRequested)
                {
                    cts.Cancel();
                    LogManager.GetInstance().Log(ELogType.Debug, "正在停止采集...");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"停止采集失败: {ex.Message}");
                LogManager.GetInstance().Log(ELogType.Error, $"停止采集失败: {ex.Message}");
            }
            finally
            {
                // 创建新的CancellationTokenSource以供下次使用
                cts.Dispose();
                cts = new CancellationTokenSource();
            }
        }

        /// <summary>
        /// 计算标定结果
        /// </summary>
        [RelayCommand]
        public void Compute()
        {
            try
            {
                // 获取选中的相机
                var selectedCameras = Cameras.Where(c => c.IsChecked).ToList();
                if (!selectedCameras.Any())
                {
                    MessageBox.Show("请至少选择一个相机！");
                    return;
                }

                // 并行计算所有选中相机的标定结果
                Parallel.ForEach(selectedCameras, camera =>
                {
                    try
                    {
                        var cameraData = CurrentTableSideExtrinsicData.CameraExtrinsicDatas.FirstOrDefault(o => o.CameraId == camera.Obj);

                        // 检查标定点数量
                        if (cameraData.CalibrationPoints == null || cameraData.CalibrationPoints.Count < 3)
                        {
                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                MessageBox.Show($"相机 {camera.Obj} 标定点数量不足，至少需要3个点！");
                            });
                            return;
                        }

                        // 准备标定数据
                        var pixelPoints = cameraData.CalibrationPoints
                            .Select(p => new { p.PointRC.Row, p.PointRC.Column })
                            .ToList();

                        var worldPoints = cameraData.CalibrationPoints
                            .Select(p => new { p.PointXY.X, p.PointXY.Y, p.PointXY.R })
                            .ToList();

                        // 执行标定计算
                        // TODO: 实现具体的标定算法
                        // 1. 计算相机内参
                        // cameraData.CamParam = CalculateCameraParams(pixelPoints, worldPoints);

                        // 2. 计算位姿
                        // cameraData.Pose = CalculatePose(pixelPoints, worldPoints, cameraData.CamParam);

                        // 3. 计算重投影误差
                        // cameraData.ReprojectionError = CalculateError(pixelPoints, worldPoints, 
                        //     cameraData.CamParam, cameraData.Pose);

                        LogManager.GetInstance().Log(ELogType.Debug,
                            $"相机 {camera.Obj} 完成标定计算");
                    }
                    catch (Exception ex)
                    {
                        LogManager.GetInstance().Log(ELogType.Error,
                            $"相机 {camera.Obj} 计算失败: {ex.Message}");
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"计算失败: {ex.Message}");
                LogManager.GetInstance().Log(ELogType.Error, $"计算失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 清除所有数据
        /// </summary>
        [RelayCommand]
        public void ClearData()
        {
            foreach (var table in GlobalService.CameraCalibrationData.CamToExtrinsicCalibration)
            {
                foreach (var tableSide in table.Value.TableSideExtrinsicDatas)
                {
                    foreach (var camData in tableSide.Value.CameraExtrinsicDatas)
                    {
                        camData.ClearCalData();
                    }
                }
            }
        }

        /// <summary>
        /// 保存数据
        /// </summary>
        [RelayCommand]
        public void Save()
        {
            try
            {
                // 获取应用程序执行路径下的calibration文件夹
                string calibrationPath = CommonInfo.CalibrationFileDirectory;
                
                // 确保calibration文件夹存在
                if (!Directory.Exists(calibrationPath))
                {
                    Directory.CreateDirectory(calibrationPath);
                }

                // 序列化整个标定数据
                var jsonSettings = new JsonSerializerSettings
                {
                    Formatting = Formatting.Indented,
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                };
                var jsonData = JsonConvert.SerializeObject(GlobalService.CameraCalibrationData.CamToExtrinsicCalibration, jsonSettings);
                File.WriteAllText(_calibrationFilePath, jsonData);

                MessageBox.Show("数据保存成功！");
                LogManager.GetInstance().Log(ELogType.Debug, $"保存标定数据到: {_calibrationFilePath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存失败: {ex.Message}");
                LogManager.GetInstance().Log(ELogType.Error, $"保存失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 加载数据
        /// </summary>
        [RelayCommand]
        public void Load()
        {
            try
            {
                // 获取应用程序执行路径下的calibration文件夹
                string calibrationPath = CommonInfo.CalibrationFileDirectory;
                
                // 确保calibration文件夹存在
                if (!Directory.Exists(calibrationPath))
                {
                    MessageBox.Show("没有历史数据，请先保存数据。");
                    return;
                }

                // 读取并反序列化数据
                var jsonData = File.ReadAllText(_calibrationFilePath);
                var loadedData = JsonConvert.DeserializeObject<Dictionary<TableId, TableExtrinsicData>>(jsonData);

                if (loadedData != null)
                {
                    // 更新全局数据
                    GlobalService.CameraCalibrationData.CamToExtrinsicCalibration = loadedData;
                        
                    // 更新当前视图数据
                    GlobalService.CameraCalibrationData.CamToExtrinsicCalibration.TryGetValue(SelectedTableId, out var tableExtrinsicData);
                    CurrentTableExtrinsicData = tableExtrinsicData;
                    CurrentTableExtrinsicData.TableSideExtrinsicDatas.TryGetValue(SelectedTableSide, out var tableSideExtrinsicData);
                    CurrentTableSideExtrinsicData = tableSideExtrinsicData;
                        
                    // 更新相机列表
                    Cameras = CurrentTableSideExtrinsicData.CameraExtrinsicDatas.Select(o => new ObjectSelect<CameraId>(o.CameraId)).ToList();

                    MessageBox.Show("数据加载成功！");
                    LogManager.GetInstance().Log(ELogType.Debug, $"加载标定数据从: {_calibrationFilePath}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载失败: {ex.Message}");
                LogManager.GetInstance().Log(ELogType.Error, $"加载失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 导出数据
        /// </summary>
        [RelayCommand]
        public void Export()
        {
            try
            {
                // 创建保存文件对话框
                var saveFileDialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                    DefaultExt = ".csv",
                    FileName = $"ExtrinsicCalibration_{SelectedTableId}_{SelectedTableSide}_{DateTime.Now:yyyyMMdd}"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    var sb = new StringBuilder();

                    // 添加表头
                    sb.AppendLine("序号,采集时间,像素X,像素Y,物理X,物理Y,物理R");

                    // 添加数据行
                    foreach (var point in CurrentTableSideExtrinsicData.CameraExtrinsicDatas[0].CalibrationPoints)
                    {
                        sb.AppendLine($"{point.Index}," +
                                    $"{point.CaptureTime:yyyy-MM-dd HH:mm:ss}," +
                                    $"{point.PointRC.Row}," +
                                    $"{point.PointRC.Column}," +
                                    $"{point.PointXY.X}," +
                                    $"{point.PointXY.Y}," +
                                    $"{point.PointXY.R}");
                    }

                    // 保存文件
                    File.WriteAllText(saveFileDialog.FileName, sb.ToString(), Encoding.UTF8);

                    MessageBox.Show("数据导出成功！");
                    LogManager.GetInstance().Log(ELogType.Debug, $"导出标定数据到: {saveFileDialog.FileName}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导出失败: {ex.Message}");
                LogManager.GetInstance().Log(ELogType.Error, $"导出失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 拍照
        /// </summary>
        [RelayCommand]
        public void ReadImage(object param)
        {
            try
            {
                Parallel.For(0, Cameras.Count, (i) =>
                {
                    var curCam = Cameras[i];
                    if (curCam.IsChecked)
                    {
                        var cam = GlobalService.Cameras.FirstOrDefault(o => o.CameraParam.Name == curCam.Obj.ToString());
                        var exposure = cam.CameraParam.ExposureList[2];//外参标定曝光值
                        var op = cam.ReadSoftTriggerHImageWithExposureTime(exposure, true);
                        if (op.IsSuccess)
                        {
                            if (i == 0)
                            {
                                HWindow1.DetachBackgroundFromWindow();
                                HWindow1.AttachBackgroundToWindow(op.Content);
                            }
                            else if (i == 1)
                            {
                                HWindow2.DetachBackgroundFromWindow();
                                HWindow2.AttachBackgroundToWindow(op.Content);
                            }
                            else
                            {
                                HWindow3.DetachBackgroundFromWindow();
                                HWindow3.AttachBackgroundToWindow(op.Content);
                            }
                            if ((bool)param)
                            {
                                op.Content.WriteImage("png", 0, curCam.Obj.ToString());
                            }
                            op.Content.Dispose();
                        }
                    }
                }
                );
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().Log(ELogType.Error, ex.Message);
            }
        }

        #endregion

        #region 测试
        // 辅助方法：获取图像点坐标
        private async Task<HPointRC> CaptureImagePoint(CameraId cameraId)
        {
            // 添加随机延迟模拟实际采集过程
            await Task.Delay(Random.Shared.Next(100, 500), cts.Token);

            // TODO: 实现图像获取和处理逻辑
            // 示例：返回模拟数据
            return new HPointRC
            {
                Row = Random.Shared.Next(100),    // 替换为实际的图像处理结果
                Column = Random.Shared.Next(100)  // 替换为实际的图像处理结果
            };
        }

        // 辅助方法：获取当前位置
        private async Task<HPointXY> GetCurrentPosition()
        {
            // 添加随机延迟模拟实际获取过程
            await Task.Delay(Random.Shared.Next(100, 500), cts.Token);

            // TODO: 实现运动系统位置获取逻辑
            // 示例：返回模拟数据
            return new HPointXY
            {
                X = Random.Shared.Next(100),  // 替换为实际的位置数据
                Y = Random.Shared.Next(100),  // 替换为实际的位置数据
                R = Random.Shared.Next(100)   // 替换为实际的位置数据
            };
        }
        #endregion
    }

    /// <summary>
    /// 对象选取
    /// </summary>
    public partial class ObjectSelect<T>: ObservableObject
    {
        [ObservableProperty]
        private T _obj;
        [ObservableProperty]
        private bool _isChecked = false;

        public ObjectSelect(T obj)
        {
            _obj = obj;
        }
    }
}
