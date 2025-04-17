using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;
using IModule.FDLPT.Alarm;
using IModule.FDLPT.Camera;
using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using IModule.FDLPT.View;
using IModule.FDLPT.Vision;
using MasterServices.Reflection;
using Microsoft.Extensions.Logging;
using Microsoft.Identity.Client;
using MvCamCtrl.NET;
using MVSDK_Net;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing.Text;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Sources;
using System.Windows.Forms;
using System.Windows.Navigation;
using System.Xml.Linq;
using static Azure.Core.HttpHeader;
using static MVSDK_Net.IMVDefine;

namespace IModule.FDLPT.ViewModel
{
    partial class HomeViewModel: ObservableRecipient
    {
        [ObservableProperty]
        private bool _isHasAlarm = false;
        [ObservableProperty]
        private bool _isDebugMode = false;

        CancellationTokenSource cts = new CancellationTokenSource();
        public HomeViewModel()
        {
            ProcessController _processController = new ProcessController();
            if (!CommonInfo.Demo)
            {
                _processController.RunProcessAsync(cts.Token);
            }

            SingletonRegistry.RegisterSingletons();
            AlarmManager.GetInstance().AlarmOccur += AlarmOccur;
            AlarmManager.GetInstance().AlarmHandled += AlarmHandled;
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
            if (GlobalService.CameraParamList.Count > 0)
            {
                GlobalService.Cameras = Enumerable.Range(0, GlobalService.CameraParamList.Count).Select(o => new DaHuaCamera()).ToList();
                List<IMV_DeviceInfo> cameralist = DaHuaCamera.SearchDevices().Content;

                if (cameralist == null)
                {
                    GlobalService.CameraParamList.ForEach(o => MasterStatus.SetMachineStatus(o.Name, MachineConnectStatus.Disconnect));
                    return;
                }

                Parallel.For(0, GlobalService.CameraParamList.Count, (i) => {
                    ////监控相机状态

                    GlobalService.Cameras[i].CameraStatuChanged += MachineStatuChanged;
                    //打开相机
                    int index = cameralist.FindIndex(o => o.cameraName == GlobalService.CameraParamList[i].Name);

                    if (index > -1)
                    {
                        var op = GlobalService.Cameras[i].AddCameraInfo(cameralist[index]).SetCameraParm(GlobalService.CameraParamList[i]).Open();

                        if (op != null && op.IsSuccess)
                        {
                            MasterStatus.SetMachineStatus(GlobalService.CameraParamList[i].Name, MachineConnectStatus.Connecting);
                            LogManager.GetInstance().Log( ELogType.Info, $"相机{GlobalService.CameraParamList[i].Name}:已打开");
                        }
                        else
                        {
                            MasterStatus.SetMachineStatus(GlobalService.CameraParamList[i].Name, MachineConnectStatus.Disconnect);
                            LogManager.GetInstance().Log(ELogType.Info, $"相机{GlobalService.CameraParamList[i].Name}:打开失败:{op?.Message}");
                        }
                    }
                    else
                    {
                        MasterStatus.SetMachineStatus(GlobalService.CameraParamList[i].Name, MachineConnectStatus.Disconnect);
                        LogManager.GetInstance().Log(ELogType.Info, $"未找到相机：{GlobalService.CameraParamList[i].Name}");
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
            MasterStatus.SetMachineStatus(machineName, status);
            LogManager.GetInstance().Log(ELogType.Info, $"相机{machineName}:{msg}");
        }

        /// <summary>
        /// 初始化
        /// </summary>
        public void Inital()
        {
            //初始化相机
            InitialCameras();

            //PLC连接
            GlobalService.PLC.ConnectStatusChanged += MachineStatuChanged;
            GlobalService.PLC.ConnectServer();

            //初始化报警与日志
            AlarmManager.GetInstance();
            LogManager.GetInstance();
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
            if (param is string pos)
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
            GlobalService.PLC.Write<bool>("ns=2;s=通道 1.设备 2.reset", true);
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
        /// 打开印刷参数（全）界面
        /// </summary>
        [RelayCommand]
        public void OpenPrintParamSetWindow()
        {
            HelperWindowModel.GetInstance().Show<PrintParamSetView>();
        }
        /// <summary>
        /// 标定窗口
        /// </summary>
        [RelayCommand]
        public void OpenCalibrationWindow()
        {
            HelperWindowModel.GetInstance().Show<CalibrationView>();
        }

        [RelayCommand]
        private async void Test()
        {
            try
            {
                HelperWindowModel.GetInstance().Show<PLCDataInteractionView>();
            }
            catch (Exception ex)
            {

            }
        }
    }
}
