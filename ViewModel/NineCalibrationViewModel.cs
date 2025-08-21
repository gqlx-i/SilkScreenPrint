using HandyControl.Expression.Media;
using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.MotionControl;
using IModule.FDLPT.PLC;
using IModule.FDLPT.ViewModel.Page;
using IModule.FDLPT.Vision;
using Master.Core.Extensions;
using Master.Core.Module;
using Master.ProtocolHub;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace IModule.FDLPT.ViewModel
{
    public partial class NineCalibrationViewModel : ObservableRecipient
    {
        private string _calibrationFilePath = Path.Combine(CommonInfo.CalibrationFileDirectory, "NineCalibrationData.json");
        private GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();
        #region ObservableProperty
        [ObservableProperty]
        private NineCalibrationData _currentNineCalibrationData;
        [ObservableProperty]
        private TableId _selectedTableId;
        [ObservableProperty]
        private bool _isSave = false; // 是否保存图像
        #endregion

        public HWindow HWindow { get; set; }
        int index;
        IPLCOperation plc;
        MotionController motion;

        // 创建取消令牌
        private CancellationTokenSource cts = new CancellationTokenSource();
        public NineCalibrationViewModel()
        {
            // 初始化当前标定数据
            CurrentNineCalibrationData = _service.CameraCalibrationData.CamToNineCalibration;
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
                MessageBox.Show($"吸真空失败\n: {ex.Message}");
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

                if (CurrentNineCalibrationData == null)
                {
                    MessageBox.Show("请先选择相机！");
                    return;
                }

                //打开光源
                

                //清除已有点
                CurrentNineCalibrationData.ClearCalData();

                // 计算采集点数量
                int numPointsX = (int)Math.Floor((CurrentNineCalibrationData.EndX - CurrentNineCalibrationData.StartX) / CurrentNineCalibrationData.IntervalX) + 1;
                int numPointsY = (int)Math.Floor((CurrentNineCalibrationData.EndY - CurrentNineCalibrationData.StartY) / CurrentNineCalibrationData.IntervalY) + 1;

                LogManager.GetInstance().Log(ELogType.Debug, $"开始九点标定采集，点数：{numPointsX}x{numPointsY}");

                index = 1;
                for (int i = 0; i < numPointsX && !cts.Token.IsCancellationRequested; i++)
                {
                    for (int j = 0; j < numPointsY && !cts.Token.IsCancellationRequested; j++)
                    {
                        try
                        {
                            // 检查是否取消
                            if (cts.Token.IsCancellationRequested)
                            {
                                LogManager.GetInstance().Log(ELogType.Info, "采集已取消");
                                return;
                            }

                            double x = CurrentNineCalibrationData.StartX + i * CurrentNineCalibrationData.IntervalX;
                            double y = CurrentNineCalibrationData.StartY + j * CurrentNineCalibrationData.IntervalY;
                            HPointXY targetPos = new HPointXY(x, y);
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
                                //MessageBox.Show(info);
                                //return;
                            }

                            await Task.Delay(1000);
                            // 获取图像点和物理坐标
                            var pointRC = CaptureImagePoint(CurrentNineCalibrationData.CameraId);
                            if (pointRC == null)
                            {
                                IPlatformService.Default.ShowToastMessage("获取图像点失败");
                                return;
                            }
                            var pointXY = await GetCurrentPosition();

                            // 创建新的标定点
                            var point = new CalibrationPoint
                            {
                                Index = index++,
                                CaptureTime = DateTime.Now,
                                PointRC = pointRC,
                                PointXY = pointXY
                            };

                            // 在UI线程上添加数据
                            await Application.Current.Dispatcher.InvokeAsync(() =>
                            {
                                CurrentNineCalibrationData.CalibrationPoints.Add(point);
                                OnPropertyChanged(nameof(CurrentNineCalibrationData));
                            }, System.Windows.Threading.DispatcherPriority.Normal, cts.Token);

                            LogManager.GetInstance().Log(ELogType.Debug,
                                $"采集点 ({pointXY.X}, {pointXY.Y}): PointRC({pointRC.Row}, {pointRC.Column})");
                        }
                        catch (OperationCanceledException)
                        {
                            LogManager.GetInstance().Log(ELogType.Info, "采集已取消");
                            return;
                        }
                        catch (Exception ex)
                        {
                            LogManager.GetInstance().Log(ELogType.Error,
                                $"采集点失败: {ex.Message}");
                        }
                    }
                }

                if (cts.Token.IsCancellationRequested)
                {
                    LogManager.GetInstance().Log(ELogType.Info, "采集已取消");
                }
                else
                {
                    LogManager.GetInstance().Log(ELogType.Info, "采集完成");
                }
            }
            catch (OperationCanceledException)
            {
                LogManager.GetInstance().Log(ELogType.Info, "采集已取消");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"采集失败: {ex.Message}");
                LogManager.GetInstance().Log(ELogType.Error, $"采集失败: {ex.Message}");
            }
            finally
            {
                //await motion.SwitchLightAsync(0);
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
                if (CurrentNineCalibrationData?.CalibrationPoints == null || 
                    CurrentNineCalibrationData.CalibrationPoints.Count < 9)
                {
                    MessageBox.Show("标定点数量不足，至少需要9个点！");
                    return;
                }

                // 准备标定数据
                var pixelRows = CurrentNineCalibrationData.CalibrationPoints
                    .Select(p => (double)p.PointRC.Row!)
                    .ToArray();
                var pixelColumns = CurrentNineCalibrationData.CalibrationPoints
                    .Select(p => (double)p.PointRC.Column!)
                    .ToArray();
                var xs = CurrentNineCalibrationData.CalibrationPoints
                    .Select(p => (double)p.PointXY.X!)
                    .ToArray();
                var ys = CurrentNineCalibrationData.CalibrationPoints
                    .Select(p => (double)p.PointXY.Y!)
                    .ToArray();

                foreach (var item in Enum.GetValues<TableId>())
                {
                    // 1. 计算单应性矩阵
                    var res = IPlatformService.Default.GetSingleton<VisionHelper>().CalculateHomMat2D(xs, ys, pixelRows, pixelColumns,
                        _service.CameraCalibrationData.IntrinsicDatas[CameraId.Bottom].HCamParam,
                        _service.CameraCalibrationData.CamToTableCalibration[item].CameraExtrinsicDatas.FirstOrDefault(o=>o.CameraId == CameraId.Bottom)!.HPose!);
                    if (!res.IsSuccess)
                    {
                        MessageBox.Show($"计算HomMat2D矩阵失败: {res.Message}");
                        //return;
                    }
                    _service.CameraCalibrationData.CamToTableCalibration[item].Result = res.Content;

                    //测试
                    NewCompute(xs, ys, pixelRows, pixelColumns, _service.CameraCalibrationData.IntrinsicDatas[CameraId.Bottom].HCamParam);
                }

                LogManager.GetInstance().Log(ELogType.Debug, "完成九点标定计算");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"计算失败: {ex.Message}");
                LogManager.GetInstance().Log(ELogType.Error, $"计算失败: {ex.Message}");
            }
        }

        public void NewCompute(double[] xs, double[] ys, double[] rows, double[] columns, HTuple camParam)
        {
            HOperatorSet.VectorToPose(xs.Select(o => o / 1000).ToArray(), ys.Select(o => o / 1000).ToArray(), null, rows, columns, camParam, "planar_analytic", "error", out var pose, out var error);
            _service.CameraCalibrationData.CameraToAxisPose = pose;
        }

        /// <summary>
        /// 清除所有数据
        /// </summary>
        [RelayCommand]
        public void ClearData()
        {
            if (CurrentNineCalibrationData != null)
            {
                CurrentNineCalibrationData.ClearCalData();
                OnPropertyChanged(nameof(CurrentNineCalibrationData));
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
                if (CurrentNineCalibrationData != null)
                {
                    _service.CameraCalibrationData.CamToNineCalibration = CurrentNineCalibrationData;
                }

                var jsonData = JsonConvert.SerializeObject(_service.CameraCalibrationData.CamToNineCalibration, jsonSettings);
                File.WriteAllText(_calibrationFilePath, jsonData);

                MessageBox.Show("数据保存成功！");
                LogManager.GetInstance().Log(ELogType.Debug, $"保存九点标定数据到: {_calibrationFilePath}");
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
                NineCalibrationData? loadedData = JsonConvert.DeserializeObject<NineCalibrationData>(jsonData);

                if (loadedData != null)
                {
                    _service.CameraCalibrationData.CamToNineCalibration = loadedData;

                    CurrentNineCalibrationData = loadedData;


                    OnPropertyChanged(nameof(CurrentNineCalibrationData));

                    MessageBox.Show("数据加载成功！");
                    LogManager.GetInstance().Log(ELogType.Debug, $"加载九点标定数据从: {_calibrationFilePath}");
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

        }

        /// <summary>
        /// 拍照
        /// </summary>
        [RelayCommand]
        public void ReadImage()
        {
            try
            {
                var camId = CurrentNineCalibrationData.CameraId.ToString();
                var cam = _service.Cameras.FirstOrDefault(o => o.Name == camId);
                var exposure = _service.CameraParamList.FirstOrDefault(o => o.Name == cam.Name).ExposureList[(int)EExposureType.NineCalib];//九点标定曝光值
                var op = cam.GetOneFrameWithExposure((float)exposure);
                if (op.IsSuccess)
                {
                    HWindow.DetachBackgroundFromWindow();
                    HWindow.AttachBackgroundToWindow(op.Content1);
                    if (IsSave)
                    {
                        string path = Path.Combine(CommonInfo.CalibrationImageDirectory, $"NineImageTemp");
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
                var exposure = _service.CameraParamList.FirstOrDefault(o => o.Name == cam.Name).ExposureList[(int)EExposureType.NineCalib];//九点标定曝光值
                var op = cam.GetOneFrameWithExposure((float)exposure);
                if (!op.IsSuccess)
                {
                    IPlatformService.Default.ShowToastMessage("取图失败");
                    return null;
                }
                if (IsSave)
                {
                    string path = Path.Combine(CommonInfo.CalibrationImageDirectory, $"NineImageSource");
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
            HalconHelper.SaveImageAsync(HWindow, Path.Combine(CommonInfo.CalibrationImageDirectory, "NineImageHandled", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")));
            return res.Content;

        }

        // 辅助方法：获取当前位置
        private async Task<HPointXY> GetCurrentPosition()
        {
            if (CommonInfo.Demo)
            {
                return new HPointXY
                {
                    X = (index - 1) / 3 * 0.1,
                    Y = (index - 1) % 3 * 0.1,
                };
            }

            var x = motion.GetCurrentPositionAsync((int)EAxisName.PrintX);
            var y = motion.GetCurrentPositionAsync((int)EAxisName.PrintY);

            await Task.WhenAll(x, y);

            return new HPointXY
            {
                X = x.Result.Content,
                Y = y.Result.Content,
            };
        }
        #endregion
    }
}
