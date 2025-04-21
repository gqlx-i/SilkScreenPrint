using HandyControl.Data;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using Master.Core;
using MVSDK_Net;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using static MVSDK_Net.IMVDefine;

namespace IModule.FDLPT.Camera
{
    public class DaHuaCamera
    {
        //相机控制对象
        private MyCamera cam = new MyCamera();

        //相机连接回调
        IMV_ConnectCallBack connectCallBack;
        /// <summary>
        /// 相机状态改变事件
        /// </summary>
        public event Action<string, MachineConnectStatus>? CameraStatuChanged;

        //相机信息
        private IMV_DeviceInfo? cameraInfo;
        //相机图像队列
        private readonly ConcurrentQueue<IMV_Frame> m_frameQueue = new ConcurrentQueue<IMV_Frame>();
        //相机图像
        IMV_Frame m_frame;
        //取图线程
        Thread _receiveThread = null;
        Mutex m_mutex = new Mutex();
        Stopwatch stopwatch = new Stopwatch();
        CancellationTokenSource cancelTokenSource = new CancellationTokenSource();

        //private uint bufferCount = 16;
        private int MAX_QUEUE_SIZE = 10;

        public CameraParam CameraParam { get; private set; } = new CameraParam();

        public bool IsConnected => cam.IMV_IsOpen();
        public bool IsGrabbing { get; private set; }

        public DaHuaCamera AddCameraInfo(IMV_DeviceInfo camera)
        {
            ArgumentNullException.ThrowIfNull(camera);
            cameraInfo = camera;

            return this;
        }

        /// <summary>
        /// 搜索相机
        /// </summary>
        /// <returns>返回相机信息集合</returns>
        public static OperateResult<List<IMV_DeviceInfo>> SearchDevices()
        {
            // 设备搜索 
            // device search 

            OperateResult<List<IMV_DeviceInfo>> op = new OperateResult<List<IMV_DeviceInfo>>();
            op.IsSuccess = true;
            List<IMV_DeviceInfo> cameras = new List<IMV_DeviceInfo>();
            IMV_DeviceList deviceList = new IMV_DeviceList();
            IMV_EInterfaceType interfaceTp = IMV_EInterfaceType.interfaceTypeAll;
            int res = MyCamera.IMV_EnumDevices(ref deviceList, (uint)interfaceTp);

            // 添加设备信息
            // Add device info
            if (res == IMV_OK && deviceList.nDevNum > 0)
            {
                for (int i = 0; i < deviceList.nDevNum; i++)
                {
                    IMV_DeviceInfo deviceInfo =
                    (IMV_DeviceInfo)
                        Marshal.PtrToStructure(
                            deviceList.pDevInfo + Marshal.SizeOf(typeof(IMV_DeviceInfo)) * i,
                            typeof(IMV_DeviceInfo));
                    cameras.Add(deviceInfo);
                }
            }
            else
            {
                op.IsSuccess = false;
                op.Message = "Enumerate devices fail!Please check!";
                return op;
            }
            op.Content = cameras;
            return op;
        }

        /// <summary>
        /// 打开相机
        /// </summary>
        public OperateResult Open()
        {
            OperateResult op = new OperateResult();
            try
            {
                op.IsSuccess = true;
                if (cameraInfo != null)
                {
                    // 创建设备句柄
                    // Create Device Handle
                    int res = cam.IMV_CreateHandle(IMV_ECreateHandleMode.modeByDeviceUserID, 0, cameraInfo.Value.cameraName);

                    // 打开设备 
                    // open device 
                    res = cam.IMV_Open();
                    if (res != IMV_OK)
                    {
                        cam.IMV_DestroyHandle();
                        op.IsSuccess = false;
                        op.Message = "Open camera failed";
                        return op;
                    }

                    //注册相机连接回调
                    connectCallBack = CameraConnectCallBack;
                    int ret = IMV_OK;
                    ret = cam.IMV_SubscribeConnectArg(connectCallBack, IntPtr.Zero);
                    if (ret != IMV_OK)
                    {
                        op.IsSuccess = false;
                        op.Message = "注册连接回调失败";
                        return op;
                    }

                    InitialCameraParam();

                    // 设置缓存个数（默认值为16） 
                    //res = cam.IMV_SetBufferCount(bufferCount);
                    StartGrabbing();
                }
            }
            catch (Exception ex)
            {
                op.IsSuccess = false;
                op.Message = ex.Message;
                return op;
            }
            return op;
        }

        /// <summary>
        /// 相机掉线回调
        /// </summary>
        /// <param name="pConnectArg"></param>
        /// <param name="pUser"></param>
        public void CameraConnectCallBack(ref IMV_SConnectArg pConnectArg, IntPtr pUser)
        {
            if (pConnectArg.EvType == IMV_EVType.offLine)
            {
                CameraStatuChanged?.Invoke(cameraInfo!.Value.cameraName, MachineConnectStatus.Disconnect);
                Task.Factory.StartNew(async () =>
                {
                    while (!cancelTokenSource.IsCancellationRequested)
                    {
                        await Task.Delay(2000);
                        Open();
                        if (IsConnected)
                        {
                            CameraStatuChanged?.Invoke(cameraInfo!.Value.cameraName, MachineConnectStatus.Connecting);
                            break;
                        }
                    }
                }, cancelTokenSource.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default).Unwrap();
            }
            else
            {
                if (!IsConnected)
                {
                    Open();
                }
            }
        }

        /// <summary>
        /// 初始化CameraParam
        /// </summary>
        public OperateResult InitialCameraParam()
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            //初始化最大曝光时间
            var exposuremax_op = GetExposureMax();
            if (exposuremax_op.IsSuccess)
            {
                CameraParam.MaxExposureTime = exposuremax_op.Content;
            }
            else
            {
                op.IsSuccess = false;
                op.Message += exposuremax_op.Message;
            }
            //初始化最小曝光时间
            var exposuremin_op = GetExposureMin();
            if (exposuremin_op.IsSuccess)
            {
                CameraParam.MinExposureTime = exposuremin_op.Content;
            }
            else
            {
                op.IsSuccess = false;
                op.Message += exposuremin_op.Message;
            }
            //初始化最大增益
            var gainmax_op = GetGainMax();
            if (gainmax_op.IsSuccess)
            {
                CameraParam.MaxGain = gainmax_op.Content;
            }
            else
            {
                op.IsSuccess = false;
                op.Message += gainmax_op.Message;
            }
            //初始化最小增益
            var gainmin_op = GetGainMin();
            if (gainmin_op.IsSuccess)
            {
                CameraParam.MinGain = gainmin_op.Content;
            }
            else
            {
                op.IsSuccess = false;
                op.Message += gainmin_op.Message;
            }
            //初始化最大帧率
            var acquisitionFrameRatemax_op = GetAcquisitionFrameRateMax();
            if (acquisitionFrameRatemax_op.IsSuccess)
            {
                CameraParam.MaxAcquisitionFrameRate = acquisitionFrameRatemax_op.Content;
            }
            else
            {
                op.IsSuccess = false;
                op.Message += acquisitionFrameRatemax_op.Message;
            }
            //初始化最小帧率
            var acquisitionFrameRatemin_op = GetAcquisitionFrameRateMin();
            if (acquisitionFrameRatemin_op.IsSuccess)
            {
                CameraParam.MinAcquisitionFrameRate = acquisitionFrameRatemin_op.Content;
            }
            else
            {
                op.IsSuccess = false;
                op.Message += acquisitionFrameRatemin_op.Message;
            }
            //初始化图像类型
            var pixtype_op = GetPixelType();
            if (pixtype_op.IsSuccess)
            {
                CameraParam.PixType = pixtype_op.Content;
            }
            else
            {
                op.IsSuccess = false;
                op.Message += pixtype_op.Message;
            }
            return op;
        }

        /// <summary>
        /// 相机关闭
        /// </summary>
        public void Close()
        {
            try
            {
                if (cam != null)
                {
                    // 如果正在采集，先停止采集
                    if (true == cam.IMV_IsGrabbing())
                    {
                        StopGrabbing();
                    }

                    cam.IMV_Close();  // 关闭相机 | close camera 
                    Dispose();
                }
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().Log(ELogType.Error, ex.Message);
            }
        }

        /// <summary>
        /// 开始采集
        /// </summary>
        public OperateResult StartGrabbing()
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            if (!IsGrabbing)
            {
                if (IsConnected)
                {
                    IsGrabbing = true;
                    _receiveThread = new Thread(ReceiveThreadProcess);
                    _receiveThread.Start();

                    // 开启码流 
                    // start grabbing 
                    if (IMV_OK != cam.IMV_StartGrabbing())
                    {
                        IsGrabbing = false;
                        _receiveThread.Join();
                        _receiveThread = null;

                        op.IsSuccess = false;
                        op.Message = "Start grabbing failed";
                        return op;
                    }
                }
                else
                {
                    op.IsSuccess = false;
                    op.Message = "Start connect failed";
                }
            }
            else
            {
                LogManager.GetInstance().Log(ELogType.Info, "already start");
            }
            return op;
        }

        /// <summary>
        /// 停止采集
        /// </summary>
        public OperateResult StopGrabbing()
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            if (IsGrabbing)
            {
                IsGrabbing = false;
                _receiveThread.Join();
                _receiveThread = null;

                // 停止码流 
                // stop grabbing
                if (IMV_OK != cam.IMV_StopGrabbing())
                {
                    IsGrabbing = true;
                    op.IsSuccess = false;
                    op.Message = "Stop Grabbing Fail!";
                }
            }
            else
            {
                LogManager.GetInstance().Log(ELogType.Info, "already stop");
            }
            return op;
        }

        /// <summary>
        /// 取图线程
        /// </summary>
        public void ReceiveThreadProcess()
        {
            while (IsGrabbing)
            {
                if (cam != null && IMV_OK == cam.IMV_GetFrame(ref m_frame, 1000))
                {
                    if (m_frameQueue.Count >= MAX_QUEUE_SIZE)
                    {
                        if (m_frameQueue.TryDequeue(out IMV_Frame oldFrame))
                        {
                            cam.IMV_ReleaseFrame(ref oldFrame);
                        }
                    }
                    //添加数据
                    m_mutex.WaitOne();
                    m_frameQueue.Enqueue(m_frame);
                    m_mutex.ReleaseMutex();
                }
                Task.Delay(10).Wait();
            }
        }

        /// <summary>
        /// 连续模式取图
        /// </summary>
        /// <returns></returns>
        public OperateResult<HImage> ReadHImage()
        {
            OperateResult<HImage> op = new OperateResult<HImage>();
            op.IsSuccess = true;
            var hImage = new HImage();
            if (m_frameQueue.Count == 0)
            {
                Thread.Sleep(10);
                op.IsSuccess = false;
                op.Message = "m_frameQueue count is 0";
                return op;
            }

            m_mutex.WaitOne();
            m_frameQueue.TryDequeue(out IMV_Frame frame);
            m_mutex.ReleaseMutex();

            // 主动调用回收垃圾 
            // call garbage collection 
            GC.Collect();

            try
            {
                if (frame.frameInfo.pixelFormat == IMV_EPixelType.gvspPixelMono8)
                {
                    hImage.GenImage1("byte", (int)frame.frameInfo.width, (int)frame.frameInfo.height, frame.pData);
                }
            }
            catch (Exception ex)
            {
                op.IsSuccess = false;
                op.Message = ex.ToString();
            }
            finally
            {
                // 必须主动释放驱动缓存
                // Must actively release the driver cache
                cam.IMV_ReleaseFrame(ref frame);
            }
            op.Content = hImage;
            return op;
        }

        /// <summary>
        /// 连续模式设置增益取图
        /// </summary>
        /// <param name="exposuretime"></param>
        /// <returns></returns>
        public OperateResult<HImage> ReadHImageWithExposureTime(double exposuretime)
        {
            OperateResult<HImage> op = new OperateResult<HImage>();
            op.IsSuccess = true;
            var setexposure_op = SetExposureTime(exposuretime);
            if (!setexposure_op.IsSuccess)
            {
                op.IsSuccess = false;
                op.Message = setexposure_op.Message;
                return op;
            }
            var readHimage_op = ReadHImage();
            if (!readHimage_op.IsSuccess)
            {
                op.IsSuccess = false;
                op.Message = readHimage_op.Message;
                return op;
            }

            op.Content = readHimage_op.Content;
            return op;
        }

        /// <summary>
        /// 软触发取图
        /// </summary>
        /// <returns></returns>
        public OperateResult<HImage> ReadSoftTriggerHImage()
        {
            OperateResult<HImage> op = new OperateResult<HImage>();
            op.IsSuccess = true;

            var trigger_op = SoftTrigger();
            if (!trigger_op.IsSuccess)
            {
                op.IsSuccess = false;
                op.Message = trigger_op.Message;
                return op;
            }

            var getHImage_op = ReadHImage();
            if (!getHImage_op.IsSuccess)
            {
                op.IsSuccess = false;
                op.Message = getHImage_op.Message;
                return op;
            }

            op.Content = getHImage_op.Content;
            return op;
        }

        /// <summary>
        /// 软触发取图（先设置曝光值）
        /// </summary>
        /// <param name="exposuretime"></param>
        /// <returns></returns>
        public OperateResult<HImage> ReadSoftTriggerHImageWithExposureTime(double exposuretime, bool resetMode = false)
        {
            OperateResult<HImage> op = new OperateResult<HImage>();
            op.IsSuccess = true;

            var setExposureTime_op = SetExposureTime(exposuretime);
            if (!setExposureTime_op.IsSuccess)
            {
                op.IsSuccess = false;
                op.Message = setExposureTime_op.Message;
                return op;
            }

            if (resetMode)
            {
                SetTriggerMode();
                SetTriggerSource("Software");
            }

            var trigger_op = SoftTrigger();
            if (!trigger_op.IsSuccess)
            {
                op.IsSuccess = false;
                op.Message = trigger_op.Message;
                return op;
            }

            var getHImage_op = ReadHImage();
            if (!getHImage_op.IsSuccess)
            {
                op.IsSuccess = false;
                op.Message = getHImage_op.Message;
                return op;
            }

            op.Content = getHImage_op.Content;
            return op;
        }

        public void Dispose()
        {
            cam.IMV_DestroyHandle();
            cancelTokenSource.Cancel();
        }

        /// <summary>
        /// 获取相机参数
        /// </summary>
        /// <returns></returns>
        public OperateResult<CameraParam> GetCameraParm()
        {
            OperateResult<CameraParam> op = new OperateResult<CameraParam>();
            op.IsSuccess = true;
            var cameraParam = new CameraParam();

            //获取图像格式
            var pix_op = GetPixelType();
            if (!pix_op.IsSuccess)
            {
                op.IsSuccess = false;
                op.Message = pix_op.Message;
                return op;
            }
            cameraParam.PixType = pix_op.Content;

            //获取增益值
            var gain_op = GetGain();
            if (!pix_op.IsSuccess)
            {
                op.IsSuccess = false;
                op.Message = gain_op.Message;
                return op;
            }
            cameraParam.AnalogGain = gain_op.Content;

            //获取曝光值
            var exposure_op = GetExposure();
            if (!exposure_op.IsSuccess)
            {
                op.IsSuccess = false;
                op.Message = exposure_op.Message;
                return op;
            }
            cameraParam.ExposureDefault = exposure_op.Content;

            //获取ReverseX
            var reversex_op = GetReverseX();
            if (!reversex_op.IsSuccess)
            {
                op.IsSuccess = false;
                op.Message = reversex_op.Message;
                return op;
            }
            cameraParam.ReverseX = reversex_op.Content;

            //获取ReverseY
            var reversey_op = GetReverseY();
            if (!reversey_op.IsSuccess)
            {
                op.IsSuccess = false;
                op.Message = reversey_op.Message;
                return op;
            }
            cameraParam.ReverseY = reversey_op.Content;

            op.Content = cameraParam;
            return op;
        }

        /// <summary>
        /// 设置相机参数
        /// </summary>
        /// <param name="cameraparm">相机参数</param>
        public DaHuaCamera SetCameraParm(CameraParam cameraparm)
        {
            ArgumentNullException.ThrowIfNull(cameraparm);
            CameraParam = cameraparm;
            return this;
        }

        public OperateResult SetReverseX(bool enable)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;

            int res = IMV_OK;

            res = cam.IMV_SetBoolFeatureValue("ReverseX", enable);
            if (IMV_OK != res)
            {
                op.IsSuccess = false;
                op.Message = $"Set feature value failed! ErrorCode[{res}]";
            }

            CameraParam.ReverseX = enable;
            return op;
        }

        public OperateResult<bool> GetReverseX()
        {
            OperateResult<bool> op = new OperateResult<bool>();
            op.IsSuccess = true;

            int res = IMV_OK;

            bool value = false;
            res = cam.IMV_GetBoolFeatureValue("ReverseX", ref value);
            if (IMV_OK != res)
            {
                op.IsSuccess = false;
                op.Message = $"Get feature value failed! ErrorCode[{res}]";
            }

            op.Content = value;
            CameraParam.ReverseX = value;
            return op;
        }
        public OperateResult SetReverseY(bool enable)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;

            int res = IMV_OK;

            res = cam.IMV_SetBoolFeatureValue("ReverseY", enable);
            if (IMV_OK != res)
            {
                op.IsSuccess = false;
                op.Message = $"Set feature value failed! ErrorCode[{res}]";
            }

            CameraParam.ReverseY = enable;
            return op;
        }
        public OperateResult<bool> GetReverseY()
        {
            OperateResult<bool> op = new OperateResult<bool>();
            op.IsSuccess = true;

            int res = IMV_OK;

            bool value = false;
            res = cam.IMV_GetBoolFeatureValue("ReverseY", ref value);
            if (IMV_OK != res)
            {
                op.IsSuccess = false;
                op.Message = $"Get feature value failed! ErrorCode[{res}]";
            }

            op.Content = value;
            CameraParam.ReverseY = value;
            return op;
        }

        public void SetROI(uint offsetX, uint offsetY, uint width, uint height)
        {
            throw new NotImplementedException();
        }

        public OperateResult SetTriggerMode()
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            int res = IMV_OK;
            res = cam.IMV_SetEnumFeatureSymbol("TriggerMode", "On");
            if (IMV_OK != res)
            {
                op.IsSuccess = false;
                op.Message = "Set Trigger Mode failed!";
                return op;
            }
            //CameraParam.TriggerMode = flag;
            return op;
        }
        public OperateResult SetContinueMode()
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            int res = IMV_OK;
            res = cam.IMV_SetEnumFeatureSymbol("TriggerMode", "Off");
            if (IMV_OK != res)
            {
                op.IsSuccess = false;
                op.Message = "Set Continue Mode failed!";
                return op;
            }
            //CameraParam.TriggerMode = flag;
            return op;
        }

        public OperateResult SoftTrigger(int delay = 100)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;

            if (cam.IMV_IsGrabbing())
            {
                //如果队列中还有缓存，清除缓存
                m_frameQueue.Clear();
                //发送一次触发命令
                //Send Trigger Command
                int res = IMV_OK;
                res = cam.IMV_ExecuteCommandFeature("TriggerSoftware");
                Thread.Sleep(delay);
                if (IMV_OK != res)
                {
                    op.IsSuccess = false;
                    op.Message = string.Format("Execute TriggerSoftware failed! ErrorCode[{0}]", res);
                    return op;
                }
            }
            else
            {
                op.IsSuccess = false;
                op.Message = "camera grab is stop";
                return op;
            }
            return op;
        }

        public OperateResult SetTriggerSource(string source)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            int res = IMV_OK;
            //设置触发源为软触发
            //Set Trigger Source to Software
            res = cam.IMV_SetEnumFeatureSymbol("TriggerSource", source);
            if (IMV_OK != res)
            {
                op.IsSuccess = false;
                op.Message = "Set Trigger Source failed!";
                return op;
            }
            return op;
        }

        /// <summary>
        /// 获取图像类型
        /// </summary>
        /// <returns></returns>
        public OperateResult<string> GetPixelType()
        {
            OperateResult<string> op = new OperateResult<string>();
            op.IsSuccess = true;
            int res = IMV_OK;

            //获取图像格式                   
            IMV_String pixelType = new IMV_String();
            res = cam.IMV_GetEnumFeatureSymbol("PixelFormat", ref pixelType);
            if (IMV_OK != res)
            {
                op.IsSuccess = false;
                op.Message = "get image pixle format failed!";
                return op;
            }
            op.Content = pixelType.str;
            return op;
        }
        /// <summary>
        /// 设置图像类型
        /// </summary>
        /// <returns></returns>
        public OperateResult SetPixelType(string type)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            int res = IMV_OK;
            if (true == cam.IMV_IsOpen())
            {
                if (false == cam.IMV_IsGrabbing())
                {
                    res = cam.IMV_SetEnumFeatureSymbol("PixelFormat", type);
                    if (IMV_OK != res)
                    {
                        op.IsSuccess = false;
                        op.Message = "set pixelFormat fail!";
                        return op;
                    }
                    CameraParam.PixType = type;
                }
                else
                {
                    op.IsSuccess = false;
                    op.Message = "camera is grabbing! set pixelFormat fail!";
                    return op;
                }
            }
            else
            {
                op.IsSuccess = false;
                op.Message = "camera connect failed";
                return op;
            }

            return op;
        }

        /// <summary>
        /// 获取曝光
        /// </summary>
        /// <returns></returns>
        public OperateResult<double> GetExposure()
        {
            OperateResult<double> op = new OperateResult<double>();
            op.IsSuccess = true;

            int res = IMV_OK;
            double value = 0;
            res = cam.IMV_GetDoubleFeatureValue("ExposureTime", ref value);
            if (IMV_OK != res)
            {
                op.IsSuccess = false;
                op.Message = "get exposuretime failed!";
                return op;
            }
            op.Content = value;
            return op;
        }
        /// <summary>
        /// 设置曝光
        /// </summary>
        /// <returns></returns>
        public OperateResult SetExposureTime(double exposureTime)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;

            if (exposureTime < CameraParam.MinExposureTime || exposureTime > CameraParam.MaxExposureTime)
            {
                op.IsSuccess = false;
                op.Message = "exposureTime value over range!";
                return op;
            }

            int res = IMV_OK;

            res = cam.IMV_SetDoubleFeatureValue("ExposureTime", exposureTime);
            if (IMV_OK != res)
            {
                op.IsSuccess = false;
                op.Message = "set exposuretime fail!";
                return op;
            }

            return op;
        }
        /// <summary>
        /// 获取最大曝光
        /// </summary>
        /// <returns></returns>
        private OperateResult<double> GetExposureMax()
        {
            OperateResult<double> op = new OperateResult<double>();
            op.IsSuccess = true;

            int res = IMV_OK;
            double max = 0;
            res = cam.IMV_GetDoubleFeatureMax("ExposureTime", ref max);
            if (IMV_OK != res)
            {
                op.IsSuccess = false;
                op.Message = "get exposuretime max failed!";
                return op;
            }
            op.Content = max;
            return op;
        }
        /// <summary>
        /// 获取最小曝光
        /// </summary>
        /// <returns></returns>
        private OperateResult<double> GetExposureMin()
        {
            OperateResult<double> op = new OperateResult<double>();
            op.IsSuccess = true;

            int res = IMV_OK;
            double min = 0;
            res = cam.IMV_GetDoubleFeatureMin("ExposureTime", ref min);
            if (IMV_OK != res)
            {
                op.IsSuccess = false;
                op.Message = "get exposuretime min failed!";
                return op;
            }
            op.Content = min;
            return op;
        }

        /// <summary>
        /// 获取增益
        /// </summary>
        /// <returns></returns>
        public OperateResult<double> GetGain()
        {
            OperateResult<double> op = new OperateResult<double>();
            op.IsSuccess = true;

            int res = IMV_OK;
            double value = 0;
            res = cam.IMV_GetDoubleFeatureValue("Gain", ref value);
            if (IMV_OK != res)
            {
                op.IsSuccess = false;
                op.Message = "get gain failed!";
                return op;
            }
            op.Content = value;
            return op;
        }
        /// <summary>
        /// 设置增益
        /// </summary>
        /// <returns></returns>
        public OperateResult SetGain(double gain)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;

            if (gain < CameraParam.MinGain || gain > CameraParam.MaxGain)
            {
                op.IsSuccess = false;
                op.Message = "gain value over range!";
                return op;
            }

            int res = IMV_OK;

            res = cam.IMV_SetDoubleFeatureValue("Gain", gain);
            if (IMV_OK != res)
            {
                op.IsSuccess = false;
                op.Message = "set gain fail!";
                return op;
            }

            CameraParam.AnalogGain = gain;
            return op;
        }
        /// <summary>
        /// 获取最大增益
        /// </summary>
        /// <returns></returns>
        private OperateResult<double> GetGainMax()
        {
            OperateResult<double> op = new OperateResult<double>();
            op.IsSuccess = true;

            int res = IMV_OK;
            double max = 0;
            res = cam.IMV_GetDoubleFeatureMax("Gain", ref max);
            if (IMV_OK != res)
            {
                op.IsSuccess = false;
                op.Message = "get gain max failed!";
                return op;
            }
            op.Content = max;
            return op;
        }
        /// <summary>
        /// 获取最小增益
        /// </summary>
        /// <returns></returns>
        private OperateResult<double> GetGainMin()
        {
            OperateResult<double> op = new OperateResult<double>();
            op.IsSuccess = true;

            int res = IMV_OK;
            double min = 0;
            res = cam.IMV_GetDoubleFeatureMin("Gain", ref min);
            if (IMV_OK != res)
            {
                op.IsSuccess = false;
                op.Message = "get gain min failed!";
                return op;
            }
            op.Content = min;
            return op;
        }
        /// <summary>
        /// 获取帧率
        /// </summary>
        /// <returns></returns>
        public OperateResult<double> GetAcquisitionFrameRate()
        {
            OperateResult<double> op = new OperateResult<double>();
            op.IsSuccess = true;

            int ret = IMV_OK;
            double framerate = 0;
            ret = cam.IMV_GetDoubleFeatureValue("AcquisitionFrameRate", ref framerate);
            if (IMV_OK != ret)
            {
                op.IsSuccess = false;
                op.Message = $"Set feature value failed! ErrorCode[{ret}]";
                return op;
            }
            op.Content = framerate;
            return op;
        }
        /// <summary>
        /// 设置帧率
        /// </summary>
        /// <returns></returns>
        public OperateResult SetAcquisitionFrameRate(double rate)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;

            if (rate < CameraParam.MaxAcquisitionFrameRate || rate > CameraParam.MinAcquisitionFrameRate)
            {
                op.IsSuccess = false;
                op.Message = "acquisitionFrameRate value over range!";
                return op;
            }

            int res = IMV_OK;

            res = cam.IMV_SetDoubleFeatureValue("AcquisitionFrameRate", rate);
            if (IMV_OK != res)
            {
                op.IsSuccess = false;
                op.Message = "set acquisitionFrameRate fail!";
                return op;
            }

            CameraParam.AcquisitionFrameRate = rate;
            return op;
        }
        /// <summary>
        /// 获取最大帧率
        /// </summary>
        /// <returns></returns>
        private OperateResult<double> GetAcquisitionFrameRateMax()
        {
            OperateResult<double> op = new OperateResult<double>();
            op.IsSuccess = true;

            int res = IMV_OK;
            double max = 0;
            res = cam.IMV_GetDoubleFeatureMax("AcquisitionFrameRate", ref max);
            if (IMV_OK != res)
            {
                op.IsSuccess = false;
                op.Message = "get acquisitionFrameRate max failed!";
                return op;
            }
            op.Content = max;
            return op;
        }
        /// <summary>
        /// 获取最小帧率
        /// </summary>
        /// <returns></returns>
        private OperateResult<double> GetAcquisitionFrameRateMin()
        {
            OperateResult<double> op = new OperateResult<double>();
            op.IsSuccess = true;

            int res = IMV_OK;
            double min = 0;
            res = cam.IMV_GetDoubleFeatureMin("AcquisitionFrameRate", ref min);
            if (IMV_OK != res)
            {
                op.IsSuccess = false;
                op.Message = "get acquisitionFrameRate min failed!";
                return op;
            }
            op.Content = min;
            return op;
        }
    }
}
