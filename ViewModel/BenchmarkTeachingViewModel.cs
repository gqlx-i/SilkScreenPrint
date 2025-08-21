using HalconDotNet;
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
using MathNet.Numerics;
using Newtonsoft.Json;
using OpenTK.Audio.OpenAL;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Media3D;

namespace IModule.FDLPT.ViewModel
{
    public partial class BenchmarkTeachingViewModel : ObservableRecipient, ILoad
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
            Info = "";
            bool res = _service.CameraCalibrationData.TableBenchmarkTeachingData.TryGetValue(value, out TableBenchmarkTeachingData tableBenchmarkTeachingData);
            if (res)
            {
                if (tableBenchmarkTeachingData == null)
                {
                    tableBenchmarkTeachingData = new TableBenchmarkTeachingData();
                }
                CurrentTableBenchmarkTeachingData = tableBenchmarkTeachingData;
            }
            else
            {
                CurrentTableBenchmarkTeachingData = new TableBenchmarkTeachingData();
                _service.CameraCalibrationData.TableBenchmarkTeachingData.Add(value, CurrentTableBenchmarkTeachingData);
            };
            UpdateStatus();
        }
        [ObservableProperty]
        private bool _isSave;
        [ObservableProperty]
        private string _info;
        [ObservableProperty]
        private bool _isVacuumOn;
        [ObservableProperty]
        private bool _isLightOn;
        #endregion

        public Dictionary<CameraId, HWindow> HWindows { get; set; } = new Dictionary<CameraId, HWindow>();

        // 创建取消令牌
        private CancellationTokenSource cts = new CancellationTokenSource();
        private MotionController motion;
        IPLCOperation plc;
        private object stopwatch;

        public BenchmarkTeachingViewModel()
        {
            motion = IPlatformService.Default.GetSingleton<IMotionController, MotionController>();
            plc = IPlatformService.Default.GetSingleton<IPLCOperation>();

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
        //        MessageBox.Show($"破真空成功");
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
                MessageBox.Show($"转台旋转失败: {ex.Message}");
            }
        }

        /// <summary>
        /// XYT轴回零
        /// </summary>
        [RelayCommand]
        public async Task MoveXYTToZeroAsync()
        {
            Stopwatch sw = Stopwatch.StartNew();
            try
            {
                HPointXY targetPos = new HPointXY()
                {
                    X = 0,
                    Y = 0,
                    R = 0
                };
                await motion.MoveXYTWithOffset(WorkPos.Pos2, targetPos, true);
                
                while (sw.ElapsedMilliseconds < 1000 * 3)
                {
                    List<Task<OperateResult<float>>> tasks = new List<Task<OperateResult<float>>>();
                    tasks.Add(motion.GetCurrentPositionAsync((int)EAxisName.PrintX));
                    tasks.Add(motion.GetCurrentPositionAsync((int)EAxisName.PrintY));
                    tasks.Add(motion.GetCurrentPositionAsync((int)EAxisName.PrintT));
                    
                    await Task.WhenAll(tasks);

                    if (tasks.Any(o => !o.Result.IsSuccess))
                    {
                        MessageBox.Show("轴当前位置读取失败");
                        return;
                    }
                    if (tasks.Any(o => o.Result.Content != 0))
                    {
                        await Task.Delay(200);
                    }
                    else
                    {
                        MessageBox.Show("轴回零完成");
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"回零异常\n{ex.Message}");
            }
            finally
            {
                sw.Stop();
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
        public async Task StartCapture()
        {
            try
            {
                string way = "multi_circle";
                CameraId[] cameraIds = CommonInfo.MarkCamIdGroup;
                Parallel.ForEach(cameraIds, o =>
                {
                    var cam = _service.Cameras.FirstOrDefault(c => c.Name == o.ToString());
                    var exposure = _service.CameraParamList.FirstOrDefault(o => o.Name == cam.Name).ExposureList[(int)EExposureType.TeachingCalib];//示教标定曝光值
                    var op = cam.GetOneFrameWithExposure((float)exposure);
                    if (op.IsSuccess)
                    {
                        HWindows.TryGetValue(o, out HWindow win);
                        win.SetPart(0, 0, -2, -2);
                        if (IsSave)
                        {
                            string path = Path.Combine(CommonInfo.CalibrationImageDirectory, "BaseTeachImageSource", $"{SelectedTableId}", o.GetDescription());
                            Directory.CreateDirectory(path);
                            op.Content1.WriteImage("bmp", 0, Path.Combine(path, DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")));
                        }
                        var res = IPlatformService.Default.GetSingleton<VisionHelper>().GetPrintMark(op.Content1, win, new HTuple(way, o.ToString().ToLower()));
                        if (!res.IsSuccess)
                        {
                            MessageBox.Show("识别Mark点失败");
                            return;
                        }
                        HalconHelper.SaveImageAsync(win, Path.Combine(CommonInfo.CalibrationImageDirectory, "BaseTeachImageHandled", $"{SelectedTableId}", o.GetDescription(), DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")));
                        
                        CurrentTableBenchmarkTeachingData.BenchmarkTeachingDatas.FirstOrDefault(obj => obj.MarkId == o).PrintMark = res.Content[0];
                        CurrentTableBenchmarkTeachingData.BenchmarkTeachingDatas.FirstOrDefault(obj => obj.MarkId == o).CornerMark = res.Content[^1] ?? null;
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
        }

        [RelayCommand]
        public void Compute()
        {
            Info = "";
            HTuple printWx = new HTuple();
            HTuple printWy = new HTuple();
            var printRows = CurrentTableBenchmarkTeachingData.BenchmarkTeachingDatas.Select(p => (double)p.PrintMark.Row).ToArray();
            var printColumns = CurrentTableBenchmarkTeachingData.BenchmarkTeachingDatas.Select(p => (double)p.PrintMark.Column).ToArray();

            for (int i = 0; i < CommonInfo.MarkCamIdGroup.Length; i++)
            {
                var camParam = _service.CameraCalibrationData.IntrinsicDatas[CommonInfo.MarkCamIdGroup[i]].CamParam;
                var pose = _service.CameraCalibrationData.CamToTableCalibration[SelectedTableId].CameraExtrinsicDatas.FirstOrDefault(o => o.CameraId == CommonInfo.MarkCamIdGroup[i])?.Pose;
                HOperatorSet.ImagePointsToWorldPlane(camParam, pose, printRows[i], printColumns[i], "mm", out HTuple worldX, out HTuple worldY);
                printWx.Append(worldX);
                printWy.Append(worldY);
            }

            for (int i = 0; i < 4; i++)
            {
                CurrentTableBenchmarkTeachingData.BenchmarkTeachingDatas[i].MultiCornerBorderMark.X = printWx.DArr[i];
                CurrentTableBenchmarkTeachingData.BenchmarkTeachingDatas[i].MultiCornerBorderMark.Y = printWy.DArr[i];
            }

            IPlatformService.Default.GetSingleton<VisionHelper>().ShowDistance(printWx, printWy, out HTuple distance);

            Info += $"叠印:{distance}\n";

            #region 单印计算
            HTuple cornerWx = new HTuple();
            HTuple cornerWy = new HTuple();
            var cornerRows = CurrentTableBenchmarkTeachingData.BenchmarkTeachingDatas.Select(p => (double)p.CornerMark.Row).ToArray();
            var cornerColumns = CurrentTableBenchmarkTeachingData.BenchmarkTeachingDatas.Select(p => (double)p.CornerMark.Column).ToArray();

            for (int i = 0; i < CommonInfo.MarkCamIdGroup.Length; i++)
            {
                var camParam = _service.CameraCalibrationData.IntrinsicDatas[CommonInfo.MarkCamIdGroup[i]].CamParam;
                var pose = _service.CameraCalibrationData.CamToTableCalibration[SelectedTableId].CameraExtrinsicDatas.FirstOrDefault(o => o.CameraId == CommonInfo.MarkCamIdGroup[i])?.Pose;
                HOperatorSet.ImagePointsToWorldPlane(camParam, pose, cornerRows[i], cornerColumns[i], "mm", out HTuple worldX, out HTuple worldY);
                cornerWx.Append(worldX);
                cornerWy.Append(worldY);
            }

            HOperatorSet.AngleLx(cornerWx[0], cornerWy[0], cornerWx[1], cornerWy[1], out var cornerAngle);
            HOperatorSet.AngleLx(printWx[0], printWy[0], printWx[1], printWy[1], out var printAngle);
            HOperatorSet.VectorAngleToRigid(cornerWx.TupleMean(), cornerWy.TupleMean(), cornerAngle, printWx.TupleMean(), printWy.TupleMean(), printAngle, out var homMat2D);
            HOperatorSet.AffineTransPoint2d(homMat2D, cornerWx, cornerWy, out var qx, out var qy);

            var fourdistance = ((qx - printWx) * (qx - printWx) + (qy - printWy) * (qy - printWy)).TupleSqrt();
            Info += $"单印Mark点与反推的角点之间的距离：{fourdistance}";

            for (int i = 0; i < 4; i++)
            {
                CurrentTableBenchmarkTeachingData.BenchmarkTeachingDatas[i].SingleCornerBorderMark.X = qx.DArr[i];
                CurrentTableBenchmarkTeachingData.BenchmarkTeachingDatas[i].SingleCornerBorderMark.Y = qy.DArr[i];
            }
            #endregion

            var rotateCalibPix = _service.CameraCalibrationData.CamToRotateCalibration.CalibrationPoints.FirstOrDefault(o => o.PointXY.R == 0)?.PointRC;
            var bottomCamParam = _service.CameraCalibrationData.IntrinsicDatas[CameraId.Bottom].CamParam;
            var bottomPose = _service.CameraCalibrationData.CamToTableCalibration[SelectedTableId].CameraExtrinsicDatas.FirstOrDefault(o => o.CameraId == CameraId.Bottom)?.Pose;
            HOperatorSet.ImagePointsToWorldPlane(bottomCamParam, bottomPose, (double)rotateCalibPix.Row, (double)rotateCalibPix.Column, "mm", out HTuple wx1, out HTuple wy1);
            CurrentTableBenchmarkTeachingData.RotateMark.X = wx1.D;
            CurrentTableBenchmarkTeachingData.RotateMark.Y = wy1.D;

            #region 验证测试
            //var tableCalibData = _service.CameraCalibrationData.CamToTableCalibration[SelectedTableId];
            //var intrinsicData = _service.CameraCalibrationData.IntrinsicDatas;
            //List<HTuple> camParams = [];
            //List<HTuple> camPoses = [];
            //foreach (var item in CommonInfo.MarkCamIdGroup)
            //{
            //    camPoses.Add(tableCalibData.CameraExtrinsicDatas.FirstOrDefault(o => o.CameraId == item).HPose);
            //    camParams.Add(intrinsicData[item].HCamParam);
            //}

            //double[] CurRows = new double[4];
            //double[] CurColumns = new double[4];
            //for (int i = 0; i < 4; i++)
            //{
            //    var pose = camPoses[i];
            //    var campar = camParams[i];
            //    HOperatorSet.PoseToHomMat3d(pose, out var homMat3D);
            //    HOperatorSet.AffineTransPoint3d(homMat3D, qx[i], qy[i], 0.0, out var qx1, out var qy1, out var qz1);
            //    HOperatorSet.Project3dPoint(qx1, qy1, qz1, campar, out var row1, out var column1);
            //    CurRows[i] = row1;
            //    CurColumns[i] = column1;
            //}
            //HPointRC[] x = Enumerable.Range(0, 4).Select(o => new HPointRC(CurRows[o], CurColumns[o])).ToArray();
            //IPlatformService.Default.GetSingleton<ProcessController>().CalculateOffsetMulti(x);
            #endregion
        }

        /// <summary>
        /// 清除所有数据
        /// </summary>
        [RelayCommand]
        public void ClearData()
        {
            foreach (var table in _service.CameraCalibrationData.TableBenchmarkTeachingData)
            {
                table.Value.BenchmarkTeachingDatas.Clear();
                foreach (var id in CommonInfo.MarkCamIdGroup)
                {
                    table.Value.BenchmarkTeachingDatas.Add(new BenchmarkTeachingData(id));
                }
                table.Value.RotateMark = new HPointXY();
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
                var loadedData = JsonConvert.DeserializeObject<Dictionary<TableId, TableBenchmarkTeachingData>>(jsonData);

                if (loadedData != null)
                {
                    // 更新全局数据
                    _service.CameraCalibrationData.TableBenchmarkTeachingData = loadedData;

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

                    // 添加单相机数据行
                    foreach (var item in CurrentTableBenchmarkTeachingData.BenchmarkTeachingDatas)
                    {
                        sb.AppendLine($"{item.MarkId},"+
                            $"{item.PrintMark.Row}," +
                                    $"{item.PrintMark.Column},");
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

        [RelayCommand]
        public async Task ComputeRate()
        {
            try
            {
                var vision = IPlatformService.Default.GetSingleton<VisionHelper>();
                var tableCalibData = _service.CameraCalibrationData.CamToTableCalibration[SelectedTableId];
                var intrinsicData = _service.CameraCalibrationData.IntrinsicDatas;
                string way = "multi_circle";
                CameraId[] cameraIds = CommonInfo.MarkCamIdGroup;
                List<HPointRC> curRCs = [];
                cameraIds.ForEach(item =>
                {
                    var cam = _service.Cameras.FirstOrDefault(c => c.Name == item.ToString());
                    var exposure = _service.CameraParamList.FirstOrDefault(o => o.Name == cam.Name).ExposureList[(int)EExposureType.TeachingCalib];//示教标定曝光值
                    var op = cam.GetOneFrameWithExposure((float)exposure);
                    if (op.IsSuccess)
                    {
                        HWindows.TryGetValue(item, out HWindow win);
                        win.SetPart(0, 0, -2, -2);
                        var res = vision.GetProductMark(op.Content1, win, new HTuple(way, item.ToString().ToLower()));
                        if (!res.IsSuccess)
                        {
                            MessageBox.Show("识别Mark点失败");
                            return;
                        }
                        curRCs.Add(res.Content.FirstOrDefault());
                    }
                });

                int i = 0;
                List<double> wx = [];
                List<double> wy = [];
                foreach (var item in CommonInfo.MarkCamIdGroup)
                {
                    var camPose = tableCalibData.CameraExtrinsicDatas.FirstOrDefault(o => o.CameraId == item).HPose;
                    var camParam = intrinsicData[item].HCamParam;
                    HOperatorSet.ImagePointsToWorldPlane(camParam, camPose, curRCs[i].Row, curRCs[i].Column, "mm", out var x, out var y);
                    i++;
                    wx.Add(x);
                    wy.Add(y);
                }
                HPointXY[] baseXYs;
                //if (_service.SystemConfig.IsOverPrint)
                {
                    baseXYs = CurrentTableBenchmarkTeachingData.BenchmarkTeachingDatas.Select(o => o.MultiCornerBorderMark).ToArray();
                }
                //else
                {
                    //baseXYs = CurrentTableBenchmarkTeachingData.BenchmarkTeachingDatas.Select(o => o.SingleCornerBorderMark).ToArray();
                }
                HOperatorSet.VectorToRigid(baseXYs.Select(o => (double)o.X).ToArray(), baseXYs.Select(o => (double)o.Y).ToArray(), wx.ToArray(), wy.ToArray(), out var homMat2D);
                HOperatorSet.AffineTransPoint2d(homMat2D, baseXYs.Select(o => (double)o.X).ToArray(), baseXYs.Select(o => (double)o.Y).ToArray(), out var qx, out var qy);
                HOperatorSet.HomMat2dToAffinePar(homMat2D, out var _, out var _, out var phi, out var _, out var _, out var _);
                var rate = _service.CameraCalibrationData.CamToRotateCalibration.EndAngle / phi;
                LogManager.GetInstance().Log(ELogType.Debug, "齿轮比计算完成");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"齿轮比计算失败: {ex.Message}");
                LogManager.GetInstance().Log(ELogType.Error, $"齿轮比计算失败: {ex.Message}");
            }
        }
        #endregion

        [RelayCommand]
        public void Exit()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }

        public void PreLoad()
        {
            UpdateStatus();
        }
    }
}
