using HandyControl.Data;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.MotionControl;
using IModule.FDLPT.PLC;
using IModule.FDLPT.Vision;
using Master.Core;
using Master.Core.Extensions;
using Master.Core.Module;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;

namespace IModule.FDLPT.Common
{
    public class ProcessController
    {
        private readonly GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();
        private readonly MotionController _motion = IPlatformService.Default.GetSingleton<IMotionController, MotionController>();
        private readonly ModbusTcp _plc = IPlatformService.Default.GetSingleton<ModbusTcp>();
        private readonly VisionHelper _vision = IPlatformService.Default.GetSingleton<VisionHelper>();
        private readonly ManualResetEventSlim _pauseEvent = new ManualResetEventSlim(true);
        private readonly AutoResetEvent _autoEvent = new AutoResetEvent(true);

        private CancellationTokenSource _cts;

        private readonly SemaphoreSlim _markSemaphore = new SemaphoreSlim(1);
        private readonly SemaphoreSlim _layoutSemaphore = new SemaphoreSlim(1);
        private Task _monitorTask;

        public void Start()
        {
            if (_service.MainTaskRunStatus == RunStatus.Stop)
            {
                Initial();
            }
            _pauseEvent.Set();
            _service.MainTaskRunStatus = RunStatus.Run;
        }

        public void Pause()
        {
            _pauseEvent.Reset();
            _service.MainTaskRunStatus = RunStatus.Pause;
        }

        public async void Stop()
        { 
            try
            {
                _cts.Cancel();
                _pauseEvent.Set(); // 确保不会因为暂停状态而无法退出

                // 等待监控任务完成
                if (_monitorTask != null)
                {
                    try
                    {
                        // 尝试最大等待 5 秒
                        await _monitorTask.WaitAsync(TimeSpan.FromSeconds(5), _cts.Token);
                    }
                    catch (OperationCanceledException)
                    {
                        Debug.WriteLine("监控任务被取消");
                    }
                    catch (Exception ex)
                    {
                        LogManager.GetInstance().LogError($"监控任务停止时发生错误: {ex.Message}");
                    }
                }
                _monitorTask?.Dispose();
                _monitorTask = null;
                _service.MainTaskRunStatus = RunStatus.Stop;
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

        public void Initial()
        {
            _service.MainTaskRunStatus = RunStatus.Run;
            _cts = new CancellationTokenSource();
            _monitorTask = Task.Run(MonitorSignalLoop, _cts.Token);
            if (CommonInfo.Demo)
            {
                var demoTask = Task.Run(async () =>
                {
                    try
                    {
                        while (!_cts.Token.IsCancellationRequested)
                        {
                            _plc.Write<short>("300", 1);
                            _plc.Write<short>("200", 1);
                            await Task.Delay(500, _cts.Token);
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        // 正常取消
                        Debug.WriteLine("流程取消");
                    }
                }, _cts.Token);
            }
        }

        List<int> last = [0, 0];
        int k1 = 0;
        int k2 = 0;
        private async Task MonitorSignalLoop()
        {
            while (!_cts.Token.IsCancellationRequested)
            {
                try
                {
                    _pauseEvent.Wait(_cts.Token);
                    _cts.Token.ThrowIfCancellationRequested();

                    short signal1 = _plc.Read<short>("300").GetValue();
                    short signal2 = _plc.Read<short>("200").GetValue();

                    if (signal1 == 1 && last[0] != signal1)
                    {
                        // 使用信号量来确保同一时间只有一个任务在执行
                        //if (await _markSemaphore.WaitAsync(0, _cts.Token))
                        {
                            _ = Task.Run(async () =>
                            {
                                try
                                {
                                    _cts.Token.ThrowIfCancellationRequested();
                                    k1++;
                                    await MarkCameraTask();
                                }
                                finally
                                {
                                    //_markSemaphore.Release();
                                }
                            }, _cts.Token);
                        }
                    }

                    if (signal2 == 1 && last[1] != signal2)
                    {
                        //if (await _layoutSemaphore.WaitAsync(0, _cts.Token))
                        {

                            _ = Task.Run(async () =>
                            {
                                try
                                {
                                    _cts.Token.ThrowIfCancellationRequested();
                                    k2++;
                                    await LayoutCameraTask();
                                }
                                finally
                                {
                                    //_layoutSemaphore.Release();
                                }
                            }, _cts.Token);
                        }
                    }

                    last[0] = signal1;
                    last[1] = signal2;
                    await Task.Delay(100, _cts.Token);
                }
                catch (OperationCanceledException)
                {
                    Debug.WriteLine("流程取消");
                    break;
                }
                catch (Exception ex)
                {
                    LogManager.GetInstance().LogError($"监控循环发生错误: {ex.Message}");
                    await Task.Delay(100, _cts.Token);
                }
            }
        }

        /// <summary>
        /// Mark相机流程
        /// </summary>
        /// <returns></returns>
        public async Task MarkCameraTask()
        {
            try
            {
                _cts.Token.ThrowIfCancellationRequested();
                #region 测试
                if (CommonInfo.Demo)
                {
                    await Task.Delay(300, _cts.Token);
                    _plc.Write<short>("300", 0);
                    LogManager.GetInstance().LogInfo($"Mark检测!!!--{k1}--{DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss:fff")}");
                    return;
                }
                #endregion

                List<CameraId> cams = [CameraId.Camera1, CameraId.Camera3, CameraId.Camera7, CameraId.Camera9];
                HPointRC[] curRCs = cams.Select(_ => new HPointRC()).ToArray();

                // 使用带取消令牌的任务集合
                var tasks = cams.Select(async (o) =>
                {
                    try
                    {
                        _cts.Token.ThrowIfCancellationRequested();

                        var cam = _service.Cameras.FirstOrDefault(i => i.Name == o.GetDescription())
                            ?? throw new InvalidOperationException($"未找到相机 {o.GetDescription()}");

                        var camParam = _service.CameraParamList.FirstOrDefault(p => p.Name == cam.Name)
                            ?? throw new InvalidOperationException($"未找到相机参数 {cam.Name}");

                        var exposure = camParam.ExposureList[(int)EExposureType.Detect];
                        var image_op = cam.GetOneFrameWithExposure((float)exposure);
                        if (!image_op.IsSuccess)
                        {
                            throw new Exception($"{o.GetDescription()}相机取图失败\n{image_op.Message}");
                        }

                        var mark_op = _vision.GetProductMark(image_op.Content1, camParam.HWindowHanddle);
                        if (!mark_op.IsSuccess)
                        {
                            throw new Exception($"{o.GetDescription()}相机获取Mark失败\n{mark_op.Message}");
                        }

                        curRCs[(int)o - 1] = mark_op.Content;
                    }
                    catch (Exception ex)
                    {
                        LogManager.GetInstance().LogError($"相机 {o.GetDescription()} 处理失败: {ex.Message}");
                        throw;
                    }
                });

                await Task.WhenAll(tasks);

                var tableId_op = await _motion.GetTableIdByWorkPos();
                if (!tableId_op.IsSuccess)
                {
                    throw new Exception($"获取台盘号失败\n{tableId_op.Message}");
                }

                //获取参数
                var tableCalibData = _service.CameraCalibrationData.CamToTableCalibration[tableId_op.Content];
                var rotateCalibData = _service.CameraCalibrationData.CamToRotateCalibration;
                var intrinsicData = _service.CameraCalibrationData.IntrinsicDatas;
                var tableBenchmarkTeachingData = _service.CameraCalibrationData.TableBenchmarkTeachingData[tableId_op.Content];
                HTupleVector pv = new HTupleVector(1);
                HTupleVector cv = new HTupleVector(1);
                HPointRC[] baseRCs = tableBenchmarkTeachingData.BenchmarkTeachingDatas.Select(o => o.BasePosition).ToArray();
                List<CameraId> camsExtend = [.. cams, CameraId.Camera4];
                int i = 0;
                foreach (var item in camsExtend)
                {
                    var pose = tableCalibData.CameraExtrinsicDatas.FirstOrDefault(o => o.CameraId == item).HPose;
                    pv[i].T = pose;
                    var cam = intrinsicData[item].HCamParam;
                    cv[i].T = cam;
                    i++;
                }
                var center = rotateCalibData.CenterPoint;
                var hommat2D = tableCalibData.HResult;
                var offset_op = IPlatformService.Default.GetSingleton<VisionHelper>().CalOffsetAngle(baseRCs, curRCs, cv, pv, center, hommat2D);
                if (!offset_op.IsSuccess)
                {
                    LogManager.GetInstance().LogError($"计算偏移失败\n{offset_op.Message}");
                    return;
                }

                //偏移写入PLC
                await _motion.MoveToPrintPosition(offset_op.Content);
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().LogError($"Mark相机任务失败: {ex.Message}");
                throw;
            }
        }


        /// <summary>
        /// 轮廓相机流程
        /// </summary>
        /// <returns></returns>
        public async Task LayoutCameraTask()
        {
            try
            {
                _cts.Token.ThrowIfCancellationRequested();
                #region 测试
                if (CommonInfo.Demo)
                {
                    await Task.Delay(200, _cts.Token);
                    _plc.Write<short>("200", 0);
                    LogManager.GetInstance().LogInfo($"轮廓检测!!!--{k2}--{DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss:fff")}");
                    return;
                }
                #endregion

                CameraId id = CameraId.Camera5;
                var cam = _service.Cameras.FirstOrDefault(i => i.Name == id.GetDescription())
                    ?? throw new InvalidOperationException($"未找到相机 {id.GetDescription()}");

                var camParam = _service.CameraParamList.FirstOrDefault(o => o.Name == cam.Name)
                    ?? throw new InvalidOperationException($"未找到相机参数 {cam.Name}");

                var exposure = camParam.ExposureList[(int)EExposureType.Detect];
                var image_op = cam.GetOneFrameWithExposure(((float)exposure));
                if (!image_op.IsSuccess)
                {
                    throw new Exception($"{id.GetDescription()}相机取图失败\n{image_op.Message}");
                }

                var mark_op = await _vision.CheckProductIsSplitAsync(image_op.Content1, camParam.HWindowHanddle);
                if (!mark_op.IsSuccess)
                {
                    throw new Exception($"{id.GetDescription()}相机获取Mark失败\n{mark_op.Message}");
                }

                var tableId_op = await _motion.GetTableIdByWorkPos();
                if (!tableId_op.IsSuccess)
                {
                    throw new Exception($"获取台盘号失败\n{tableId_op.Message}");
                }

                //获取参数
                var tableCalibData = _service.CameraCalibrationData.CamToTableCalibration[tableId_op.Content];
                var rotateCalibData = _service.CameraCalibrationData.CamToRotateCalibration;
                var intrinsicData = _service.CameraCalibrationData.IntrinsicDatas;
                var tableBenchmarkTeachingData = _service.CameraCalibrationData.TableBenchmarkTeachingData[tableId_op.Content];

                //写入轮廓识别结果
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().LogError($"Layout相机任务失败: {ex.Message}");
                throw;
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
        public void Dispose()
        {
            Stop();
            _cts.Dispose();
            _pauseEvent.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
