using IModule.FDLPT.Alarm;
using IModule.FDLPT.Camera;
using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using IModule.FDLPT.View;
using Master.Core;
using Master.Core.Module;
using System.Windows;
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
        public HomeViewModel(GlobalService service, AlarmManager alarmManager)
        {
            IPlatformService.Default.ModuleActionsRegister(0, OnModuleSwitched, OnInit, OnRelease);
            ProcessController _processController = new ProcessController();
            if (!CommonInfo.Demo)
            {
                _processController.RunProcessAsync(cts.Token);
            }

            _service = service;
            _alarmManager = alarmManager;
            _alarmManager.AlarmOccur += AlarmOccur;
            _alarmManager.AlarmHandled += AlarmHandled;
        }

        public void OnModuleSwitched(bool isSwitch)
        {
            //if (isSwitch)
            //{
            //    //模块切换
            //    LogManager.GetInstance().Log(ELogType.Operation, $"模块已切换");
            //}
        }

        public async void OnInit(IProgress<ISplashInfo> progress)
        {
            SingletonRegistry.RegisterSingletons();
            //初始化
            LogManager.GetInstance().Log(ELogType.Operation, "模块初始化");
            //初始化相机
            progress.Report(ISplashInfo.CreateInstance(0, "相机加载"));
            InitialCameras();

            //PLC连接
            _service.PLC.ConnectStatusChanged += MachineStatuChanged;
            progress.Report(ISplashInfo.CreateInstance(50, "PLC加载"));
            var op = await _service.PLC.ConnectServer();

            LogManager.GetInstance();
            //Application.Current.Dispatcher.Invoke(() =>
            //{
            //    SingletonRegistry.RegisterSingletons();
            //});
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
            _service.PLC.ConnectClose();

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
            if (_service.CameraParamList.Count > 0)
            {
                _service.Cameras = Enumerable.Range(0, _service.CameraParamList.Count).Select(o => new DaHuaCamera()).ToList();
                List<IMV_DeviceInfo> cameralist = DaHuaCamera.SearchDevices().Content;

                if (cameralist == null)
                {
                    _service.CameraParamList.ForEach(o => IPlatformService.Default.SetMachineStatus(o.Name, MachineConnectStatus.Disconnect));
                    return;
                }

                Parallel.For(0, _service.CameraParamList.Count, (i) => {
                    ////监控相机状态

                    _service.Cameras[i].CameraStatuChanged += MachineStatuChanged;
                    //打开相机
                    int index = cameralist.FindIndex(o => o.cameraName == _service.CameraParamList[i].Name);

                    if (index > -1)
                    {
                        var op = _service.Cameras[i].AddCameraInfo(cameralist[index]).SetCameraParm(_service.CameraParamList[i]).Open();

                        if (op != null && op.IsSuccess)
                        {
                            IPlatformService.Default.SetMachineStatus(_service.CameraParamList[i].Name, MachineConnectStatus.Connecting);
                            LogManager.GetInstance().Log( ELogType.Info, $"相机{_service.CameraParamList[i].Name}:已打开");
                        }
                        else
                        {
                            IPlatformService.Default.SetMachineStatus(_service.CameraParamList[i].Name, MachineConnectStatus.Disconnect);
                            LogManager.GetInstance().Log(ELogType.Info, $"相机{_service.CameraParamList[i].Name}:打开失败:{op?.Message}");
                        }
                    }
                    else
                    {
                        IPlatformService.Default.SetMachineStatus(_service.CameraParamList[i].Name, MachineConnectStatus.Disconnect);
                        LogManager.GetInstance().Log(ELogType.Info, $"未找到相机：{_service.CameraParamList[i].Name}");
                    }
                });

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
        /// 复位机台
        /// </summary>
        [RelayCommand]
        public void ResetMachine()
        {
            _service.PLC.Write<bool>("ns=2;s=通道 1.设备 2.reset", true);
        }
        /// <summary>
        /// 切换调试模式
        /// </summary>
        [RelayCommand]
        public void SwitchDebugMode()
        {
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
        public HWindow HWindow1 { get; set; }
        public HWindow HWindow3 { get; set; }
        public HWindow HWindow5 { get; set; }
        public HWindow HWindow7 { get; set; }
        public HWindow HWindow9 { get; set; }
        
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
