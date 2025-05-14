using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using Master.Core.Module;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Media3D;

namespace IModule.FDLPT.ViewModel
{
    public partial class BenchmarkTeachingViewModel : ObservableRecipient
    {
        private string _calibrationFilePath = Path.Combine(CommonInfo.CalibrationFileDirectory, "BenchmarkTeachingData.json");
        private GlobalService _service;// = IPlatformService.Default.GetSingleton<GlobalService>();
        #region ObservableProperty
        [ObservableProperty]
        private TableBenchmarkTeachingData _currentTableBenchmarkTeachingData;
        [ObservableProperty]
        private TableId _selectedTableId;
        #endregion

        public HWindow HWindow { get; set; }

        // 创建取消令牌
        private CancellationTokenSource cts = new CancellationTokenSource();
        public BenchmarkTeachingViewModel()
        {
            _service = IPlatformService.Default.GetSingleton<GlobalService>();
            // 初始化当前标定数据
            _selectedTableId = TableId.A;
            _service.CameraCalibrationData.TableBenchmarkTeachingData.TryGetValue(SelectedTableId, out TableBenchmarkTeachingData tableBenchmarkTeachingData);
            CurrentTableBenchmarkTeachingData = tableBenchmarkTeachingData;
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

        /// <summary>
        /// 印刷
        /// </summary>
        [RelayCommand]
        public void Print()
        {

        }

        /// <summary>
        /// 计算标定结果
        /// </summary>
        [RelayCommand]
        public void Compute()
        {
            try
            {

                // 准备标定数据
                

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
        /// <summary>
        /// 清除所有数据
        /// </summary>
        public void ClearData()
        {
            foreach (var table in _service.CameraCalibrationData.TableBenchmarkTeachingData)
            {
                foreach (var camData in table.Value.BenchmarkTeachingDatas)
                {
                    camData.BasePosition = new HPointRC();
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
                var jsonData = JsonConvert.SerializeObject(_service.CameraCalibrationData.TableBenchmarkTeachingData, jsonSettings);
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
                    _service.CameraCalibrationData.CamToExtrinsicCalibration = loadedData;

                    // 更新当前视图数据
                    _service.CameraCalibrationData.TableBenchmarkTeachingData.TryGetValue(SelectedTableId, out var tableBenchmarkTeachingData);
                    CurrentTableBenchmarkTeachingData = tableBenchmarkTeachingData;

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
                    sb.AppendLine("相机Id,像素X,像素Y");

                    // 添加数据行
                    foreach (var item in CurrentTableBenchmarkTeachingData.BenchmarkTeachingDatas)
                    {
                        sb.AppendLine($"{item.CameraId}," +
                                    $"{item.BasePosition.Row}," +
                                    $"{item.BasePosition.Column},");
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
                CurrentTableBenchmarkTeachingData.BenchmarkTeachingDatas.ForEach(o =>
                {
                    var cam = _service.Cameras.FirstOrDefault(c => c.CameraParam.Name == o.CameraId.ToString());
                    var exposure = cam.CameraParam.ExposureList[2];//外参标定曝光值
                    var op = cam.ReadSoftTriggerHImageWithExposureTime(exposure, true);
                    if (op.IsSuccess)
                    {
                        op.Content.GetImageSize(out HTuple width, out HTuple height);
                        HWindow.SetPart(0.0, 0, width - 1, height - 1);
                        HWindow.DetachBackgroundFromWindow();
                        HWindow.AttachBackgroundToWindow(op.Content);

                        if ((bool)param)
                        {
                            op.Content.WriteImage("png", 0, o.CameraId.ToString());
                        }
                        op.Content.Dispose();
                    }
                });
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
