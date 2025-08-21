using HandyControl.Expression.Media;
using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.MotionControl;
using IModule.FDLPT.PLC;
using IModule.FDLPT.View;
using IModule.FDLPT.Vision;
using Master.Core;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static IModule.FDLPT.ViewModel.CalibCheckViewModel;

namespace IModule.FDLPT.ViewModel
{
    public partial class CalibCheckViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private CalibCheckModel<HPointXY> _nineCalibCheck;
        [ObservableProperty]
        private CalibCheckModel<HPointRC> _rotateCalibCheck;
        [ObservableProperty]
        private TableId _selectedTableId;

        private MotionController _motion;
        public HWindow HWindow { get; set; }
        int index;
        IPLCOperation plc;
        private GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();
        MotionController motion;
        // 创建取消令牌
        private CancellationTokenSource cts = new CancellationTokenSource();

        public CalibCheckViewModel()
        {
            NineCalibCheck = new CalibCheckModel<HPointXY>();
            NineCalibCheck.Params.Add(new LabelData<float>("StartX", 0));
            NineCalibCheck.Params.Add(new LabelData<float>("StartY", 0));
            NineCalibCheck.Params.Add(new LabelData<float>("EndX", 0));
            NineCalibCheck.Params.Add(new LabelData<float>("EndY", 0));
            NineCalibCheck.Params.Add(new LabelData<float>("IntervalX", 0));
            NineCalibCheck.Params.Add(new LabelData<float>("IntervalY", 0));

            RotateCalibCheck = new CalibCheckModel<HPointRC>();
            RotateCalibCheck.Params.Add(new LabelData<float>("StartAngle", 0));
            RotateCalibCheck.Params.Add(new LabelData<float>("EndAngle", 0));
            RotateCalibCheck.Params.Add(new LabelData<float>("IntervalAngle", 0));

            _motion = IPlatformService.Default.GetSingleton<IMotionController, MotionController>();
        }

        [RelayCommand]
        public async Task NineStartCapture()
        {
            try
            {
                cts = new CancellationTokenSource();
                //清除已有点
                NineCalibCheck.CheckDatas.Clear();

                float startX = NineCalibCheck.Params.GetDataByLabel<float>("StartX").Content;
                float endX = NineCalibCheck.Params.GetDataByLabel<float>("EndX").Content;
                float intervalX = NineCalibCheck.Params.GetDataByLabel<float>("IntervalX").Content;
                float startY = NineCalibCheck.Params.GetDataByLabel<float>("StartY").Content;
                float endY = NineCalibCheck.Params.GetDataByLabel<float>("EndY").Content;
                float intervalY = NineCalibCheck.Params.GetDataByLabel<float>("IntervalY").Content;
                // 计算采集点数量
                int numPointsX = (int)Math.Floor((endX - startX) / intervalX) + 1;
                int numPointsY = (int)Math.Floor((endY - startY) / intervalY) + 1;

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

                            double x = startX + i * intervalX;
                            double y = startY + j * intervalY;
                            HPointXY targetPos = new HPointXY(x, y);
                            var move = _motion.MoveXYTWithOffset(WorkPos.Pos2, targetPos, true);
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
                            var pointRC = NineCaptureImagePoint(CameraId.Bottom);
                            if (pointRC == null)
                            {
                                IPlatformService.Default.ShowToastMessage("获取图像点失败");
                                return;
                            }
                            var pointXY = await NineGetCurrentPosition();

                            // 创建新的标定点
                            var point = new NineCheckData
                            {
                                PixPoint = pointRC,
                                AxisPoint = pointXY,
                            };

                            // 在UI线程上添加数据
                            await Application.Current.Dispatcher.InvokeAsync(() =>
                            {
                                NineCalibCheck.CheckDatas.Add(point);
                                OnPropertyChanged(nameof(NineCalibCheck));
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
        public void NineStopCapture()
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
        public void NineCompute()
        {
            try
            {
                if (NineCalibCheck?.CheckDatas == null ||
                    NineCalibCheck.CheckDatas.Count < 9)
                {
                    MessageBox.Show("标定点数量不足，至少需要9个点！");
                    return;
                }

                // 准备标定数据
                var pixelRows = NineCalibCheck.CheckDatas
                    .Select(p => (double)((NineCheckData)p).PixPoint.Row!)
                    .ToArray();
                var pixelColumns = NineCalibCheck.CheckDatas
                    .Select(p => (double)((NineCheckData)p).PixPoint.Column!)
                    .ToArray();
                var xs = NineCalibCheck.CheckDatas
                    .Select(p => (double)((NineCheckData)p).AxisPoint.X!)
                    .ToArray();
                var ys = NineCalibCheck.CheckDatas
                    .Select(p => (double)((NineCheckData)p).AxisPoint.Y!)
                    .ToArray();

                var camparam = _service.CameraCalibrationData.IntrinsicDatas[CameraId.Bottom].HCamParam;
                var pose = _service.CameraCalibrationData.CamToTableCalibration[SelectedTableId].CameraExtrinsicDatas.FirstOrDefault(o => o.CameraId == CameraId.Bottom).HPose;
                HOperatorSet.ImagePointsToWorldPlane(camparam, pose, pixelRows, pixelColumns, "mm", out var calX, out var calY);
                HOperatorSet.AffineTransPoint2d(_service.CameraCalibrationData.CamToTableCalibration[SelectedTableId].HResult, calX, calY, out var qx, out var qy);
                for (int i= 0; i < NineCalibCheck.CheckDatas.Count; i++)
                {
                    ((NineCheckData)NineCalibCheck.CheckDatas[i]).CalPoint = new HPointXY(qx.DArr[i], qy.DArr[i]); 
                    ((NineCheckData)NineCalibCheck.CheckDatas[i]).DiffPoint = new HPointXY(qx.DArr[i] - xs[i], qy.DArr[i] - ys[i]);
                }

                LogManager.GetInstance().Log(ELogType.Debug, "完成九点验证计算");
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
        public void NineClearData()
        {
            if (NineCalibCheck != null)
            {
                NineCalibCheck.CheckDatas.Clear();
                OnPropertyChanged(nameof(NineCalibCheck));
            }
        }

        [RelayCommand]
        public async Task RotateStartCapture()
        {
            try
            {
                cts = new CancellationTokenSource();

                //清除已有点
                RotateCalibCheck.CheckDatas.Clear();

                float startAngle = RotateCalibCheck.Params.GetDataByLabel<float>("StartAngle").Content;
                float endAngle = RotateCalibCheck.Params.GetDataByLabel<float>("EndAngle").Content;
                float intervalAngle = RotateCalibCheck.Params.GetDataByLabel<float>("IntervalAngle").Content;

                if (intervalAngle <= 0)
                {
                    MessageBox.Show("旋转间隔必须大于0！");
                    return;
                }

                LogManager.GetInstance().Log(ELogType.Debug,
                    $"开始旋转中心标定数据采集，角度范围：{startAngle} -> {endAngle}，间隔：{intervalAngle}");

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
                        var move = _motion.MoveXYTWithOffset(WorkPos.Pos2, targetPos, true);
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
                        var pointRC = RotateCaptureImagePoint(CameraId.Bottom);
                        if (cts.Token.IsCancellationRequested) break;

                        var pointXY = await RotateGetCurrentPosition();
                        if (cts.Token.IsCancellationRequested) break;
                        
                        var row = _service.CameraCalibrationData.CamToRotateCalibration.RowFit.Interpolate((double)pointXY.R);
                        var column = _service.CameraCalibrationData.CamToRotateCalibration.ColumnFit.Interpolate((double)pointXY.R);


                        // 创建新的标定点
                        var point = new RotateCheckData
                        {
                            PixPoint = pointRC,
                            CalPoint = new HPointRC(row, column)
                        };

                        // 在UI线程上添加数据
                        await Application.Current.Dispatcher.InvokeAsync(() =>
                        {
                            RotateCalibCheck.CheckDatas.Add(point);
                            OnPropertyChanged(nameof(RotateCalibCheck));
                        }, System.Windows.Threading.DispatcherPriority.Normal, cts.Token);

                        LogManager.GetInstance().Log(ELogType.Debug,
                            $"采集点 PointRC({pointRC.Row}, {pointRC.Column})");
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
        public void RotateStopCapture()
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
        public void RotateCompute()
        {
            try
            {
                if (RotateCalibCheck?.CheckDatas == null ||
                    RotateCalibCheck.CheckDatas.Count < 9)
                {
                    MessageBox.Show("标定点数量不足，至少需要9个点！");
                    return;
                }

                foreach (var data in RotateCalibCheck.CheckDatas)
                {
                    var row = ((RotateCheckData)data).CalPoint.Row - ((RotateCheckData)data).PixPoint.Row;
                    var column = ((RotateCheckData)data).CalPoint.Column - ((RotateCheckData)data).PixPoint.Column;
                    ((RotateCheckData)data).DiffPoint = new HPointRC((double)row, (double)column);
                }


                LogManager.GetInstance().Log(ELogType.Debug, "完成旋转验证计算");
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
        public void RotateClearData()
        {
            if (RotateCalibCheck != null)
            {
                RotateCalibCheck.CheckDatas.Clear();
                OnPropertyChanged(nameof(RotateCalibCheck));
            }
        }

        #region 测试
        // 辅助方法：获取图像点坐标
        private HPointRC NineCaptureImagePoint(CameraId cameraId)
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
                if (NineCalibCheck.IsSaveImage)
                {
                    string path = Path.Combine(CommonInfo.CalibrationFileDirectory, $"NineCheckImageSource");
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
            HalconHelper.SaveImageAsync(HWindow, Path.Combine(CommonInfo.CalibrationFileDirectory, "NineCheckImageHandled", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")));
            return res.Content;

        }

        // 辅助方法：获取当前位置
        private async Task<HPointXY> NineGetCurrentPosition()
        {
            if (CommonInfo.Demo)
            {
                return new HPointXY
                {
                    X = (index - 1) / 3 * 0.1,
                    Y = (index - 1) % 3 * 0.1,
                };
            }

            var x = _motion.GetCurrentPositionAsync((int)EAxisName.PrintX);
            var y = _motion.GetCurrentPositionAsync((int)EAxisName.PrintY);

            await Task.WhenAll(x, y);

            return new HPointXY
            {
                X = x.Result.Content,
                Y = y.Result.Content,
            };
        }

        // 辅助方法：获取图像点坐标
        private HPointRC RotateCaptureImagePoint(CameraId cameraId)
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
                if (RotateCalibCheck.IsSaveImage)
                {
                    string path = Path.Combine(CommonInfo.CalibrationFileDirectory, $"RotateCheckImageSource");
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
            HalconHelper.SaveImageAsync(HWindow, Path.Combine(CommonInfo.CalibrationFileDirectory, "RotateCheckImageHandled", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")));
            return res.Content;

        }

        // 辅助方法：获取当前位置
        private async Task<HPointXY> RotateGetCurrentPosition()
        {
            if (CommonInfo.Demo)
            {
                return new HPointXY
                {
                    X = (index - 1) / 3 * 0.1,
                    Y = (index - 1) % 3 * 0.1,
                };
            }

            var x = _motion.GetCurrentPositionAsync((int)EAxisName.PrintX);
            var y = _motion.GetCurrentPositionAsync((int)EAxisName.PrintY);
            var t = _motion.GetCurrentPositionAsync((int)EAxisName.PrintT);

            await Task.WhenAll(x, y, t);

            return new HPointXY
            {
                X = x.Result.Content,
                Y = y.Result.Content,
                R = t.Result.Content,
            };
        }
        #endregion

        /// <summary>
        /// 关闭窗口
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }

        public partial class CalibCheckModel<T> : ObservableObject
        {
            [ObservableProperty]
            private ObservableCollection<CheckData<T>> _checkDatas;

            [ObservableProperty]
            private List<LabelData<float>> _params;
            [ObservableProperty]
            private bool _isSaveImage;

            public CalibCheckModel()
            {
                CheckDatas = new ObservableCollection<CheckData<T>>();
                Params = new List<LabelData<float>>();
                IsSaveImage = false;
            }
        }

        public partial class NineCheckData : CheckData<HPointXY>
        {
            [ObservableProperty]
            private HPointXY _axisPoint;

            public NineCheckData()
            {
                PixPoint = new HPointRC();
                AxisPoint = new HPointXY();
                CalPoint = new HPointXY();
                DiffPoint = new HPointXY();
            }
        }
        public partial class RotateCheckData : CheckData<HPointRC>
        {
            public RotateCheckData()
            {
                PixPoint = new HPointRC();
                CalPoint = new HPointRC();
                DiffPoint = new HPointRC();
            }
        }

        public interface ICheckData
        {

        }

        public partial class CheckData<T> : ObservableObject
        {
            [ObservableProperty]
            private HPointRC _pixPoint;
            [ObservableProperty]
            private T _calPoint;
            [ObservableProperty]
            private T _diffPoint;
        }
    }
}
