using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Instrument;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using IModule.FDLPT.View;
using IModule.FDLPT.Vision;
using Master.Core;
using Master.Core.Module;
using Microsoft.Extensions.Logging;
using Opc.Ua;
using OpenTK.Audio.OpenAL;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static System.Net.Mime.MediaTypeNames;

namespace IModule.FDLPT.ViewModel.Page
{
    public partial class SystemSettingViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();
        [ObservableProperty]
        private int _selectedMachineIndex = 0;

        [ObservableProperty]
        private string _pLCLabel = "ns=4;s=|var|Inovance-PLC.Application.GVL_HMIPara.bArr_HMIOpt";
        [ObservableProperty]
        private string _pLCValue;

        [ObservableProperty]
        public ushort _elementCount = 1;
        [ObservableProperty]
        private int _selectedTypeIndex = 0;
        [ObservableProperty]
        private bool _isArray;
        public SystemSettingViewModel()
        {
            IPlatformService.Default.OnLogionChanged += LoginInfoChanged;
        }


        #region 系统选项


        #endregion

        #region PLC配置



        #endregion

        #region PLC测试
        private string startSymbolVal = string.Empty;
        /// <summary>
        /// <inheritdoc cref="Symbol.Start"/>的值(字符串形式)
        /// </summary>
        public string StartSymbolVal
        {
            get => startSymbolVal;
            set => SetProperty(ref startSymbolVal, value);
        }


        private string patternSymbolVal = string.Empty;
        /// <summary>
        /// <inheritdoc cref="Symbol.Pattern"/>的值(字符串形式)
        /// </summary>
        public string PatternSymbolVal
        {
            get => patternSymbolVal;
            set => SetProperty(ref patternSymbolVal, value);
        }


        private string resultSymbolVal = string.Empty;
        /// <summary>
        /// <inheritdoc cref="Symbol.Result"/>的值(字符串形式)
        /// </summary>
        public string ResultSymbolVal
        {
            get => resultSymbolVal;
            set => SetProperty(ref resultSymbolVal, value);
        }


        private string coordinateSymbolVal = string.Empty;
        /// <summary>
        /// <inheritdoc cref="Symbol.Coordinate"/>的值(字符串形式)
        /// </summary>
        public string CoordinateSymbolVal
        {
            get => coordinateSymbolVal;
            set => SetProperty(ref coordinateSymbolVal, value);
        }
        private string photoCompletionSymbolVal = string.Empty;
        /// <summary>
        /// <inheritdoc cref="Symbol.PhotoCompletion"/>的值(字符串形式)
        /// </summary>
        public string PhotoCompletionSymbolVal
        {
            get => photoCompletionSymbolVal;
            set => SetProperty(ref photoCompletionSymbolVal, value);
        }
        #endregion

        #region 权限
        /// <summary>
        /// 工程师权限
        /// </summary>
        [ObservableProperty]
        private bool engineerAuthority = false;

        /// <summary>
        /// 供应商权限
        /// </summary>
        [ObservableProperty]
        private bool adminAuthority = false;

        /// <summary>
        /// 登录用户信息变更
        /// </summary>
        /// <param name="userInfo"></param>
        private void LoginInfoChanged(IUserInfo userInfo)
        {
            switch (userInfo.Role)
            {
                case Role.None:
                case Role.Customize:
                case Role.Employee:
                    EngineerAuthority = false;
                    AdminAuthority = false;
                    break;
                case Role.Engineer:
                    EngineerAuthority = true;
                    AdminAuthority = false;
                    break;
                case Role.Supplier:
                    EngineerAuthority = true;
                    AdminAuthority = true;
                    break;
            }
            EngineerAuthority = EngineerAuthority || CommonInfo.Demo;
            AdminAuthority = AdminAuthority || CommonInfo.Demo;
        }
        #endregion

        #region 相机内参导入
        /// <summary>
        /// 相机内参导入
        /// </summary>
        [RelayCommand]
        void ImportCameraParam()
        {

            if (_service.MainTaskRunStatus == RunStatus.Run)
            {
                IPlatformService.Default.ShowAlertMessage("请先暂停软件", AlertMessageType.Warn);
                return;
            }
            HelperWindowModel.GetInstance().Show<ImportCameraParamView>();
        }
        #endregion

        /// <summary>
        /// 刷新通讯配置命令
        /// </summary>
        [RelayCommand]
        public void Refresh()
        {
            var config = SqlSugarHelper.DB.Queryable<SystemConfig>().Single();
            Service.SystemConfig = config;
        }
        /// <summary>
        /// 保存通讯配置命令
        /// </summary>
        [RelayCommand]
        public void Save()
        {
            SqlSugarHelper.DB.Updateable<SystemConfig>(Service.SystemConfig).Where(o => o.Id == Service.SystemConfig.Id).ExecuteCommand();
        }

        /// <summary>
        /// 测试通讯连接命令
        /// </summary>
        [RelayCommand]
        public async Task Connect()
        {
            bool res = true;
            if (SelectedMachineIndex == 0)
            {
                try
                {
                    MachineBase.GetMachine<CoolWaterMachine>().Open();
                    IPlatformService.Default.ShowAlertMessage(MachineBase.GetMachine<CoolWaterMachine>().IsConnected.ToString(), AlertMessageType.Success);
                }
                catch (Exception ex)
                {
                    //IsConnected = false;
                    LogManager.GetInstance().Log(ELogType.Error, $"冷水机连接异常: {ex.Message}");
                    throw;
                }
            }
            else
            {
                try
                {
                    MachineBase.GetMachine<CoolWaterMachine>().Open();
                    IPlatformService.Default.ShowAlertMessage(MachineBase.GetMachine<CoolWaterMachine>().IsConnected.ToString(), AlertMessageType.Success);
                }
                catch (Exception ex)
                {
                    //IsConnected = false;
                    LogManager.GetInstance().Log(ELogType.Error, $"测距仪连接异常: {ex.Message}");
                    throw;
                }
            }
        }
        
        /// <summary>
        /// PLC测试-读取标签命令
        /// </summary>
        [RelayCommand]
        async Task PLCReadSymbolVal(string item)
        {
            OPC plc = (OPC)IPlatformService.Default.GetSingleton<IPLC>();
            try
            {
                if (IsArray)
                {
                    if (SelectedTypeIndex == 0)
                    {
                        var op = plc.ReadArray<bool>(PLCLabel, ElementCount);
                        if (op.IsSuccess)
                        {
                            PLCValue = op.Content.ToJsonString();
                        }
                    }
                    else if (SelectedTypeIndex == 1)
                    {
                        var op = plc.ReadArray<short>(PLCLabel, ElementCount);
                        if (op.IsSuccess)
                        {
                            PLCValue = op.Content.ToJsonString();
                        }
                    }
                    else if (SelectedTypeIndex == 2)
                    {
                        var op = plc.ReadArray<int>(PLCLabel, ElementCount);
                        if (op.IsSuccess)
                        {
                            PLCValue = op.Content.ToJsonString();
                        }
                    }
                    else if (SelectedTypeIndex == 3)
                    {
                        var op = plc.ReadArray<float>(PLCLabel, ElementCount);
                        if (op.IsSuccess)
                        {
                            PLCValue = op.Content.ToJsonString();
                        }
                    }
                    else if (SelectedTypeIndex == 4)
                    {
                        var op = plc.ReadArray<double>(PLCLabel, ElementCount);
                        if (op.IsSuccess)
                        {
                            PLCValue = op.Content.ToJsonString();
                        }
                    }
                    else if (SelectedTypeIndex == 5)
                    {
                        var op = plc.ReadArray<long>(PLCLabel, ElementCount);
                        if (op.IsSuccess)
                        {
                            PLCValue = op.Content.ToJsonString();
                        }
                    }
                    else if (SelectedTypeIndex == 6)
                    {
                        var op = plc.ReadArray<string>(PLCLabel, ElementCount);
                        if (op.IsSuccess)
                        {
                            PLCValue = op.Content.ToJsonString();
                        }
                    }
                }
                else
                {
                    if (SelectedTypeIndex == 0)
                    {
                        var op = plc.Read<bool>(PLCLabel);
                        if (op.IsSuccess)
                        {
                            PLCValue = op.Content.ToJsonString();
                        }
                    }
                    else if (SelectedTypeIndex == 1)
                    {
                        var op = plc.Read<short>(PLCLabel);
                        if (op.IsSuccess)
                        {
                            PLCValue = op.Content.ToJsonString();
                        }
                    }
                    else if (SelectedTypeIndex == 2)
                    {
                        var op = plc.Read<int>(PLCLabel);
                        if (op.IsSuccess)
                        {
                            PLCValue = op.Content.ToJsonString();
                        }
                    }
                    else if (SelectedTypeIndex == 3)
                    {
                        var op = plc.Read<float>(PLCLabel);
                        if (op.IsSuccess)
                        {
                            PLCValue = op.Content.ToJsonString();
                        }
                    }
                    else if (SelectedTypeIndex == 4)
                    {
                        var op = plc.Read<double>(PLCLabel);
                        if (op.IsSuccess)
                        {
                            PLCValue = op.Content.ToJsonString();
                        }
                    }
                    else if (SelectedTypeIndex == 5)
                    {
                        var op = plc.Read<long>(PLCLabel);
                        if (op.IsSuccess)
                        {
                            PLCValue = op.Content.ToJsonString();
                        }
                    }
                    else if (SelectedTypeIndex == 6)
                    {
                        var op = plc.Read<string>(PLCLabel);
                        if (op.IsSuccess)
                        {
                            PLCValue = op.Content;
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                IPlatformService.Default.ShowToastMessage($"读取PLC标签{PLCLabel}失败\n{ex}");
            }
        }
        /// <summary>
        /// PLC测试-写入标签命令
        /// </summary>
        [RelayCommand]
        async Task PLCWriteSymbolVal(string item)
        {
            EIP plc = (EIP)IPlatformService.Default.GetSingleton<IPLC>();
            try
            {
                if (IsArray)
                {
                    if (SelectedTypeIndex == 0)
                    {
                        var arr = PLCValue.FromJSON<bool[]>();
                        var res = plc.WriteArray(PLCLabel, arr);
                        IPlatformService.Default.ShowToastMessage(res.IsSuccess.ToString());
                    }
                    else if (SelectedTypeIndex == 1)
                    {
                        var arr = PLCValue.FromJSON<short[]>();
                        var res = plc.WriteArray(PLCLabel, arr);
                        IPlatformService.Default.ShowToastMessage(res.IsSuccess.ToString());
                    }
                    else if (SelectedTypeIndex == 2)
                    {
                        var arr = PLCValue.FromJSON<int[]>();
                        var res = plc.WriteArray(PLCLabel, arr);
                        IPlatformService.Default.ShowToastMessage(res.IsSuccess.ToString());
                    }
                    else if (SelectedTypeIndex == 3)
                    {
                        var arr = PLCValue.FromJSON<float[]>();
                        var res = plc.WriteArray(PLCLabel, arr);
                        IPlatformService.Default.ShowToastMessage(res.IsSuccess.ToString());
                    }
                    else if (SelectedTypeIndex == 4)
                    {
                        var arr = PLCValue.FromJSON<double[]>();
                        var res = plc.WriteArray(PLCLabel, arr);
                        IPlatformService.Default.ShowToastMessage(res.IsSuccess.ToString());
                    }
                    else if (SelectedTypeIndex == 5)
                    {
                        var arr = PLCValue.FromJSON<long[]>();
                        var res = plc.WriteArray(PLCLabel, arr);
                        IPlatformService.Default.ShowToastMessage(res.IsSuccess.ToString());
                    }
                    else
                    {
                        var arr = PLCValue.FromJSON<string[]>();
                        var res = plc.WriteStringArray(PLCLabel, arr);
                        IPlatformService.Default.ShowToastMessage(res.IsSuccess.ToString());
                    }
                }
                else
                {
                    if (SelectedTypeIndex == 0)
                    {
                        var arr = PLCValue.FromJSON<bool>();
                        var res = plc.Write(PLCLabel, arr);
                        IPlatformService.Default.ShowToastMessage(res.IsSuccess.ToString());
                    }
                    else if (SelectedTypeIndex == 1)
                    {
                        var arr = PLCValue.FromJSON<short>();
                        var res = plc.Write(PLCLabel, arr);
                        IPlatformService.Default.ShowToastMessage(res.IsSuccess.ToString());
                    }
                    else if (SelectedTypeIndex == 2)
                    {
                        var arr = PLCValue.FromJSON<int>();
                        var res = plc.Write(PLCLabel, arr);
                        IPlatformService.Default.ShowToastMessage(res.IsSuccess.ToString());
                    }
                    else if (SelectedTypeIndex == 3)
                    {
                        var arr = PLCValue.FromJSON<float>();
                        var res = plc.Write(PLCLabel, arr);
                        IPlatformService.Default.ShowToastMessage(res.IsSuccess.ToString());
                    }
                    else if (SelectedTypeIndex == 4)
                    {
                        var arr = PLCValue.FromJSON<double>();
                        var res = plc.Write(PLCLabel, arr);
                        IPlatformService.Default.ShowToastMessage(res.IsSuccess.ToString());
                    }
                    else if (SelectedTypeIndex == 5)
                    {
                        var arr = PLCValue.FromJSON<long>();
                        var res = plc.Write(PLCLabel, arr);
                        IPlatformService.Default.ShowToastMessage(res.IsSuccess.ToString());
                    }
                    else
                    {
                        var arr = PLCValue.FromJSON<string>();
                        var res = plc.WriteString(PLCLabel, arr);
                        IPlatformService.Default.ShowToastMessage(res.IsSuccess.ToString());
                    }
                }
            }
            catch (System.Exception ex)
            {

                IPlatformService.Default.ShowToastMessage("写入异常");
                LogManager.GetInstance().Log(ELogType.Error, $"写入PLC标签{item}失败\n{ex}");
            }

        }


        /// <summary>
        /// 打开图像保存路径
        /// </summary>
        /// <param name="path"></param>
        [RelayCommand]
        void OpenPath(string? path)
        {
            if (string.IsNullOrWhiteSpace(path) || Directory.Exists(path) == false)
            {
                IPlatformService.Default.ShowToastMessage("路径不存在或不合法,请重新检查");
            }
            try
            {
                if (Directory.Exists(Path.GetDirectoryName(path)))
                {
                    System.Diagnostics.Process.Start("explorer.exe", $"/e,/select,{path}");


                }
                else
                {
                    IPlatformService.Default.ShowToastMessage("路径不存在或不合法,请重新检查");
                }

            }
            catch (Exception ex)
            {
                IPlatformService.Default.ShowAlertMessage("打开图像路径异常", AlertMessageType.Error);
                LogManager.GetInstance().Log(ELogType.Error, "打开图像路径异常\n{0}", ex);
            }

        }
    }
}
