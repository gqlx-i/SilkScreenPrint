using HalconDotNet;
using HandyControl.Data;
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
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;

namespace IModule.FDLPT.Common
{
    public class ProcessController
    {
        private readonly GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();
        private readonly MotionController _motion = IPlatformService.Default.GetSingleton<IMotionController, MotionController>();
        private readonly VisionHelper _vision = IPlatformService.Default.GetSingleton<VisionHelper>();
        private readonly ManualResetEventSlim _pauseEvent = new ManualResetEventSlim(true);
        private readonly AutoResetEvent _autoEvent = new AutoResetEvent(true);

        private static readonly object _lock = new object();
        private CancellationTokenSource _cts;
        private ProcessDataHelper? processA = null;
        private ProcessDataHelper? processB = null;

        public void Start()
        {
            if (_service.MainTaskRunStatus == RunStatus.Stop)
            {
                Initial();

            }
            _pauseEvent.Set();
            _service.Cameras.SetTriggerSourceCorrect(TriggerSource.Line1);
            _service.MainTaskRunStatus = RunStatus.Run;
        }

        public void Pause()
        {
            _pauseEvent.Reset();
            _service.MainTaskRunStatus = RunStatus.Pause;
            _service.Cameras.SetTriggerSourceCorrect(TriggerSource.Software);
        }

        public async void Stop()
        { 
            try
            {
                _cts.Cancel();
                _service.MainTaskRunStatus = RunStatus.Stop;
                _service.Cameras.SetTriggerSourceCorrect(TriggerSource.Software);
            }
            catch (OperationCanceledException)
            {
                // 正常的取消操作，可以忽略
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().LogError($"停止处理时发生错误: {ex.Message}");
            }
        }

        public ProcessController()
        {
            Initial();
        }

        public async void Initial()
        {
            //流程字典
            //var mode_op = _service.CurrentProduct.GetParamter<string>("Mode");
            //if (!mode_op.IsSuccess)
            //{
            //    MessageBox.Show("流程初始化失败，请检查Mode参数");
            //    _service.MainTaskRunStatus = RunStatus.Stop;
            //    return;
            //}
            //CameraId[] cameraIds = mode_op.Content != "single" ? CommonInfo.TopCamIdGroup : [CameraId.Check];
            processA = new ProcessDataHelper(CommonInfo.TopCamIdGroup.Length, "A");
            processB = new ProcessDataHelper(CommonInfo.TopCamIdGroup.Length, "B");
            _cts = new CancellationTokenSource();
            //_service.MainTaskRunStatus = RunStatus.Run;
        }

        public async Task ProcessImageAsync(HImage image, HWindow window, CameraId cameraId)
        {
            //LogManager.GetInstance().LogProcess("开始时间" + DateTime.Now.ToString("HH-mm-ss-ffff"));
            _pauseEvent.Wait();
            var process = processA!.TaskDic.ContainsKey(cameraId) ? processB : processA;

            //lock (_lock)
            //{
            //    if (process!.TriggerTable == null)
            //    {
            //        var table_op = _motion.GetCamTriggerTableId().GetAwaiter().GetResult();
            //        if (!table_op.IsSuccess)
            //        {
            //            LogManager.GetInstance().LogError($"获取台盘号失败\n{table_op.Message}");
            //            return;
            //        }
            //        process.TriggerTable = table_op.Content;
            //        LogManager.GetInstance().LogProcess($"当前台盘{process.TriggerTable.Value}");
            //    }
            //}
            
            //HalconHelper.SaveImageAsync(image, $"D:/RunSourceImage/{process.TriggerTable.Value}/{cameraId}/{DateTime.Now.ToString("yyyy_MM_dd")}/{DateTime.Now.ToString("HH_mm_ss_fff")}");
           
            Task<OperateResult<List<HPointRC>>> task;
            if (cameraId == CameraId.Check)
                task = LayoutCameraTask(image, window, process);
            else
                task = MarkCameraTask(image, window, cameraId);

            if (!process.TaskDic.TryAdd(cameraId, task))
            {
                LogManager.GetInstance().LogError($"任务添加失败: {cameraId}\t ProcessA_TaskDic_Count: {processA.TaskDic.Count}\t ProcessB_TaskDic_Count: {processB.TaskDic.Count}");
                return;
            }
            else
            {
                try
                {
                    await CalculateOffsetAsync(process);
                }
                catch (Exception ex)
                {
                    LogManager.GetInstance().LogError($"计算结果异常: {ex.Message}");
                    process.Reset();
                }
            }
        }

        public async Task CalculateOffsetAsync(ProcessDataHelper process)
        {
            int count = process.TaskCount;
            Interlocked.CompareExchange(ref count, count, process.TaskDic.Count);
            {
                if (process.TaskDic.Count != process.TaskCount)
                {
                    return;
                }
            }

            LogManager.GetInstance().LogProcess("开始计算偏移");

            var table_op = await _motion.GetCamTriggerTableIdAsync();
            if (!table_op.IsSuccess)
            {
                LogManager.GetInstance().LogError($"当前台盘{process.TriggerTable.Value}获取台盘号失败\n{table_op.Message}");
                process.Reset();
                return;
            }
            process.TriggerTable = table_op.Content;

            LogManager.GetInstance().LogProcess($"当前台盘{process.TriggerTable.Value},任务{process.Id}数量:{process.TaskDic.Count}目标数量:{process.TaskCount}");

            TableId tableId = process.TriggerTable!.Value;
            try
            {
                await Task.WhenAll(process.TaskDic.Values);
                if (process.IsProductNG)
                {
                    throw new Exception("产片裂片");
                }
            }
            catch (Exception ex)
            {
                await process.SetNGAsync();
                process.Reset();
                LogManager.GetInstance().LogProcess($"任务执行异常: {ex.Message}\n{process.TriggerTable.Value}台盘预校NG,复位相机触发\n流程{process.Id}复位---任务数量:{process.TaskDic.Count}---是否裂片:{process.IsProductNG}---台盘不为空:{process.TriggerTable.HasValue}");
                return;
            }
            try
            {
                Stopwatch sw = Stopwatch.StartNew();
                //保存结果图像(拼接)
                HImage image = null;
                foreach (var item in CommonInfo.MarkCamIdGroup)
                {
                    var window = _service.CameraParamList.FirstOrDefault(o => o.Name == item.ToString()).HWindowHanddle;
                    if (image == null)
                    {
                        image = window.DumpWindowImage();
                    }
                    else
                    {
                        image = image.ConcatObj(window.DumpWindowImage());
                    }
                }
                HalconHelper.SaveImageAsync(image.TileImages(2, "horizontal"), $"D:/RunHandleImage/{tableId}/{DateTime.Now.ToString("yyyy_MM_dd")}/{DateTime.Now.ToString("HH_mm_ss_fff")}");
                //LogManager.GetInstance().LogProcess($"{DateTime.Now.ToString("HH:mm:ss:ffff")}\n拼接耗时{sw.ElapsedMilliseconds}");
                //sw.Restart();
                var curRCs = process.CurRCs;
                if (curRCs.Count < 2)
                {
                    throw new Exception("识别到Mark点过少");
                }
                await CalculateOffset(process);
                LogManager.GetInstance().LogProcess("完成时间" + DateTime.Now.ToString("HH-mm-ss-ffff"));
                //LogManager.GetInstance().LogProcess($"{DateTime.Now.ToString("HH:mm:ss:ffff")}\n拼接耗时{sw.ElapsedMilliseconds}");
            }
            catch (Exception ex)
            {
                await process.SetNGAsync();
                LogManager.GetInstance().LogError($"计算结果异常: {ex.Message}\n{process.TriggerTable.Value}台盘预校NG,复位相机触发");
            }
            finally
            {
                process.Reset();
                LogManager.GetInstance().LogProcess($"流程{process.Id}复位---任务数量:{process.TaskDic.Count}---是否裂片:{process.IsProductNG}---台盘不为空:{process.TriggerTable.HasValue}");
            }
        }

        /// <summary>
        /// Mark相机流程
        /// </summary>
        /// <returns></returns>
        public Task<OperateResult<List<HPointRC>>> MarkCameraTask(HImage image, HWindow window, CameraId id)
        {
            return Task.Run(async () =>
            {
                OperateResult<List<HPointRC>> op = new OperateResult<List<HPointRC>>();
                op.IsSuccess = true;
                try
                {
                    _cts.Token.ThrowIfCancellationRequested();

                    //var mode_op = _service.CurrentProduct.GetParamter<string>("Mode");
                    //if (mode_op.IsSuccess)
                    //{
                    //    if (mode_op.Content == "single")
                    //    {
                    //        return op;
                    //    }
                    //}
                    //else
                    //{
                    //    throw new Exception($"获取模式参数失败，参数名Mode");
                    //}
                    if (_service.SystemConfig.IsOverPrint)
                    {
                        string detectWay = "";
                        var modeValue = "multi";
                        var way = _service.CurrentProduct.GetParamter<string>("Multi");
                        if (way.IsSuccess)
                        {
                            detectWay = modeValue.Build("_", way.Content);
                        }
                        else
                        {
                            throw new Exception($"{id}相机获取检测参数失败");
                        }
                        var mark_op = _vision.GetProductMark(image, window, new HTuple(detectWay, id.ToString().ToLower()));
                        if (!mark_op.IsSuccess)
                        {
                            throw new Exception($"{id}相机获取Mark失败\n{mark_op.Message}");
                        }
                        LogManager.GetInstance().LogProcess($"相机id: {id}, 像素点坐标：row={mark_op.Content[0].Row}, column={mark_op.Content[0].Column}");
                        op.Content = mark_op.Content;
                    }
                    else
                    {
                        //定位Mark，识别偏移
                        var mark_op = _vision.GetProductMark(image, window, new HTuple("single_line", id.ToString().ToLower()));
                        if (!mark_op.IsSuccess)
                        {
                            throw new Exception($"相机{id}Mark识别失败。{mark_op.Message}");
                        }
                        LogManager.GetInstance().LogProcess($"相机id: {id}, 像素点坐标：row={mark_op.Content[0].Row}, column={mark_op.Content[0].Column}");
                        op.Content = mark_op.Content;
                    }
                    return op;
                }
                catch (Exception ex)
                {
                    op.SetFailure($"Mark相机任务失败: {ex.Message}");
                    return op;
                }
            });
        }


        /// <summary>
        /// 轮廓相机流程
        /// </summary>
        /// <returns></returns>
        public Task<OperateResult<List<HPointRC>>> LayoutCameraTask(HImage image, HWindow window, ProcessDataHelper process)
        {
            return Task.Run(async () =>
            {
                OperateResult<List<HPointRC>> op = new OperateResult<List<HPointRC>>();
                op.IsSuccess = true;
                try
                {
                    _cts.Token.ThrowIfCancellationRequested();
                   
                    //裂片检测
                    CameraId id = CameraId.Check;

                    var layout_op = _vision.CheckProductIsSplit(image, window);
                    if (!layout_op.IsSuccess)
                    {
                        process.IsProductNG = true;
                        op.SetFailure($"{id}相机获取轮廓失败\n{layout_op.Message}");
                        return op;
                    }

                    //是否单印，如果是单印，则check相机定位
                    //var mode_op = _service.CurrentProduct.GetParamter<string>("Mode");
                    //if (mode_op.IsSuccess)
                    //{
                    //    if (mode_op.Content == "single")
                    //    {
                    //        //定位Mark，识别偏移
                    //        var mark_op = _vision.GetProductMark(image, window, "single_line");
                    //        if (!mark_op.IsSuccess)
                    //        {
                    //            throw new Exception($"Mark识别失败。{mark_op.Message}");
                    //        }
                    //        op.Content = mark_op.Content;
                    //    }
                    //}
                    //else
                    //{
                    //    throw new Exception($"获取模式参数失败，参数名Mode");
                    //}
                    return op;
                }
                catch (Exception ex)
                {
                    //process.IsProductNG = true;
                    op.SetFailure($"Layout相机任务失败: {ex.Message}");
                    return op;
                }
            });
        }


        public async Task CalculateOffset(ProcessDataHelper process) 
        {
            TableId tableId = process.TriggerTable.Value;
            var curRCs = process.CurRCs;
            //获取参数
            var tableCalibData = _service.CameraCalibrationData.CamToTableCalibration[tableId];
            var rotateCalibData = _service.CameraCalibrationData.CamToRotateCalibration;
            var intrinsicData = _service.CameraCalibrationData.IntrinsicDatas;
            var tableBenchmarkTeachingData = _service.CameraCalibrationData.TableBenchmarkTeachingData[tableId];
            HPointXY[] baseXYs;
            if (_service.SystemConfig.IsOverPrint)
            {
                baseXYs = tableBenchmarkTeachingData.BenchmarkTeachingDatas.Select(o => o.MultiCornerBorderMark).ToArray();
            }
            else
            {
                baseXYs = tableBenchmarkTeachingData.BenchmarkTeachingDatas.Select(o => o.SingleCornerBorderMark).ToArray();
            }

            List<HTuple> camParams = [];
            List<HTuple> camPoses = [];
            foreach (var item in curRCs.Keys)
            {
                camPoses.Add(tableCalibData.CameraExtrinsicDatas.FirstOrDefault(o => o.CameraId == item).HPose);
                camParams.Add(intrinsicData[item].HCamParam);
            }
            var bottomPose = tableCalibData.CameraExtrinsicDatas.FirstOrDefault(o => o.CameraId == CameraId.Bottom).HPose;
            var bottomCamParam = intrinsicData[CameraId.Bottom].HCamParam;

            var baseXs = baseXYs.Select(o => (double)(o.X)).ToArray();
            var baseYs = baseXYs.Select(o => (double)(o.Y)).ToArray();
            var curRows = curRCs.Values.Select(o => (double)(o.Row)).ToArray();
            var curColumns = curRCs.Values.Select(o => (double)(o.Column)).ToArray();
            var mark = tableBenchmarkTeachingData.RotateMark;
            var hommat2D = tableCalibData.HResult;
            
            
            
            var offset_op = _vision.CalOffsetAngle(baseXs, baseYs, curRows, curColumns, camParams.ToArray(), camPoses.ToArray(), mark, hommat2D, (double)rotateCalibData.RadRate, rotateCalibData.RowFit, rotateCalibData.ColumnFit, bottomCamParam, bottomPose);
            Debug.WriteLine((double)rotateCalibData.RadRate + "!!!!");
            if (!offset_op.IsSuccess)
            {
                LogManager.GetInstance().LogError($"计算偏移失败\n{offset_op.Message}");
                return;
            }
            //固定偏移
            var baseOffset = new HPointXY()
            {
                X = _service.PrintParamSet.PrintOffsetList[(int)tableId].X + _service.PrintParamSet.PrintOffsetList[^1].X,
                Y = _service.PrintParamSet.PrintOffsetList[(int)tableId].Y + _service.PrintParamSet.PrintOffsetList[^1].Y,
                R = _service.PrintParamSet.PrintOffsetList[(int)tableId].T + _service.PrintParamSet.PrintOffsetList[^1].T
            };
            process.Offset = offset_op.Content + baseOffset;
            bool isOK = false;
            try
            {
                isOK = await process.SetOffsetWithCheckAsync();
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().LogError(ex.Message);
            }
            finally
            {
                //记录相机识别偏移
                LogManager.GetInstance().LogProcess("固定偏移：X={0},Y={1},T={2}\n" +
                    "{3}{4}最终偏移：X={5},Y={6},T={7},是否印刷{8}", 
                    baseOffset.X, baseOffset.Y, baseOffset.R, tableId,
                    _service.SystemConfig.IsOverPrint ? "叠印" : "单印", process.Offset.X, process.Offset.Y, process.Offset.R, isOK);
            }
        }

        /// <summary>
        /// 生成uuid
        /// </summary>
        /// <param name="prefix">前缀</param>
        /// <returns></returns>
        public string GenerateProductId(string prefix = "p")
        {
            return $"{prefix}{Guid.NewGuid().ToString("N").Substring(0, 16)}";
        }
    }
}
