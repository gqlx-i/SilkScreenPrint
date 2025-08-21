using HandyControl.Expression.Media;
using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.MotionControl;
using IModule.FDLPT.PLC;
using IModule.FDLPT.Vision;
using Master.Core;
using Master.Core.Camera;
using Master.Core.Extensions;
using Master.Core.Module;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Media3D;

namespace IModule.FDLPT.ViewModel
{
    public partial class RotateCalibrationViewModel : ObservableRecipient
    {
        private string _calibrationFilePath = Path.Combine(CommonInfo.CalibrationFileDirectory, "RotateCalibrationData.json");
        private GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();
        #region ObservableProperty
        [ObservableProperty]
        private RotateCalibrationData _currentRotateCalibrationData;
        [ObservableProperty]
        private bool _isSave = false; // 是否保存图像
        [ObservableProperty]
        private double _radius;
        [ObservableProperty]
        private double[] _distances;
        [ObservableProperty]
        private double _distancesStandardDeviation;
        [ObservableProperty]
        private double[] _rads;
        [ObservableProperty]
        private double _radsStandardDeviation;
        [ObservableProperty]
        private List<Point> _centersInBorder = new List<Point>();
        [ObservableProperty]
        private TableId _selectedTableId;
        [ObservableProperty]
        private List<bool> _isOpen;
        #endregion

        public HWindow HWindow { get; set; }
        IPLCOperation plc;
        int index;
        MotionController motion;

        // 创建取消令牌
        private CancellationTokenSource cts = new CancellationTokenSource();
        public RotateCalibrationViewModel()
        {
            // 初始化当前标定数据
            CurrentRotateCalibrationData = _service.CameraCalibrationData.CamToRotateCalibration;
            plc = IPlatformService.Default.GetSingleton<IPLCOperation>();
            motion = IPlatformService.Default.GetSingleton<IMotionController, MotionController>();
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
                var op = await motion.SetTableVacuumAsync(WorkPos.Pos2, CommonInfo.ProcessSide);
                if (!op.IsSuccess)
                {
                    MessageBox.Show($"吸真空失败\n: {op.Message}");
                    return;
                }
                MessageBox.Show($"吸真空成功");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"吸真空失败: {ex.Message}");
            }
        }
        /// <summary>
        /// 破真空
        /// </summary>
        [RelayCommand]
        public async Task CloseVacuum()
        {
            try
            {
                var op = await motion.SetTableVacuumAsync(WorkPos.Pos2, CommonInfo.ProcessSide);
                if (!op.IsSuccess)
                {
                    MessageBox.Show($"破真空失败\n: {op.Message}");
                }
                MessageBox.Show($"破真空成功");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"破真空失败: {ex.Message}");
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

        [RelayCommand]
        public async Task StartCapture()
        {
            try
            {
                cts = new CancellationTokenSource();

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

                //打开光源

                LogManager.GetInstance().Log(ELogType.Debug, 
                    $"开始旋转中心标定数据采集，角度范围：{startAngle} -> {endAngle}，间隔：{intervalAngle}");

                // 清除之前的数据
                CurrentRotateCalibrationData.ClearCalData();

                // 计算采集点数量
                int pointCount = (int)Math.Ceiling((endAngle - startAngle) / intervalAngle) + 1;

                for (index = 1; index <= pointCount && !cts.Token.IsCancellationRequested; index++)
                {
                    try
                    {
                        HPointXY targetPos = new HPointXY()
                        {
                            R = startAngle + (index - 1) * intervalAngle
                        };
                        var move = motion.MoveXYTWithOffset(WorkPos.Pos2, targetPos, true);
                        var time = Task.Delay(1000 * 10);
                        var taskFinish = await Task.WhenAny(move, time);
                        if (taskFinish == time)
                        {
                            LogManager.GetInstance().LogError($"轴{index}位置运动失败");
                            return;
                        }
                        if (!move.Result.IsSuccess)
                        {
                            string info = "轴".Build(index.ToString(), "位置运动失败\n", move.Result.Message);
                            LogManager.GetInstance().LogError(info);
                            MessageBox.Show(info);
                            return;
                        }

                        await Task.Delay(1000);
                        // 采集图像点和位置数据
                        var pointRC = CaptureImagePoint(CurrentRotateCalibrationData.CameraId);
                        if (cts.Token.IsCancellationRequested) break;

                        var pointXY = await GetCurrentPosition();
                        if (cts.Token.IsCancellationRequested) break;

                        // 创建新的标定点
                        var point = new CalibrationPoint
                        {
                            Index = index,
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
                            $"采集第 {index}/{pointCount} 个点，角度：{pointXY.R:F2}°");
                    }
                    catch (OperationCanceledException)
                    {
                        LogManager.GetInstance().Log(ELogType.Info, "数据采集已取消");
                        break;
                    }
                    catch (Exception ex)
                    {
                        LogManager.GetInstance().Log(ELogType.Error,
                            $"采集第 {index} 个点失败: {ex.Message}");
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
                var rows = CurrentRotateCalibrationData.CalibrationPoints.Select(p => (double)p.PointRC.Row).ToArray();
                var columns = CurrentRotateCalibrationData.CalibrationPoints.Select(p => (double)p.PointRC.Column).ToArray();
                var angles = CurrentRotateCalibrationData.CalibrationPoints.Select(p => (double)p.PointXY.R).ToArray();

                var vision = IPlatformService.Default.GetSingleton<VisionHelper>();
                
                //构造插值器
                var get_interpolate = vision.CreateInterpolate(rows, columns, angles);
                if (get_interpolate.IsSuccess)
                {
                    CurrentRotateCalibrationData.RowFit = get_interpolate.Content1;
                    CurrentRotateCalibrationData.ColumnFit = get_interpolate.Content2;
                }

                var op = vision.CalRotateCenter(rows, columns, out HTuple radius, out HTuple distances, out HTuple intervalAngles);
                if (!op.IsSuccess)
                {
                    IPlatformService.Default.ShowToastMessage("中心点计算失败");
                    return;
                }
                //旋转中心
                CurrentRotateCalibrationData.CenterPoint = op.Content;
                //计算标定板上旋转中心
                CentersInBorder.Clear();
                foreach (var item in Enum.GetValues<TableId>())
                {
                    var param = _service.CameraCalibrationData.CamToTableCalibration[item].CameraExtrinsicDatas.FirstOrDefault(o => o.CameraId == CameraId.Bottom);
                    HOperatorSet.ImagePointsToWorldPlane(_service.CameraCalibrationData.IntrinsicDatas[CameraId.Bottom].HCamParam, param.HPose, op.Content.Row, op.Content.Column, "mm", out HTuple x, out HTuple y);
                    CentersInBorder.Add(new Point(x, y));
                }
                //标定板坐标转轴坐标
                HOperatorSet.AffineTransPoint2d(_service.CameraCalibrationData.CamToTableCalibration[TableId.D].HResult, CentersInBorder[3].X, CentersInBorder[3].Y, out HTuple qx, out HTuple qy);
                CurrentRotateCalibrationData.CenterPointInMotion = new HPointXY(qx, qy);
                Radius = radius.D;
                Distances = distances.DArr;
                HOperatorSet.TupleDeviation(distances, out var disDeviation);
                DistancesStandardDeviation = disDeviation.D;
                Rads = intervalAngles.DArr;
                HOperatorSet.TupleDeviation(intervalAngles, out var angleDeviation);
                RadsStandardDeviation = angleDeviation.D;
                //计算比例
                var rates = new List<double?>();
                for (int i = 1; i < CurrentRotateCalibrationData.CalibrationPoints.Count; i++)
                {
                    rates.Add((CurrentRotateCalibrationData.CalibrationPoints[i].PointXY.R - CurrentRotateCalibrationData.CalibrationPoints[i - 1].PointXY.R) / Rads[i-1]); 
                }
                //计算角度、角度比例平均值
                CurrentRotateCalibrationData.Rad = Rads.Average();
                //符号代表旋转方向与标定方向相反,比例值后期需要加界面计算
                CurrentRotateCalibrationData.RadRate = -399.520; // AxisT / Rad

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
                    _service.CameraCalibrationData.CamToRotateCalibration = CurrentRotateCalibrationData;
                }

                var jsonData = JsonConvert.SerializeObject(_service.CameraCalibrationData.CamToRotateCalibration, jsonSettings);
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
                var loadedData = JsonConvert.DeserializeObject<RotateCalibrationData>(jsonData);

                if (loadedData != null)
                {
                    _service.CameraCalibrationData.CamToRotateCalibration = loadedData; 
                    CurrentRotateCalibrationData = loadedData;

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
                    FileName = $"RotateCalibration_{CurrentRotateCalibrationData.CameraId}_{DateTime.Now:yyyyMMdd}"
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
        public void ReadImage()
        {
            try
            {
                var camId = CurrentRotateCalibrationData.CameraId.ToString();
                var cam = _service.Cameras.FirstOrDefault(o => o.Name == camId);
                var exposure = _service.CameraParamList.FirstOrDefault(o => o.Name == cam.Name).ExposureList[(int)EExposureType.RotateCalib];//旋转标定曝光值
                var op = cam.GetOneFrameWithExposure((float)exposure);
                if (op.IsSuccess)
                {
                    HWindow.DetachBackgroundFromWindow();
                    HWindow.AttachBackgroundToWindow(op.Content1);
                    if (IsSave)
                    {
                        string path = Path.Combine(CommonInfo.CalibrationImageDirectory, $"RotateImageTemp");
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
        private HPointRC CaptureImagePoint(CameraId cameraId)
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
                var exposure = _service.CameraParamList.FirstOrDefault(o => o.Name == cam?.Name)?.ExposureList[(int)EExposureType.RotateCalib];//旋转标定曝光值
                var op = cam.GetOneFrameWithExposure((float)exposure);
                if (!op.IsSuccess)
                {
                    IPlatformService.Default.ShowToastMessage("取图失败");
                    return null;
                }
                if (IsSave)
                {
                    string path = Path.Combine(CommonInfo.CalibrationImageDirectory, $"RotateImageSource");
                    Directory.CreateDirectory(path);
                    op.Content1.WriteImage("bmp", 0, Path.Combine(path, DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")));
                }
                hImage = op.Content1;
            }

            var res = IPlatformService.Default.GetSingleton<VisionHelper>().GetNineRotateMark(hImage, HWindow);
            if (!res.IsSuccess)
            {
                IPlatformService.Default.ShowToastMessage("获取Mark点失败");
                return null;
            }
            HalconHelper.SaveImageAsync(HWindow, Path.Combine(CommonInfo.CalibrationImageDirectory, "RotateImageHandled", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")));
            return res.Content;
        }

        // 辅助方法：获取当前位置
        private async Task<HPointXY> GetCurrentPosition()
        {
            if (CommonInfo.Demo)
            {
                return new HPointXY
                {
                    R = index * 3  // 替换为实际的位置数据
                };
            }
            var taskX = motion.GetCurrentPositionAsync((int)EAxisName.PrintX);
            var taskY = motion.GetCurrentPositionAsync((int)EAxisName.PrintY);
            var taskAngle = motion.GetCurrentPositionAsync((int)EAxisName.PrintT);

            await Task.WhenAll(taskX, taskY, taskAngle);
            return new HPointXY
            {
                X = taskX.Result.Content,  // 替换为实际的位置数据
                Y = taskY.Result.Content, // 替换为实际的位置数据
                R = taskAngle.Result.Content  // 替换为实际的位置数据
            };
        }
        #endregion
    }
}
