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
    public partial class RotateCalibrationViewModel : ObservableRecipient
    {
        private string _calibrationFilePath = Path.Combine(CommonInfo.CalibrationFileDirectory, "RotateCalibrationData.json");
        #region ObservableProperty
        [ObservableProperty]
        private List<CameraId> _cameras;
        [ObservableProperty]
        private CameraId _selectedCamera;
        [ObservableProperty]
        private RotateCalibrationData _currentRotateCalibrationData;

        partial void OnSelectedCameraChanged(CameraId value)
        {
            GlobalService.CameraCalibrationData.CamToRotateCalibration.TryGetValue(value, out var rotateCalibrationData);
            CurrentRotateCalibrationData = rotateCalibrationData ?? new RotateCalibrationData { CameraId = value };
        }
        #endregion

        public HWindow HWindow { get; set; }

        // 创建取消令牌
        private CancellationTokenSource cts = new CancellationTokenSource();
        public RotateCalibrationViewModel()
        {
            Cameras = new List<CameraId>()
            {
                CameraId.Camera4,
                CameraId.Camera6
            };
            SelectedCamera = Cameras[0];

            // 初始化当前标定数据
            GlobalService.CameraCalibrationData.CamToRotateCalibration.TryGetValue(SelectedCamera, out var rotateCalibrationData);
            CurrentRotateCalibrationData = rotateCalibrationData ?? new RotateCalibrationData { CameraId = SelectedCamera };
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
                // 示例：模拟转台旋转
                LogManager.GetInstance().Log(ELogType.Debug, $"转台旋转完成");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"转台旋转失败: {ex.Message}");
                LogManager.GetInstance().Log(ELogType.Error, $"转台旋转失败: {ex.Message}");
            }
        }

        [RelayCommand]
        public async Task StartCapture()
        {
            try
            {
                if (CurrentRotateCalibrationData == null)
                {
                    MessageBox.Show("请先选择相机！");
                    return;
                }

                // 获取旋转参数
                double startAngle = CurrentRotateCalibrationData.StartAngle;
                double endAngle = CurrentRotateCalibrationData.EndAngle;
                double intervalAngle = CurrentRotateCalibrationData.IntervalAngle;

                if (intervalAngle <= 0)
                {
                    MessageBox.Show("旋转间隔必须大于0！");
                    return;
                }

                LogManager.GetInstance().Log(ELogType.Debug, 
                    $"开始旋转中心标定数据采集，角度范围：{startAngle} -> {endAngle}，间隔：{intervalAngle}");

                // 清除之前的数据
                CurrentRotateCalibrationData.ClearCalData();

                // 计算采集点数量
                int pointCount = (int)Math.Ceiling((endAngle - startAngle) / intervalAngle) + 1;

                for (int i = 0; i < pointCount && !cts.Token.IsCancellationRequested; i++)
                {
                    try
                    {
                        // 计算当前角度
                        double currentAngle = startAngle + i * intervalAngle;
                        if (currentAngle > endAngle) currentAngle = endAngle;

                        // TODO: 控制转台旋转到指定角度
                        await Task.Delay(500, cts.Token); // 等待转台到位

                        // 采集图像点和位置数据
                        var pointRC = await CaptureImagePoint(SelectedCamera);
                        if (cts.Token.IsCancellationRequested) break;

                        var pointXY = await GetCurrentPosition();
                        if (cts.Token.IsCancellationRequested) break;

                        // 创建新的标定点
                        var point = new CalibrationPoint
                        {
                            Index = i + 1,
                            CaptureTime = DateTime.Now,
                            PointRC = pointRC,
                            PointXY = pointXY
                        };

                        // 在UI线程上更新数据
                        await Application.Current.Dispatcher.InvokeAsync(() =>
                        {
                            CurrentRotateCalibrationData.CalibrationPoints.Add(point);
                            OnPropertyChanged(nameof(CurrentRotateCalibrationData));
                        }, System.Windows.Threading.DispatcherPriority.Normal, cts.Token);

                        LogManager.GetInstance().Log(ELogType.Debug,
                            $"采集第 {i + 1}/{pointCount} 个点，角度：{currentAngle:F2}°");
                    }
                    catch (OperationCanceledException)
                    {
                        LogManager.GetInstance().Log(ELogType.Info, "数据采集已取消");
                        break;
                    }
                    catch (Exception ex)
                    {
                        LogManager.GetInstance().Log(ELogType.Error,
                            $"采集第 {i + 1} 个点失败: {ex.Message}");
                        if (!cts.Token.IsCancellationRequested)
                        {
                            throw;
                        }
                    }
                }

                if (cts.Token.IsCancellationRequested)
                {
                    LogManager.GetInstance().Log(ELogType.Info, "数据采集已取消");
                }
                else
                {
                    LogManager.GetInstance().Log(ELogType.Debug, "数据采集完成");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"采集数据失败: {ex.Message}");
                LogManager.GetInstance().Log(ELogType.Error, $"采集数据失败: {ex.Message}\n{ex.StackTrace}");
            }
        }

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
                if (CurrentRotateCalibrationData?.CalibrationPoints == null ||
                    CurrentRotateCalibrationData.CalibrationPoints.Count < 3)
                {
                    MessageBox.Show("标定点数量不足，至少需要3个点！");
                    return;
                }

                // 准备标定数据
                var points = CurrentRotateCalibrationData.CalibrationPoints
                    .Select(p => new
                    {
                        ImageX = p.PointRC.Column,
                        ImageY = p.PointRC.Row,
                        WorldX = p.PointXY.X,
                        WorldY = p.PointXY.Y,
                        Angle = p.PointXY.R
                    }).ToList();

                // TODO: 实现旋转中心标定算法
                // 1. 计算旋转中心
                // var centerPoint = CalculateRotationCenter(points);
                // CurrentRotateCalibrationData.CenterPoint = centerPoint;

                // 2. 计算运动中的旋转中心
                // var centerPointInMotion = CalculateMotionCenter(points);
                // CurrentRotateCalibrationData.CenterPointInMotion = centerPointInMotion;

                // 3. 计算角度补偿比率
                // var angleRate = CalculateAngleRate(points);
                // CurrentRotateCalibrationData.AngleRate = angleRate;

                // 4. 计算标定角度
                // var angle = CalculateCalibrationAngle(points);
                // CurrentRotateCalibrationData.Angle = angle;

                LogManager.GetInstance().Log(ELogType.Debug, "完成旋转中心标定计算");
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
            if (CurrentRotateCalibrationData != null)
            {
                CurrentRotateCalibrationData.ClearCalData();
                OnPropertyChanged(nameof(CurrentRotateCalibrationData));
            }
        }

        [RelayCommand]
        public void Save()
        {
            try
            {
                string calibrationPath = CommonInfo.CalibrationFileDirectory;
                if (!Directory.Exists(calibrationPath))
                {
                    Directory.CreateDirectory(calibrationPath);
                }

                var jsonSettings = new JsonSerializerSettings
                {
                    Formatting = Formatting.Indented,
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                };

                // 更新全局数据
                if (CurrentRotateCalibrationData != null)
                {
                    GlobalService.CameraCalibrationData.CamToRotateCalibration[SelectedCamera] = CurrentRotateCalibrationData;
                }

                var jsonData = JsonConvert.SerializeObject(GlobalService.CameraCalibrationData.CamToRotateCalibration, jsonSettings);
                File.WriteAllText(_calibrationFilePath, jsonData);

                MessageBox.Show("数据保存成功！");
                LogManager.GetInstance().Log(ELogType.Debug, $"保存旋转中心标定数据到: {_calibrationFilePath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存失败: {ex.Message}");
                LogManager.GetInstance().Log(ELogType.Error, $"保存失败: {ex.Message}");
            }
        }

        [RelayCommand]
        public void Load()
        {
            try
            {
                string calibrationPath = CommonInfo.CalibrationFileDirectory;
                if (!Directory.Exists(calibrationPath))
                {
                    MessageBox.Show("没有历史数据，请先保存数据。");
                    return;
                }

                if (!File.Exists(_calibrationFilePath))
                {
                    MessageBox.Show("标定数据文件不存在。");
                    return;
                }

                var jsonData = File.ReadAllText(_calibrationFilePath);
                var loadedData = JsonConvert.DeserializeObject<Dictionary<CameraId, RotateCalibrationData>>(jsonData);

                if (loadedData != null)
                {
                    GlobalService.CameraCalibrationData.CamToRotateCalibration = loadedData;
                    loadedData.TryGetValue(SelectedCamera, out var rotateCalibrationData);
                    CurrentRotateCalibrationData = rotateCalibrationData;

                    OnPropertyChanged(nameof(CurrentRotateCalibrationData));

                    MessageBox.Show("数据加载成功！");
                    LogManager.GetInstance().Log(ELogType.Debug, $"加载旋转中心标定数据从: {_calibrationFilePath}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载失败: {ex.Message}");
                LogManager.GetInstance().Log(ELogType.Error, $"加载失败: {ex.Message}");
            }
        }

        [RelayCommand]
        public void Export()
        {
            try
            {
                var saveFileDialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                    DefaultExt = ".csv",
                    FileName = $"RotateCalibration_{SelectedCamera}_{DateTime.Now:yyyyMMdd}"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    var sb = new StringBuilder();

                    // 添加表头
                    sb.AppendLine("序号,采集时间,像素X,像素Y,物理X,物理Y,物理R");

                    // 添加数据行
                    foreach (var point in CurrentRotateCalibrationData.CalibrationPoints)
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
                    LogManager.GetInstance().Log(ELogType.Debug, $"导出旋转中心标定数据到: {saveFileDialog.FileName}");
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
                var cam = GlobalService.Cameras.FirstOrDefault(o => o.CameraParam.Name == SelectedCamera.ToString());
                var exposure = cam.CameraParam.ExposureList[2];//外参标定曝光值
                var op = cam.ReadSoftTriggerHImageWithExposureTime(exposure, true);
                if (op.IsSuccess)
                {
                    op.Content.GetImageSize(out HTuple width, out HTuple height);
                    HWindow.SetPart(0.0, 0, width - 1, height-1);
                    HWindow.DetachBackgroundFromWindow();
                    HWindow.AttachBackgroundToWindow(op.Content);
      
                    if ((bool)param)
                    {
                        op.Content.WriteImage("png", 0, SelectedCamera.ToString());
                    }
                    op.Content.Dispose();
                }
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
}
