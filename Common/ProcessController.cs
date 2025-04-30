using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.MotionControl;
using IModule.FDLPT.Vision;
using Master.Core;
using Master.Core.Module;
using System.Collections.Concurrent;

namespace IModule.FDLPT.Common
{
    public class ProductInfo
    {
        public string Id { get; set; }                 // 产品ID
        public bool IsMarkOK { get; set; }         // Mark点检测是否OK
        public bool IsProductOK { get; set; }         // 产品检测是否OK（有无裂片）
        public HPointXY Offset { get; set; }          // 偏移量
        public bool IsPrinted { get; set; }        // 是否已印刷
        public DateTime InspectTime { get; set; }      // 检测时间
        public DateTime PrintTime { get; set; }    // 印刷时间

        // 实现深拷贝
        public object Clone()
        {
            return new ProductInfo
            {
                Id = this.Id,
                IsMarkOK = this.IsMarkOK,
                IsProductOK = this.IsProductOK,
                Offset = new HPointXY()
                {
                    X = this.Offset.X,
                    Y = this.Offset.Y,
                    R = this.Offset.R,
                },
                IsPrinted = this.IsPrinted,
                InspectTime = this.InspectTime,
                PrintTime = this.PrintTime
            };
        }
    }

    public class ProcessController
    {
        private readonly ConcurrentQueue<ProductInfo> _stationLeftProducts = new ConcurrentQueue<ProductInfo>();
        private readonly ConcurrentQueue<ProductInfo> _stationRightProducts = new ConcurrentQueue<ProductInfo>();
        private readonly GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();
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

                    // 3. 检查是否需要转台
                    await CheckRotateTableAsync();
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
                var mid_res = await VisionHelper.DetectProductAsync(list[2].Result.Content);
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
                var left_res = await VisionHelper.DetectMarkAsync(list[3].Result.Content, list[4].Result.Content, TableSide.Left);
                if (left_res.IsSuccess)
                {
                    product_left.IsMarkOK = true;
                    _stationLeftProducts.Enqueue(product_left);
                    product_left.Offset = VisionHelper.CalculateOffset(left_res.Content);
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
                var right_res = await VisionHelper.DetectMarkAsync(list[0].Result.Content, list[1].Result.Content, TableSide.Right);
                if (right_res.IsSuccess)
                {
                    product_right.IsMarkOK = true;
                    _stationRightProducts.Enqueue(product_right);
                    product_right.Offset = VisionHelper.CalculateOffset(right_res.Content);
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
                    await ((MotionController)_service.MotionController).MoveToPositionWithOffset(TableSide.Left, product.Offset);

                    // 2. 执行印刷
                    await ((MotionController)_service.MotionController).PrintAsync(TableSide.Left);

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
                    await ((MotionController)_service.MotionController).MoveToPositionWithOffset(TableSide.Right, product.Offset);

                    // 2. 执行印刷
                    await ((MotionController)_service.MotionController).PrintAsync(TableSide.Right);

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

        private async Task CheckRotateTableAsync()
        {
            // 检查是否满足转台条件
            if (CanRotateTable())
            {

                // 2. 执行转台
                await ((MotionController)_service.MotionController).RotateTableAsync();
                WeakReferenceMessenger.Default.Send("60", "ValueChanged");

                LogManager.GetInstance().Log(ELogType.Info, "转台完成");
            }
        }

        private bool CanRotateTable()
        {
            // 检查各工位状态，确定是否可以转台
            if (_isStation1Busy || _isStation2Busy || _isStation3Busy)
                return false;

            // 检查工位2和工位3的产品是否处理完成
            //var res_l = _stationLeftProducts.TryDequeue(out ProductInfo product_l);
            //var res_r = _stationRightProducts.TryDequeue(out ProductInfo product_r);

            //bool station2Ready = !res_l || product_l == null ||
            //                   (!product_l.IsLeftMarkOK || product_l.IsLeftPrinted);

            //bool station3Ready = !res_r || product_r == null ||
            //                   (!product_r.IsRightMarkOK || product_r.IsRightPrinted);

            //return station2Ready && station3Ready;
            return true;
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
            op.Content = new HImage();
            return op;

            try
            {
                var camera = _service.Cameras.FirstOrDefault(o => cameraId.ToString() == o.CameraParam.Name);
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
                        var exposure = camera.CameraParam.ExposureList.FirstOrDefault();
                        if (exposure <= 0)
                        {
                            op.IsSuccess = false;
                            op.Message = "无效的曝光值";
                            return op;
                        }

                        var get_image = camera.ReadSoftTriggerHImageWithExposureTime(exposure);
                        if (get_image.IsSuccess)
                        {
                            op.Content = get_image.Content;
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
