using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace IModule.FDLPT.ViewModel
{
    public partial class NineCalibrationViewModel : ObservableRecipient
    {
        private string _calibrationFilePath = Path.Combine(CommonInfo.CalibrationFileDirectory, "NineCalibrationData.json");
        #region ObservableProperty
        [ObservableProperty]
        private List<CameraId> _cameras;
        [ObservableProperty]
        private CameraId _selectedCamera;
        [ObservableProperty]
        private NineCalibrationData _currentNineCalibrationData;

        partial void OnSelectedCameraChanged(CameraId value)
        {
            GlobalService.CameraCalibrationData.CamToNineCalibration.TryGetValue(value, out var nineCalibrationData);
            CurrentNineCalibrationData = nineCalibrationData ?? new NineCalibrationData { CameraId = value };
        }
        #endregion

        public HWindow HWindow { get; set; }

        // 创建取消令牌
        private CancellationTokenSource cts = new CancellationTokenSource();
        public NineCalibrationViewModel()
        {
            Cameras = new List<CameraId>()
            {
                CameraId.Camera4,
                CameraId.Camera6
            };
            SelectedCamera = Cameras[0];
            
            // 初始化当前标定数据
            GlobalService.CameraCalibrationData.CamToNineCalibration.TryGetValue(SelectedCamera, out var nineCalibrationData);
            CurrentNineCalibrationData = nineCalibrationData ?? new NineCalibrationData { CameraId = SelectedCamera };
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

        [RelayCommand]
        public async Task StartCapture()
        {
            try
            {
                if (CurrentNineCalibrationData == null)
                {
                    MessageBox.Show("请先选择相机！");
                    return;
                }

                //清除已有点
                CurrentNineCalibrationData.ClearCalData();

                // 计算采集点数量
                int numPointsX = (int)Math.Floor((CurrentNineCalibrationData.EndX - CurrentNineCalibrationData.StartX) / CurrentNineCalibrationData.IntervalX) + 1;
                int numPointsY = (int)Math.Floor((CurrentNineCalibrationData.EndY - CurrentNineCalibrationData.StartY) / CurrentNineCalibrationData.IntervalY) + 1;

                LogManager.GetInstance().Log(ELogType.Debug, $"开始九点标定采集，点数：{numPointsX}x{numPointsY}");

                int pointIndex = 1;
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

                            // TODO: 移动到指定位置
                            await Task.Delay(500, cts.Token); // 等待移动完成，添加取消令牌

                            // 获取图像点和物理坐标
                            var pointRC = await CaptureImagePoint(SelectedCamera);
                            var pointXY = new HPointXY { X = x, Y = y };

                            // 创建新的标定点
                            var point = new CalibrationPoint
                            {
                                Index = pointIndex++,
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
                                $"采集点 ({x}, {y}): PointRC({pointRC.Row}, {pointRC.Column})");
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
                            if (!cts.Token.IsCancellationRequested)
                            {
                                throw; // 如果不是因为取消导致的异常，则重新抛出
                            }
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
                if (CurrentNineCalibrationData?.CalibrationPoints == null || 
                    CurrentNineCalibrationData.CalibrationPoints.Count < 9)
                {
                    MessageBox.Show("标定点数量不足，至少需要9个点！");
                    return;
                }

                // 准备标定数据
                var pixelPoints = CurrentNineCalibrationData.CalibrationPoints
                    .Select(p => new { p.PointRC.Row, p.PointRC.Column })
                    .ToList();

                var worldPoints = CurrentNineCalibrationData.CalibrationPoints
                    .Select(p => new { p.PointXY.X, p.PointXY.Y })
                    .ToList();

                // TODO: 实现九点标定算法
                // 1. 计算单应性矩阵
                // CurrentNineCalibrationData.HomographyMatrix = CalculateHomography(pixelPoints, worldPoints);

                LogManager.GetInstance().Log(ELogType.Debug, "完成九点标定计算");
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
                    GlobalService.CameraCalibrationData.CamToNineCalibration[SelectedCamera] = CurrentNineCalibrationData;
                }

                var jsonData = JsonConvert.SerializeObject(GlobalService.CameraCalibrationData.CamToNineCalibration, jsonSettings);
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
                var loadedData = JsonConvert.DeserializeObject<Dictionary<CameraId, NineCalibrationData>>(jsonData);

                if (loadedData != null)
                {
                    GlobalService.CameraCalibrationData.CamToNineCalibration = loadedData;
                    loadedData.TryGetValue(SelectedCamera, out var nineCalibrationData);
                    CurrentNineCalibrationData = nineCalibrationData;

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
        public void ReadImage(object param)
        {
            try
            {
                var cam = GlobalService.Cameras.FirstOrDefault(o => o.CameraParam.Name == SelectedCamera.ToString());
                var exposure = cam.CameraParam.ExposureList[2];//外参标定曝光值
                var op = cam.ReadSoftTriggerHImageWithExposureTime(exposure, true);
                if (op.IsSuccess)
                {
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
