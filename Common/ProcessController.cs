using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.MotionControl;
using IModule.FDLPT.Vision;
using Master.Core;
using Master.Core.Extensions;
using Master.Core.Module;
using System.Collections.Concurrent;
using System.Diagnostics;

namespace IModule.FDLPT.Common
{
    public class ProcessController
    {
        private readonly ConcurrentQueue<ProductInfo> _stationLeftProducts = new ConcurrentQueue<ProductInfo>();
        private readonly ConcurrentQueue<ProductInfo> _stationRightProducts = new ConcurrentQueue<ProductInfo>();
        private readonly GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();
        private readonly MotionController _motion = IPlatformService.Default.GetSingleton<IMotionController, MotionController>();
        private readonly VisionHelper _vision = IPlatformService.Default.GetSingleton<VisionHelper>();
        private readonly ManualResetEvent manual = new ManualResetEvent(true);

        //当前左边产品
        private ProductInfo _current_left;
        //当前右边产品
        private ProductInfo _current_right;

        // 工位状态
        private bool _isStation1Busy;
        private bool _isStation2Busy;
        private bool _isStation3Busy;

        //流程
        public async Task RunProcessAsync(CancellationToken cancellationToken)
        {
            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    // 1. 检查是否有新产品需要进入
                    //await CheckNewProductAsync();

                    // 2. 并行执行工位1（视觉检测）任务和工位2和工位3（印刷）任务
                    var station1Task = ProcessStation1Async();
                    var station3Task = ProcessStation3Async();
                    var station2Task = ProcessStation2Async();
                    var station4Task = ProcessStation4Async();
                    var station5Task = ProcessStation5Async();

                    await Task.WhenAll(station1Task, station2Task, station3Task);

                }
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().Log(ELogType.Error, $"流程控制异常: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 工位1流程(识别)
        /// </summary>
        /// <returns></returns>
        private async Task ProcessStation1Async()
        {
            manual.WaitOne();
            if (_isStation1Busy) return;
            _isStation1Busy = true;
            try
            {
                // 0. 同时拍照左右相机
                var list = new List<Task<OperateResult<HImage>>>();
                for (int i = 0; i < 5; i++)
                {
                    LogManager.GetInstance().Log(ELogType.Process, $"相机{2*i+1}采图");
                    //读取拍照信号
                    list.Add(CaptureImageAsync((CameraId)(2 * i + 1)));
                }

                await Task.WhenAll(list);

                var product_left = new ProductInfo
                {
                    Id = GenerateProductId(),
                    InspectTime = DateTime.Now
                };
                var product_right = new ProductInfo
                {
                    Id = GenerateProductId(),
                    InspectTime = DateTime.Now
                };

                // 1.中间相机识别轮廓检测裂片
                var mid_res = await IPlatformService.Default.GetSingleton<VisionHelper>().DetectProductLayoutAsync(list[2].Result.Content, null);
                if (mid_res.IsSuccess)
                {
                    product_left.IsProductOK = true;
                    product_right.IsProductOK = true; 
                    LogManager.GetInstance().Log(ELogType.Process, $"产品 {product_left.Id}，{product_right.Id} 左右产品检测成功");
                }
                else
                {
                    product_left.IsProductOK = false;
                    product_right.IsProductOK = false;
                    LogManager.GetInstance().Log(ELogType.Error, $"产品 {product_left.Id}，{product_right} 左右产品检测失败");
                }

                // 2. 处理左侧Mark点检测
                var left_res = await IPlatformService.Default.GetSingleton<VisionHelper>().DetectMarkAsync(list[3].Result.Content, list[4].Result.Content, TableSide.Left);
                if (left_res.IsSuccess)
                {
                    product_left.IsMarkOK = true;
                    _stationLeftProducts.Enqueue(product_left);
                    product_left.Offset = IPlatformService.Default.GetSingleton<VisionHelper>().CalculateOffset(left_res.Content);
                    // 发送左侧偏移到工位2
                    //await SendOffsetToStation(product_left.Offset, TableSide.Left);
                    LogManager.GetInstance().Log(ELogType.Process, "左侧识别成功{0}", product_left.Id);
                }
                else
                {
                    product_left.IsMarkOK = false;
                    LogManager.GetInstance().Log(ELogType.Error, $"产品 {product_left.Id} 左Mark点检测失败");
                }

                // 3. 处理右侧Mark点检测
                var right_res = await IPlatformService.Default.GetSingleton<VisionHelper>().DetectMarkAsync(list[0].Result.Content, list[1].Result.Content, TableSide.Right);
                if (right_res.IsSuccess)
                {
                    product_right.IsMarkOK = true;
                    _stationRightProducts.Enqueue(product_right);
                    product_right.Offset = IPlatformService.Default.GetSingleton<VisionHelper>().CalculateOffset(right_res.Content);
                    // 发送左侧偏移到工位2
                    //await SendOffsetToStation(product_right.Offset, TableSide.Right);
                    LogManager.GetInstance().Log(ELogType.Process, "右侧识别成功{0}", product_right.Id);
                }
                else
                {
                    product_right.IsMarkOK = false;
                    LogManager.GetInstance().Log(ELogType.Error, $"产品 {product_right.Id} 右Mark点检测失败");
                }

                //模拟测试
                await Task.Delay(1000 * 3);

                //需要判断_current_left是否为null
                //2工位印刷对象出队
                bool res = _stationLeftProducts.TryDequeue(out _current_left);
                LogManager.GetInstance().Log(ELogType.Debug, "2工位印刷对象出队");
                if (!res)
                {
                    //无可加工产品
                }
            }
            finally
            {
                _isStation1Busy = false;
            }
        }

        /// <summary>
        /// 工位2流程(印刷)
        /// </summary>
        /// <returns></returns>
        private async Task ProcessStation2Async()
        {
            try
            {
                //是否暂停
                manual.WaitOne();
                if (_isStation2Busy || _current_left == null)
                {
                    LogManager.GetInstance().Log(ELogType.Debug, "_isStation2Busy:{0},_current_left:{1}", _isStation2Busy, _current_left);
                    return;
                }

                _isStation2Busy = true;
                var product = _current_left.Clone() as ProductInfo;

                LogManager.GetInstance().Log(ELogType.Process, $"工位2开始处理产品: {product.Id}");

                await Task.Delay(1000 * 3);

                if (product.IsMarkOK)
                {
                    LogManager.GetInstance().Log(ELogType.Process, "左侧开始印刷{0}", product.Id);
                    // 1. 移动到基准位置加偏移
                    await _motion.MoveToPositionWithOffset(TableSide.Left, product.Offset);

                    // 2. 执行印刷
                    await _motion.PrintAsync(TableSide.Left);

                    product.IsPrinted = true;
                    product.PrintTime = DateTime.Now;

                    LogManager.GetInstance().Log(ELogType.Process, $"工位2完成产品处理: {product.Id}, 时间: {product.PrintTime}");
                }

                //需要判断_current_right是否为null
                //3工位印刷对象出队
                bool res = _stationRightProducts.TryDequeue(out _current_right);
                LogManager.GetInstance().Log(ELogType.Debug, "3工位印刷对象出队");
                if (!res)
                {
                    //无可加工产品
                }
            }
            finally
            {
                _isStation2Busy = false;
            }
        }

        /// <summary>
        /// 工位3流程(印刷)
        /// </summary>
        /// <returns></returns>
        private async Task ProcessStation3Async()
        {
            try
            {
                //是否暂停
                manual.WaitOne();
                if (_isStation3Busy || _current_right == null)
                {
                    LogManager.GetInstance().Log(ELogType.Debug, "_isStation3Busy:{0},_current_right:{1}", _isStation3Busy, _current_right);
                    return;
                }

                _isStation3Busy = true;
                var product = _current_right.Clone() as ProductInfo;

                LogManager.GetInstance().Log(ELogType.Process, $"工位3开始处理产品: {product.Id}");

                await Task.Delay(1000 * 3);

                if (product.IsMarkOK)
                {
                    LogManager.GetInstance().Log(ELogType.Process, "右侧开始印刷{0}", product.Id);
                    // 1. 移动到基准位置加偏移
                    await _motion.MoveToPositionWithOffset(TableSide.Right, product.Offset);

                    // 2. 执行印刷
                    await _motion.PrintAsync(TableSide.Right);

                    _current_right.IsPrinted = true;
                    _current_right.PrintTime = DateTime.Now;

                    LogManager.GetInstance().Log(ELogType.Process, $"工位3完成产品处理: {product.Id}, 时间: {product.PrintTime}");
                }
            }
            finally
            {
                _isStation3Busy = false;
            }
        }
        /// <summary>
        /// 工位4流程(进纸出片)
        /// </summary>
        /// <returns></returns>
        private async Task ProcessStation4Async()
        {

        }
        /// <summary>
        /// 工位5流程(退纸复位)
        /// </summary>
        /// <returns></returns>
        private async Task ProcessStation5Async()
        {

        }



        // 其他辅助方法...
        public async Task SendOffsetToStation(HPointXY offset, TableSide side)
        {
            if (side == TableSide.Left)
            {

            }
            else
            {

            }
            LogManager.GetInstance().Log(ELogType.Process, "{0}侧产品偏移写入， x:{1}, y{2}, t{3}", side, offset.X, offset.Y, offset.R);
        }

        public async Task MarkCameraTask()
        {
            List<CameraId> cams = [CameraId.Camera1, CameraId.Camera3, CameraId.Camera7, CameraId.Camera9];
            HPointRC[] curRCs = cams.Select(_ => new HPointRC()).ToArray();
            var tasks = cams.Select(async (o) =>
            {
                await Task.Delay(3000);
                Debug.WriteLine("!!!");
                var cam = _service.Cameras.FirstOrDefault(i => i.Name == o.GetDescription());
                var camParam = _service.CameraParamList.FirstOrDefault(o => o.Name == cam.Name);
                var exposure = camParam.ExposureList[0];
                var image_op = cam.GetOneFrameWithExposure(((float)exposure));
                if (!image_op.IsSuccess)
                {
                    LogManager.GetInstance().LogError($"{o.GetDescription()}相机取图失败\n{image_op.Message}");
                    return;
                }
                var mark_op = _vision.GetProductMark(image_op.Content1, camParam.HWindowHanddle);
                if (!mark_op.IsSuccess)
                {
                    LogManager.GetInstance().LogError($"{o.GetDescription()}相机获取Mark失败\n{mark_op.Message}");
                    return;
                }
                curRCs[(int)o - 1] = mark_op.Content;
            });
            await Task.WhenAll(tasks);

            var tableId_op = await _motion.GetTableIdByWorkPos();
            if (!tableId_op.IsSuccess)
            {
                LogManager.GetInstance().LogError($"获取台盘号失败\n{tableId_op.Message}");
                return;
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

        public async Task LayoutCameraTask()
        {
            CameraId id = CameraId.Camera5;
            var cam = _service.Cameras.FirstOrDefault(i => i.Name == id.GetDescription());
            var camParam = _service.CameraParamList.FirstOrDefault(o => o.Name == cam.Name);
            var exposure = camParam.ExposureList[0];
            var image_op = cam.GetOneFrameWithExposure(((float)exposure));
            if (!image_op.IsSuccess)
            {
                LogManager.GetInstance().LogError($"{id.GetDescription()}相机取图失败\n{image_op.Message}");
                return;
            }
            var mark_op = await _vision.DetectProductLayoutAsync(image_op.Content1, camParam.HWindowHanddle);
            if (!mark_op.IsSuccess)
            {
                LogManager.GetInstance().LogError($"{id.GetDescription()}相机获取Mark失败\n{mark_op.Message}");
                return;
            }

            var tableId_op = await _motion.GetTableIdByWorkPos();
            if (!tableId_op.IsSuccess)
            {
                LogManager.GetInstance().LogError($"获取台盘号失败\n{tableId_op.Message}");
                return;
            }

            //获取参数
            var tableCalibData = _service.CameraCalibrationData.CamToTableCalibration[tableId_op.Content];
            var rotateCalibData = _service.CameraCalibrationData.CamToRotateCalibration;
            var intrinsicData = _service.CameraCalibrationData.IntrinsicDatas;
            var tableBenchmarkTeachingData = _service.CameraCalibrationData.TableBenchmarkTeachingData[tableId_op.Content];

            //写入轮廓识别结果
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
        /// <summary>
        /// 异步取图
        /// </summary>
        /// <param name="cameraId">相机Id</param>
        /// <returns></returns>
        public async Task<OperateResult<HImage>> CaptureImageAsync(CameraId cameraId)
        {
            var op = new OperateResult<HImage>();
            op.IsSuccess = true;
            try
            {
                var camera = _service.Cameras.FirstOrDefault(o => cameraId.GetDescription() == o.Name);
                if (camera == null)
                {
                    op.IsSuccess = false;
                    op.Message = $"未找到相机：{cameraId}";
                    return op;
                }

                // 添加取消令牌支持
                using var cts = new CancellationTokenSource(5000); // 5秒超时

                return await Task.Run(() =>
                {
                    try
                    {
                        var exposure = 100;
                        if (exposure <= 0)
                        {
                            op.IsSuccess = false;
                            op.Message = "无效的曝光值";
                            return op;
                        }

                        var get_image = camera.GetOneFrameWithExposure(exposure);
                        if (get_image.IsSuccess)
                        {
                            op.Content = get_image.Content1;
                            LogManager.GetInstance().Log(ELogType.Debug,
                                $"相机 {cameraId} 取图成功，曝光值：{exposure}");
                        }
                        else
                        {
                            op.IsSuccess = false;
                            op.Message = $"取图失败：{get_image.Message}";
                            LogManager.GetInstance().Log(ELogType.Error,
                                $"相机 {cameraId} 取图失败：{get_image.Message}");
                        }

                        return op;
                    }
                    catch (Exception ex)
                    {
                        op.IsSuccess = false;
                        op.Message = $"取图异常：{ex.Message}";
                        LogManager.GetInstance().Log(ELogType.Error,
                            $"相机 {cameraId} 取图异常：{ex.Message}\n{ex.StackTrace}");
                        return op;
                    }
                }, cts.Token);
            }
            catch (OperationCanceledException)
            {
                op.IsSuccess = false;
                op.Message = "取图超时";
                LogManager.GetInstance().Log(ELogType.Error,
                    $"相机 {cameraId} 取图超时");
                return op;
            }
            catch (Exception ex)
            {
                op.IsSuccess = false;
                op.Message = $"取图异常：{ex.Message}";
                LogManager.GetInstance().Log(ELogType.Error,
                    $"相机 {cameraId} 取图异常：{ex.Message}\n{ex.StackTrace}");
                return op;
            }
        }
    }
}
