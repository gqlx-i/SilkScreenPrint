using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.MotionControl;
using IModule.FDLPT.Vision;
using Master.Core;
using Master.Core.Extensions;
using Master.Core.Module;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Media3D;

namespace IModule.FDLPT.ViewModel
{
    public partial class BenchmarkTeachingViewModel : ObservableRecipient
    {
        private string _calibrationFilePath = Path.Combine(CommonInfo.CalibrationFileDirectory, "BenchmarkTeachingData.json");
        private GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();
        #region ObservableProperty
        [ObservableProperty]
        private TableBenchmarkTeachingData _currentTableBenchmarkTeachingData;
        [ObservableProperty]
        private TableId _selectedTableId;
        partial void OnSelectedTableIdChanged(TableId value)
        {
            bool res = _service.CameraCalibrationData.TableBenchmarkTeachingData.TryGetValue(value, out TableBenchmarkTeachingData tableBenchmarkTeachingData);
            if (res)
            {
                if (tableBenchmarkTeachingData == null)
                {
                    tableBenchmarkTeachingData = new TableBenchmarkTeachingData(value);
                }
                CurrentTableBenchmarkTeachingData = tableBenchmarkTeachingData;
            }
            else
            {
                CurrentTableBenchmarkTeachingData = new TableBenchmarkTeachingData(value);
                _service.CameraCalibrationData.TableBenchmarkTeachingData.Add(value, CurrentTableBenchmarkTeachingData);
            };
        }
        [ObservableProperty]
        private bool _isSave;
        #endregion

        public Dictionary<CameraId, HWindow> HWindows { get; set; } = new Dictionary<CameraId, HWindow>();

        // 创建取消令牌
        private CancellationTokenSource cts = new CancellationTokenSource();
        private MotionController motion;
        
        public BenchmarkTeachingViewModel()
        {
            motion = IPlatformService.Default.GetSingleton<IMotionController, MotionController>();

            // 初始化当前标定数据   
            OnSelectedTableIdChanged(SelectedTableId);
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
                var op = await motion.SetTableVacuumAsync(SelectedTableId, true);
                if (!op.IsSuccess)
                {
                    MessageBox.Show($"吸真空失败: {op.Message}");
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
                var op = await motion.SetTableVacuumAsync(SelectedTableId, false);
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

        /// <summary>
        /// 印刷
        /// </summary>
        [RelayCommand]
        public async Task Print()
        {
            await motion.PrintAsync();
        }

        /// <summary>
        /// 计算标定结果
        /// </summary>
        [RelayCommand]
        public async Task Compute()
        {
            try
            {
               await motion.SwitchLightAsync(1);

                Parallel.ForEach(CurrentTableBenchmarkTeachingData.BenchmarkTeachingDatas, o =>
                {
                    var cam = _service.Cameras.FirstOrDefault(c => c.Name == o.CameraId.GetDescription());
                    var exposure = _service.CameraParamList.FirstOrDefault(o => o.Name == cam.Name).ExposureList[(int)EExposureType.TeachingCalib];//示教标定曝光值
                    var op = cam.GetOneFrameWithExposure((float)exposure);
                    if (op.IsSuccess)
                    {
                        if (IsSave)
                        {
                            op.Content1.WriteImage("png", 0, o.CameraId.ToString());
                        }
                        HWindows.TryGetValue(o.CameraId, out HWindow win);
                        var res = IPlatformService.Default.GetSingleton<VisionHelper>().GetPrintMark(op.Content1, win);
                        if (!res.IsSuccess)
                        {
                            res.SetFailure("识别Mark点失败");
                            return;
                        }
                        op.Content1.GetImageSize(out HTuple width, out HTuple height);
                        win.SetPart(0.0, 0, width - 1, height - 1);
                        win.DetachBackgroundFromWindow();
                        win.AttachBackgroundToWindow(op.Content1);
                        HalconHelper.SaveImageAsync(win, $"D:TEST_IMAGES//{o.CameraId}//Nine{DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")}");

                        o.BasePosition = res.Content;
                        op.Content1.Dispose();
                    }
                });
                LogManager.GetInstance().Log(ELogType.Debug, "基准示教完成");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"计算失败: {ex.Message}");
                LogManager.GetInstance().Log(ELogType.Error, $"计算失败: {ex.Message}");
            }
            finally
            {
                await motion.SwitchLightAsync(0);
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
                var loadedData = JsonConvert.DeserializeObject<Dictionary<TableId, TableData>>(jsonData);

                if (loadedData != null)
                {
                    // 更新全局数据
                    _service.CameraCalibrationData.CamToTableCalibration = loadedData;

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
        #endregion

        [RelayCommand]
        public void Exit()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }
    }
}
