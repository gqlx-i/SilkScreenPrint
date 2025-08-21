using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.MotionControl;
using IModule.FDLPT.PLC;
using IModule.FDLPT.Vision;
using Master.Core;
using Master.Core.Extensions;
using Master.Core.Module;
using Newtonsoft.Json;
using OpenTK.Graphics.OpenGL4;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace IModule.FDLPT.ViewModel
{
    public partial class ExtrinsicCalibrationViewModel : ObservableRecipient
    {
        private string _calibrationFilePath = Path.Combine(CommonInfo.CalibrationFileDirectory, "ExtrinsicCalibrationData.json");
        private GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();
        #region ObservableProperty
        [ObservableProperty]
        private TableId _selectedTableId;
        [ObservableProperty]
        private bool _isSave = false; // 是否保存图像

        /// <summary>
        /// 所选台盘变化
        /// </summary>
        /// <param name="value"></param>
        partial void OnSelectedTableIdChanged(TableId value)
        {
            //更新台盘外参
            bool res = _service.CameraCalibrationData.CamToTableCalibration.TryGetValue(value, out var tableExtrinsicData);
            if (res)
            {
                if (tableExtrinsicData == null)
                {
                    tableExtrinsicData = new TableData(value);
                    
                }
                CurrentTableData = tableExtrinsicData;
            }
            else
            {
                CurrentTableData = new TableData(value);
                _service.CameraCalibrationData.CamToTableCalibration.Add(value, CurrentTableData);
            }
            OnSelectedCameraIdChanged(SelectedCameraId);
            UpdateStatus();
        }

        partial void OnSelectedCameraIdChanged(CameraId value)
        {
            CurrentExtrinsicData = CurrentTableData.CameraExtrinsicDatas.FirstOrDefault(o => o.CameraId == value)!;
            _service.CameraCalibrationData.IntrinsicDatas.TryGetValue(value, out var intrinsicData);
            CurrentIntrinsicData = intrinsicData!;
        }

        [ObservableProperty]
        private TableData _currentTableData;
        [ObservableProperty]
        private ExtrinsicCalibrationData _currentExtrinsicData;
        [ObservableProperty]
        private IntrinsicData _currentIntrinsicData;
        [ObservableProperty]
        private CameraId _selectedCameraId = CameraId.Mark1;
        [ObservableProperty]
        private double[] _error;
        [ObservableProperty]
        private bool _isVacuumOn;
        [ObservableProperty]
        private bool _isLightOn;
        #endregion

        public HWindow HWindow { get; set; }
        MotionController motion;
        IPLCOperation plc;

        //创建取消令牌
        private CancellationTokenSource cts = new CancellationTokenSource();
        public ExtrinsicCalibrationViewModel()
        {
            //更新当前台盘外参
            OnSelectedTableIdChanged(SelectedTableId);
            plc = IPlatformService.Default.GetSingleton<IPLCOperation>();
            motion = IPlatformService.Default.GetSingleton<IMotionController, MotionController>();

            InitWorldPoint();
        }
        public void InitWorldPoint()
        {
            CommonInfo.WorldPoint = new Dictionary<CameraId, List<HPointXY>>();
            CommonInfo.WorldPoint[CameraId.Mark1] = new List<HPointXY>();
            CommonInfo.WorldPoint[CameraId.Mark2] = new List<HPointXY>();
            CommonInfo.WorldPoint[CameraId.Check] = new List<HPointXY>();
            CommonInfo.WorldPoint[CameraId.Mark3] = new List<HPointXY>();
            CommonInfo.WorldPoint[CameraId.Mark4] = new List<HPointXY>();
            CommonInfo.WorldPoint[CameraId.Bottom] = new List<HPointXY>();
            //Mark相机
            GenerateWorldPoint(CameraId.Mark1, 40, 70);
            GenerateWorldPoint(CameraId.Mark2, 40, -70);
            GenerateWorldPoint(CameraId.Mark3, -40, 70);
            GenerateWorldPoint(CameraId.Mark4, -40, -70);

            //轮廓相机
            GenerateWorldPoint(CameraId.Check, 0, 0, 49, 79);

            //下相机
            GenerateWorldPoint(CameraId.Bottom, 145.1, 111.8);
            //Debug.WriteLine("!!!!!!!!!!!");
            //foreach (var item in CommonInfo.WorldPoint.Values)
            //{
            //    item.ForEach((o) => Debug.WriteLine($"{o.X},{o.Y}"));
            //}
        }
        public void GenerateWorldPoint(CameraId id, double centerX, double centerY, int xLength = 9, int yLength = 9, double xInterval = 2, double yInterval = 2)
        {
            int xDiv = (xLength - 1) / 2;
            int yDiv = (yLength - 1) / 2;
            for (int row = -xDiv; row <= xDiv; row++)
            {
                for (int column = -yDiv; column <= yDiv; column++)
                {
                    //加减与标定方向有关
                    CommonInfo.WorldPoint[id].Add(new HPointXY((centerX - row * xInterval), (centerY - column * yInterval)));
                }
            }
        }

        #region Method
        /// <summary>
        /// 吸真空
        /// </summary>
        [RelayCommand]
        public async Task OpenVacuum()
        {
            try
            {
                var op = await motion.SetTableVacuumAsync(SelectedTableId, CommonInfo.ProcessSide);
                if (!op.IsSuccess)
                {
                    MessageBox.Show($"真空切换失败: {op.Message}");
                    return;
                }
                IsVacuumOn = !IsVacuumOn;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"真空切换失败: {ex.Message}");
            }
        }
        /// <summary>
        /// 破真空
        /// </summary>
        //[RelayCommand]
        //public async Task CloseVacuum()
        //{
        //    try
        //    {
        //        var op = await motion.SetTableVacuumAsync(SelectedTableId, CommonInfo.ProcessSide);
        //        if (!op.IsSuccess)
        //        {
        //            MessageBox.Show($"破真空失败\n: {op.Message}");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"破真空失败: {ex.Message}");
        //    }
        //}
        /// <summary>
        /// 更新真空状态
        /// </summary>
        public async void UpdateStatus()
        {
            if (motion == null)
            {
                return;
            }
            Task<OperateResult<bool>> task1 = motion.GetTableVacuumStatusAysnc(SelectedTableId, CommonInfo.ProcessSide);
            Task<OperateResult<bool>> task2 = plc.ReadAsync<bool>(PLCLabel.GetLightStatusLabel(SelectedTableId));
            await Task.WhenAll(task1, task2);
            var vacuum_op = task1.Result;
            if (!vacuum_op.IsSuccess)
            {
                MessageBox.Show("真空状态读取失败");
                return;
            }
            else
            {
                IsVacuumOn = vacuum_op.Content;
            }
            var light_op = task2.Result;
            if (!light_op.IsSuccess)
            {
                MessageBox.Show("光源状态读取失败");
                return;
            }
            else
            {
                IsLightOn = light_op.Content;
            }
        }
        /// <summary>
        /// 转动转台
        /// </summary>
        [RelayCommand]
        public async Task RotateTurntable()
        {
            try
            {
                await motion.RotateTableAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"转台旋转失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 打开背光
        /// </summary>
        /// <returns></returns>
        [RelayCommand]
        public async Task OpenLight()
        {
            try
            {
                await motion.SetTableLightAsync(SelectedTableId);
                IsLightOn = !IsLightOn;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"转台旋转失败: {ex}");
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
                LogManager.GetInstance().Log(ELogType.Debug, $"开始采集");

                try
                {
                    cts = new CancellationTokenSource();

                    // 检查是否取消
                    if (cts.Token.IsCancellationRequested)
                    {
                        LogManager.GetInstance().Log(ELogType.Info, $"相机 {SelectedCameraId} 采集已取消");
                        return;
                    }

                    LogManager.GetInstance().Log(ELogType.Debug, $"正在处理相机 {SelectedCameraId}");

                    // 获取当前相机的标定数据
                    var cameraData = CurrentTableData.CameraExtrinsicDatas.FirstOrDefault(o => o.CameraId == SelectedCameraId);
                    if (cameraData == null)
                    {
                        LogManager.GetInstance().Log(ELogType.Error, $"未找到相机 {SelectedCameraId} 的数据");
                        return;
                    }

                    // 同时获取图像点和物理坐标
                    var pointsRC = CaptureImagePoint(SelectedCameraId);
                    var pointsXY = CommonInfo.WorldPoint[SelectedCameraId];
                    if (pointsRC == null || pointsRC.Count != pointsXY.Count)
                    {
                        MessageBox.Show("数据点数量不对");
                        return;
                    }

                    // 检查是否取消
                    if (cts.Token.IsCancellationRequested) return;

                    cameraData.CalibrationPoints.Clear();

                   for (int i = 0; i < pointsRC.Count; i++)
                    {
                        // 创建新的标定点
                        var point = new CalibrationPoint
                        {
                            Index = cameraData.CalibrationPoints.Count + 1,
                            CaptureTime = DateTime.Now,
                            PointRC = pointsRC[i],
                            PointXY = pointsXY[i]
                        };
                        // 在UI线程上添加数据
                        await Application.Current.Dispatcher.InvokeAsync(() =>
                        {
                            try
                            {
                                cameraData.CalibrationPoints.Add(point);
                                OnPropertyChanged(nameof(CurrentTableData));
                                //LogManager.GetInstance().Log(ELogType.Debug,
                                //    $"相机 {SelectedCameraId} 添加标定点 {point.Index} 成功");
                            }
                            catch (Exception ex)
                            {
                                LogManager.GetInstance().Log(ELogType.Error,
                                    $"相机 {SelectedCameraId} 添加标定点失败: {ex.Message}");
                                throw;
                            }
                        }, System.Windows.Threading.DispatcherPriority.Normal, cts.Token);
                    }
                }
                catch (OperationCanceledException)
                {
                    LogManager.GetInstance().Log(ELogType.Info,
                        $"相机 {SelectedCameraId} 采集已取消");
                }
                catch (Exception ex)
                {
                    LogManager.GetInstance().Log(ELogType.Error,
                        $"相机 {SelectedCameraId} 采集失败: {ex.Message}\n{ex.StackTrace}");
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
                var cameraData = CurrentTableData.CameraExtrinsicDatas.FirstOrDefault(o => o.CameraId == SelectedCameraId);

                // 检查标定点数量
                if (cameraData.CalibrationPoints == null || cameraData.CalibrationPoints.Count < 3)
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        MessageBox.Show($"相机 {SelectedCameraId} 标定点数量不足，至少需要3个点！");
                    });
                    return;
                }

                // 准备标定数据
                var pixelRows = cameraData.CalibrationPoints
                    .Select(p => (double)p.PointRC.Row)
                    .ToArray();
                var pixelColumns = cameraData.CalibrationPoints
                    .Select(p => (double)p.PointRC.Column)
                    .ToArray();
                var worldXs = cameraData.CalibrationPoints
                    .Select(p => (double)p.PointXY.X)
                    .ToArray();
                var worldYs = cameraData.CalibrationPoints
                    .Select(p => (double)p.PointXY.Y )
                    .ToArray();

                // 计算位姿与误差
                bool isTop = CameraId.Bottom != SelectedCameraId;
                string method = SelectedCameraId == CameraId.Bottom || SelectedCameraId == CameraId.Check ? "planar_analytic" : "telecentric_planar";
                var op = IPlatformService.Default.GetSingleton<VisionHelper>().CalculatePose(_service.CameraCalibrationData.IntrinsicDatas[SelectedCameraId].HCamParam, worldXs, worldYs, pixelRows, pixelColumns, isTop, method, out HTuple error);
                if (!op.IsSuccess)
                {
                    IPlatformService.Default.ShowToastMessage("计算位姿失败");
                    return;
                }
                CurrentExtrinsicData.Pose = op.Content;
                Error = error.DArr;

                LogManager.GetInstance().Log(ELogType.Debug,
                    $"相机 {SelectedCameraId} 完成标定计算");
            }
            catch (Exception ex)
            {
                IPlatformService.Default.ShowToastMessage($"计算失败: {ex.Message}");
                LogManager.GetInstance().Log(ELogType.Error, $"计算失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 清除所有数据
        /// </summary>
        [RelayCommand]
        public void ClearData()
        {
            foreach (var table in _service.CameraCalibrationData.CamToTableCalibration)
            {
                table.Value.Result = new double[0];
                foreach (var camData in table.Value.CameraExtrinsicDatas)
                {
                    camData.ClearCalData();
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
                HWindow.ClearWindow();
                // 获取应用程序执行路径下的calibration文件夹
                string calibrationPath = CommonInfo.CalibrationFileDirectory;
                
                //// 确保calibration文件夹存在
                //if (!Directory.Exists(calibrationPath))
                //{
                //    Directory.CreateDirectory(calibrationPath);
                //}

                // 序列化整个标定数据
                var jsonSettings = new JsonSerializerSettings
                {
                    Formatting = Formatting.Indented,
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                };
                var jsonData = JsonConvert.SerializeObject(_service.CameraCalibrationData.CamToTableCalibration, jsonSettings);
                File.WriteAllText(_calibrationFilePath, jsonData);

                MessageBox.Show("数据保存成功！");
                LogManager.GetInstance().Log(ELogType.Debug, $"保存标定数据到: {_calibrationFilePath}");

                GC.Collect();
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
                // 确保calibration文件夹存在
                if (!File.Exists(_calibrationFilePath))
                {
                    MessageBox.Show("没有历史数据，请先保存数据。");
                    return;
                }

                // 读取并反序列化数据
                var jsonData = File.ReadAllText(_calibrationFilePath);
                var loadedData = JsonConvert.DeserializeObject<Dictionary<TableId, TableData>>(jsonData);

                if (loadedData != null)
                {
                    // 更新全局数据
                    _service.CameraCalibrationData.CamToTableCalibration = loadedData;
                        
                    // 更新当前视图数据
                    _service.CameraCalibrationData.CamToTableCalibration.TryGetValue(SelectedTableId, out var tableExtrinsicData);
                    CurrentTableData = tableExtrinsicData;
                    CurrentExtrinsicData = CurrentTableData.CameraExtrinsicDatas.FirstOrDefault(o => o.CameraId == SelectedCameraId);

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
                    FileName = $"ExtrinsicCalibration_{SelectedTableId}_{DateTime.Now:yyyyMMdd}"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    var sb = new StringBuilder();

                    // 添加表头
                    sb.AppendLine("序号,采集时间,像素X,像素Y,物理X,物理Y,物理R");

                    // 添加数据行
                    foreach (var point in CurrentTableData.CameraExtrinsicDatas[(int)SelectedCameraId].CalibrationPoints)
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
        public void ReadImage()
        {
            try
            {
                var camId = SelectedCameraId.ToString();
                var cam = _service.Cameras.FirstOrDefault(o => o.Name == camId);
                var exposure = _service.CameraParamList.FirstOrDefault(o => o.Name == cam.Name).ExposureList[(int)EExposureType.BorderCalib];//九点标定曝光值
                var op = cam.GetOneFrameWithExposure((float)exposure);
                if (op.IsSuccess)
                {
                    HWindow.DetachBackgroundFromWindow();
                    HWindow.AttachBackgroundToWindow(op.Content1);
                    if (IsSave)
                    {
                        string path = Path.Combine(CommonInfo.CalibrationImageDirectory, $"ExtriImageTemp");
                        Directory.CreateDirectory(path);
                        op.Content1.WriteImage("bmp", 0, Path.Combine(path, DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")));
                    }
                    op.Content1.Dispose();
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
        private List<HPointRC> CaptureImagePoint(CameraId cameraId)
        {
            var camId = cameraId.ToString();
            HImage hImage;
            if (CommonInfo.Demo)
            {
                hImage = new HImage($"C:\\Users\\Lenovo\\Desktop\\标定板图片\\{camId}.bmp");
            }
            else
            {
                var cam = _service.Cameras.FirstOrDefault(o => o.Name == camId);
                var scale = SelectedTableId == TableId.D ? 1.5 : 1;
                var exposure = _service.CameraParamList.FirstOrDefault(o => o.Name == cam.Name).ExposureList[(int)EExposureType.BorderCalib] * scale;//外参标定曝光值
                var op = cam.GetOneFrameWithExposure((float)exposure);
                if (!op.IsSuccess)
                {
                    MessageBox.Show("取图失败");
                    return null;
                }
                if (IsSave)
                {
                    string path = Path.Combine(CommonInfo.CalibrationImageDirectory, $"ExtriImageSource", $"{SelectedTableId}", cameraId.GetDescription());
                    Directory.CreateDirectory(path);
                    op.Content1.WriteImage("bmp", 0, Path.Combine(path, DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")));
                }
                hImage = op.Content1;
            }
            string type = cameraId == CameraId.Check ? "check" : cameraId == CameraId.Bottom ? "bottom" : "mark";
            var res = IPlatformService.Default.GetSingleton<VisionHelper>().GetBorderMark(hImage, HWindow, type);
            hImage.Dispose();
            hImage = null;
            if (!res.IsSuccess)
            {
                MessageBox.Show("获取Mark点失败");
                return null;
            }
            HalconHelper.SaveImageAsync(HWindow, Path.Combine(CommonInfo.CalibrationImageDirectory, "ExtriImageHandled", $"{SelectedTableId}", cameraId.GetDescription(), DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")));
            return res.Content;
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
