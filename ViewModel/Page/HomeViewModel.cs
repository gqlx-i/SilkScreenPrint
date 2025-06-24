using IModule.FDLPT.Alarm;
using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using IModule.FDLPT.View;
using IModule.FDLPT.Vision;
using Master.Core;
using Master.Core.Camera;
using Master.Core.Module;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OpenTK.Audio.OpenAL;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Media3D;
using static MVSDK_Net.IMVDefine;

namespace IModule.FDLPT.ViewModel.Page
{
    public partial class HomeViewModel: ObservableRecipient
    {
        [ObservableProperty]
        private bool _isHasAlarm = false;
        [ObservableProperty]
        private bool _isDebugMode = false;

        CancellationTokenSource cts = new CancellationTokenSource();

        GlobalService _service;
        AlarmManager _alarmManager;
        OPC _plc;
        public HomeViewModel(GlobalService service, AlarmManager alarmManager, OPC plc)
        {
            IPlatformService.Default.ModuleActionsRegister(0, OnModuleSwitched, OnInit, OnRelease);
            ProcessController _processController = IPlatformService.Default.GetSingleton<ProcessController>();

            _service = service;
            _plc = plc;
            _alarmManager = alarmManager;
            _alarmManager.AlarmOccur += AlarmOccur;
            _alarmManager.AlarmHandled += AlarmHandled;
        }

        public void OnModuleSwitched(bool isSwitch)
        {
            if (isSwitch)
            {
                var tag = _plc.GetTagInfoByGroup("Operation").FirstOrDefault();
                IsDebugMode = _plc.Read<bool>(tag.Members[12].TT).GetValue() != true;
            }
        }

        public void OnInit(IProgress<ISplashInfo> progress)
        {
            //注册窗口单例
            SingletonRegistry.RegisterSingletons();
            progress.Report(ISplashInfo.CreateInstance(10, "初始化页面"));
            //初始化算法(加载算法文件、关闭调试模式)
            IPlatformService.Default.GetSingleton<VisionHelper>().Init();
            //初始化
            LogManager.GetInstance().Log(ELogType.Operation, "模块初始化");
            //初始化相机
            progress.Report(ISplashInfo.CreateInstance(30, "相机加载"));
            InitialCameras();
            //PLC连接
            progress.Report(ISplashInfo.CreateInstance(60, "PLC加载")); 
            _plc.ConnectStatusChanged += MachineStatuChanged;
            _plc.ConnectServer();
            progress.Report(ISplashInfo.CreateInstance(90, "视觉通讯加载")); 
            IPlatformService.Default.GetSingleton<ModbusTcp>().ConnectStatusChanged += MachineStatuChanged;
            IPlatformService.Default.GetSingleton<ModbusTcp>().ConnectServer();

            LogManager.GetInstance();
        }

        public void OnRelease()
        {
            //释放
            LogManager.GetInstance().Log(ELogType.Operation, "模块释放");
            cts.Cancel();
            cts.Dispose();
            _alarmManager.AlarmOccur -= AlarmOccur;
            _alarmManager.AlarmHandled -= AlarmHandled;
            _service.Cameras.ForEach(o => o.Close());
            _plc.ConnectClose();

            //关闭单例窗口
            HelperWindowModel.GetInstance().CloseWindow();
        }

        /// <summary>
        /// 报警处理时触发
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AlarmHandled(object? sender, AlarmInfo e)
        {
            if (AlarmManager.CurAlarms.Count == 0)
            {
                IsHasAlarm = false;
            }
        }

        /// <summary>
        /// 报警触发时触发
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AlarmOccur(object? sender, AlarmInfo e)
        {
            IsHasAlarm = true;
        }

        /// <summary>
        /// 相机初始化
        /// </summary>
        public void InitialCameras()
        {
            //连接相机
            int count = _service.CameraParamList.Count;
            if (count > 0)
            {
                _service.Cameras = Enumerable.Range(0, count).Select(o => IPlatformService.Default.Services.GetService<ICamera<HImage>>()).ToList();
                Parallel.For(0, count, o =>
                {
                    _service.Cameras[o].Tag = _service.CameraParamList[o].ParamID;
                    _service.Cameras[o].CameraStatuChanged += MachineStatuChanged;
                    _service.Cameras[o].ImageReviced += ImageReviced; ;
                    var res = _service.Cameras[o].RegisterImageConvertor((w, h, ptr) =>
                    {
                        HImage image = new HImage();
                        image.GenImage1Extern("byte", (int)w, (int)h, ptr, IntPtr.Zero);
                        return image.RotateImage(_service.CameraParamList[o].RotateAngle, "constant"); //添加旋转角度参数
                    }).Open($"{_service.CameraParamList[o].Name}")
                    .Then(() => _service.Cameras[o].SetTriggerMode())
                     .Then(() => _service.Cameras[o].SetTriggerSource())
                      .Then(() => _service.Cameras[o].SetExposure(1500))
                      .Then(() => _service.Cameras[o].SetParameter("ReverseX", _service.CameraParamList[o].ReverseX))
                      .Then(() => _service.Cameras[o].SetParameter("ReverseY", _service.CameraParamList[o].ReverseY))
                      .Then(() => _service.Cameras[o].StartGrabbing())
                    ;
                    if (res.IsSuccess)
                    {
                        LogManager.GetInstance().LogInfo("连接成功");
                        var devInfo = _service.Cameras[o].GetDeviceInfo();
                        if (devInfo.IsSuccess)
                        {
                            IPlatformService.Default.SetMachineStatus(_service.CameraParamList[o].Name, MachineConnectStatus.Connecting);
                            LogManager.GetInstance().LogInfo($"相机信息：");

                            devInfo.Content.ToList().ForEach(i =>
                            {
                                LogManager.GetInstance().LogInfo($"{i.Key}：{i.Value}");
                            });
                        }
                        else
                        {
                            IPlatformService.Default.SetMachineStatus(_service.CameraParamList[o].Name, MachineConnectStatus.Disconnect);
                            LogManager.GetInstance().LogError($"获取相机信息失败:{devInfo.Message}");
                        }
                    }
                    else
                    {
                        IPlatformService.Default.SetMachineStatus(_service.CameraParamList[o].Name, MachineConnectStatus.Disconnect);
                        LogManager.GetInstance().LogError($"连接失败:{res.Message}");
                    }
                });
            }
        }

        //只有连续模式、SoftTriiger才会触发回调
        private void ImageReviced(string arg1, object arg2, HImage? arg3)
        {
            if (arg3 != null)
            {
                HOperatorSet.DispImage(arg3, HWindows[((CameraId)arg2)]);
                arg3.Dispose();
            }
            else
            {
                LogManager.GetInstance().LogError("相机回调图像为空");
            }
        }

        /// <summary>
        /// 相机状态改变
        /// </summary>
        /// <param name="machineName">机器名</param>
        /// <param name="status">状态</param>
        private void MachineStatuChanged(string machineName, MachineConnectStatus status)
        {
            var msg = string.Empty;
            if (status == MachineConnectStatus.Connecting)
            {
                msg = "已连接";
            }
            else if (status == MachineConnectStatus.Disconnect)
            {
                msg = "未连接";
            }
            IPlatformService.Default.SetMachineStatus(machineName, status);
            LogManager.GetInstance().Log(ELogType.Info, $"相机{machineName}:{msg}");
        }

        /// <summary>
        /// 工艺参数窗口
        /// </summary>
        [RelayCommand]
        public void OpenPrintParameterWindow()
        {
            HelperWindowModel.GetInstance().Show<PrintParameterView>();
        }
        /// <summary>
        /// 台盘操作窗口
        /// </summary>
        /// <param name="param">台盘号</param>
        [RelayCommand]
        public void OpenTableOperationWindow(object param)
        {
            if (param is TableId pos)
            {
                WeakReferenceMessenger.Default.Send(pos.ToString(), "TableClick");
            }
        }
        /// <summary>
        /// 日志窗口
        /// </summary>
        [RelayCommand]
        public void OpenLogWindow()
        {
            HelperWindowModel.GetInstance().Show<LogView>();
        }
        /// <summary>
        /// 历史报警窗口
        /// </summary>
        [RelayCommand]
        public void OpenHistoryAlarmWindow()
        {
            HelperWindowModel.GetInstance().Show<AlarmView>();
        }
        /// <summary>
        /// 称重页面
        /// </summary>
        [RelayCommand]
        public void OpenWeightingWindow()
        {
            HelperWindowModel.GetInstance().Show<WeightingView>();
        }
        /// <summary>
        /// 复位机台
        /// </summary>
        [RelayCommand]
        public void ResetMachine()
        {
            var tag = _plc.GetTagInfoByGroup("Operation").FirstOrDefault();
            _plc.Write<bool>(tag.Members[1].TT, true).Check("复位");
        }
        /// <summary>
        /// 切换调试模式
        /// </summary>
        [RelayCommand]
        public void SwitchDebugMode()
        {
            var tag = _plc.GetTagInfoByGroup("Operation").FirstOrDefault();
            _plc.Write<bool>(tag.Members[12].TT, IsDebugMode).Check("切换调试模式");
            IsDebugMode = !IsDebugMode;
        }
        /// <summary>
        /// 轴控制窗口
        /// </summary>
        [RelayCommand]
        public void OpenAxisControlWindow()
        {
            HelperWindowModel.GetInstance().Show<AxisControlView>();
        }
        /// <summary>
        /// IO监控控制窗口
        /// </summary>
        [RelayCommand]
        public void OpenIOMonitorWindow()
        {
            HelperWindowModel.GetInstance().Show<IOView>();
        }
        /// <summary>
        /// 打开测高窗口
        /// </summary>
        [RelayCommand]
        public void OpenHeightMeasureWindow()
        {
            HelperWindowModel.GetInstance().Show<HeightMeasureView>();
        }
        /// <summary>
        /// 打开印刷参数（全）界面
        /// </summary>
        [RelayCommand]
        public void OpenPrintParamSetWindow()
        {
            HelperWindowModel.GetInstance().Show<PrintParamSetView>();
        }
        /// <summary>
        /// 打开运动设置窗口
        /// </summary>
        [RelayCommand]
        public void OpenMoveParameterWindow()
        {
            HelperWindowModel.GetInstance().Show<MoveParameterView>();
        }
        /// <summary>
        /// 打开皮带参数窗口
        /// </summary>
        [RelayCommand]
        public void OpenBeltParameterWindow()
        {
            HelperWindowModel.GetInstance().Show<BeltParameterView>();
        }
        /// <summary>
        /// 下发参数窗口
        /// </summary>
        [RelayCommand]
        public void OpenPLCDataInteractionWindow()
        {
            HelperWindowModel.GetInstance().Show<PLCDataInteractionView>();
        }
        /// <summary>
        /// 打开寻找相机窗口
        /// </summary>
        [RelayCommand]
        public void OpenFindCameraWindow()
        {
            HelperWindowModel.GetInstance().Show<FindCameraView>();
        }
        /// <summary>
        /// 标定窗口
        /// </summary>
        [RelayCommand]
        public void OpenCalibrationWindow()
        {
            HelperWindowModel.GetInstance().Show<CalibrationView>();
        }
        /// <summary>
        /// 丝网矫正窗口
        /// </summary>
        [RelayCommand]
        public void OpenBenchmarkTeachingWindow()
        {
            HelperWindowModel.GetInstance().Show<BenchmarkTeachingView>();
        }
        /// <summary>
        /// 最新裂片窗口
        /// </summary>
        [RelayCommand]
        public void OpenLatestSplintersWindow()
        {
            HelperWindowModel.GetInstance().Show<LatestSplintersView>();
        }
        /// <summary>
        /// 产能统计窗口
        /// </summary>
        [RelayCommand]
        public void OpenProductionStatisticsWindow()
        {
            HelperWindowModel.GetInstance().Show<ProductionStatisticsView>();
        }
        /// <summary>
        /// 运动时间窗口
        /// </summary>
        [RelayCommand]
        public void OpenRunTimeWindow()
        {
            HelperWindowModel.GetInstance().Show<RunTimeView>();
        }
        public Dictionary<CameraId, HWindow> HWindows { get; set; } = new Dictionary<CameraId, HWindow>();
        
        /// <summary>
        /// 保存当前图像
        /// </summary>
        [RelayCommand]
        public void SaveCurImage(object parameter)
        {
            if (parameter is HSmartWindowControlWPF halconWindow)
            {
                string name = halconWindow.Name; // 获取控件名称（如HControl1、HControl3等）

                // 根据控件名称确定是哪个相机
                int cameraIndex = 0;
                switch (name)
                {
                    case "HControl1": cameraIndex = 1; break;
                    case "HControl3": cameraIndex = 3; break;
                    case "HControl5": cameraIndex = 5; break;
                    case "HControl7": cameraIndex = 7; break;
                    case "HControl9": cameraIndex = 9; break;
                }

                // 使用相机索引保存相应的图像
                //SaveCameraImage(cameraIndex);
            }
        }
    }
}
