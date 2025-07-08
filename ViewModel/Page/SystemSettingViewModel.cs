using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using IModule.FDLPT.Alarm;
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
using Microsoft.Win32;
using NPOI.SS.Formula.Functions;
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
using System.Windows.Shapes;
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

        private IPLCOperation _plc = ((IPLCOperation)IPlatformService.Default.GetSingleton<IPLCOperation>());
        public SystemSettingViewModel()
        {
            IPlatformService.Default.ModuleActionsRegister(3, OnModuleSwitched, OnInit, OnRelease);
            IPlatformService.Default.OnLogionChanged += LoginInfoChanged;
        }

        public void OnModuleSwitched(bool isSwitch)
        {
            if (isSwitch)
            {
                var tag = new PlcTag();
                var datas = _plc.Read<float>(tag.TT, 10).GetValue();
                if (datas != null)
                {
                    _service.SystemConfig.PrintMachineType = (EPrintMachineType)datas[0];
                    _service.SystemConfig.TapeDirection = (ETapeDirection)datas[1];
                    _service.SystemConfig.IsIgnoreSilkCheck = datas[2] != 0;
                    _service.SystemConfig.IsShowCornerAngle = datas[3] != 0;
                    _service.SystemConfig.IsMonitorSilkGap = datas[4] != 0;
                    //_service.SystemConfig.TapeDirection = datas[5]; 变量弃用
                    _service.SystemConfig.IsConnectStove = datas[6] != 0;
                    _service.SystemConfig.IsCheckConnectError = datas[7] != 0;
                    _service.SystemConfig.IsCWMEnable = datas[8] != 0;
                    _service.SystemConfig.IsCWMMonitorEnable = datas[9] != 0;
                    _service.SystemConfig.IsOverPrint = datas[10] != 0;
                    _service.SystemConfig.IsSingleCrystal = datas[11] != 0;
                    _service.SystemConfig.IsAOICheck = datas[12] != 0;
                    _service.SystemConfig.IsAOILift = datas[13] != 0;
                    _service.SystemConfig.IsLogCamInfo = datas[14] != 0;
                    _service.SystemConfig.IsLogPrintOffset = datas[15] != 0;
                    _service.SystemConfig.IsSaveNGImage = datas[16] != 0;
                    _service.SystemConfig.IsLogMarkDistance = datas[17] != 0;
                    _service.SystemConfig.IsContinueLayoutLocation = datas[18] != 0;
                    _service.SystemConfig.ContinueLayoutLocationNum = datas[19];
                    _service.SystemConfig.InProductTable = (TableId)datas[20];
                    _service.SystemConfig.IsWeighing = datas[21] != 0;
                    _service.SystemConfig.WeighingOffset = datas[22];
                    _service.SystemConfig.MachineId = datas[23];
                    _service.SystemConfig.IsCameraOpen = datas[24] != 0;
                    _service.SystemConfig.IsNoProductPrint = datas[25] != 0;
                    _service.SystemConfig.IsIdleOver = datas[26] != 0;
                    _service.SystemConfig.IsRunOver = datas[27] != 0;
                    _service.SystemConfig.IdleOverTime = datas[28];
                    _service.SystemConfig.RunOverTime = datas[29];
                    _service.SystemConfig.PrintType = (EPrintType)datas[30];
                    _service.SystemConfig.IsBeltClear = datas[31] != 0;
                    _service.SystemConfig.IsSmartCache = datas[32] != 0;
                    _service.SystemConfig.IsCanUnprintOut = datas[33] != 0;
                    _service.SystemConfig.IsDirectPass = datas[34] != 0;
                    _service.SystemConfig.IsDisCharge = datas[35] != 0;
                    _service.SystemConfig.IsSizeDetect = datas[36] != 0;
                    _service.SystemConfig.IsTableMissCornerDetect = datas[37] != 0;
                }
            }
        }

        public async void OnInit(IProgress<ISplashInfo> progress)
        {
            
        }

        public void OnRelease()
        {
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
                case Role.Operator:
                    EngineerAuthority = false;
                    AdminAuthority = false;
                    break;
                case Role.Engineer:
                    EngineerAuthority = true;
                    AdminAuthority = false;
                    break;
                case Role.Admin:
                case Role.SuperAdmin:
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
            //存到本地
            SqlSugarHelper.DB.Updateable<SystemConfig>(Service.SystemConfig).Where(o => o.Id == Service.SystemConfig.Id).ExecuteCommand();

            //写入PLC
            //WriteParameterToPLC();
        }

        public void WriteParameterToPLC()
        {
            var tag = new PlcTag();
            var datas = new float[tag.ElemenCount];
            datas[0] = (float)_service.SystemConfig.PrintMachineType;
            datas[1] = (float)_service.SystemConfig.TapeDirection;
            datas[2] = _service.SystemConfig.IsIgnoreSilkCheck ? 1 : 0;
            datas[3] = _service.SystemConfig.IsShowCornerAngle ? 1 : 0;
            datas[4] = _service.SystemConfig.IsMonitorSilkGap ? 1 : 0;
            //datas[5] = _service.SystemConfig.TapeDirection = datas[5]; 变量弃用
            datas[6] = _service.SystemConfig.IsConnectStove ? 1 : 0;
            datas[7] = _service.SystemConfig.IsCheckConnectError ? 1 : 0;
            datas[8] = _service.SystemConfig.IsCWMEnable ? 1 : 0;
            datas[9] = _service.SystemConfig.IsCWMMonitorEnable ? 1 : 0;
            datas[10] = _service.SystemConfig.IsOverPrint ? 1 : 0;
            datas[11] = _service.SystemConfig.IsSingleCrystal ? 1 : 0;
            datas[12] = _service.SystemConfig.IsAOICheck ? 1 : 0;
            datas[13] = _service.SystemConfig.IsAOILift ? 1 : 0;
            datas[14] = _service.SystemConfig.IsLogCamInfo ? 1 : 0;
            datas[15] = _service.SystemConfig.IsLogPrintOffset ? 1 : 0;
            datas[16] = _service.SystemConfig.IsSaveNGImage ? 1 : 0;
            datas[17] = _service.SystemConfig.IsLogMarkDistance ? 1 : 0;
            datas[18] = _service.SystemConfig.IsContinueLayoutLocation ? 1 : 0;
            datas[19] = (float)_service.SystemConfig.ContinueLayoutLocationNum;
            datas[20] = (float)_service.SystemConfig.InProductTable;
            datas[21] = _service.SystemConfig.IsWeighing ? 1 : 0;
            datas[22] = (float)_service.SystemConfig.WeighingOffset;
            datas[23] = (float)_service.SystemConfig.MachineId;
            datas[24] = _service.SystemConfig.IsCameraOpen ? 1 : 0;
            datas[25] = _service.SystemConfig.IsNoProductPrint ? 1 : 0;
            datas[26] = _service.SystemConfig.IsIdleOver ? 1 : 0;
            datas[27] = _service.SystemConfig.IsRunOver ? 1 : 0;
            datas[28] = (float)_service.SystemConfig.IdleOverTime;
            datas[29] = (float)_service.SystemConfig.RunOverTime;
            datas[30] = (float)_service.SystemConfig.PrintType;
            datas[31] = _service.SystemConfig.IsBeltClear ? 1 : 0;
            datas[32] = _service.SystemConfig.IsSmartCache ? 1 : 0;
            datas[33] = _service.SystemConfig.IsCanUnprintOut ? 1 : 0;
            datas[34] = _service.SystemConfig.IsDirectPass ? 1 : 0;
            datas[35] = _service.SystemConfig.IsDisCharge ? 1 : 0;                     
            datas[36] = _service.SystemConfig.IsSizeDetect ? 1 : 0;
            datas[37] = _service.SystemConfig.IsTableMissCornerDetect ? 1 : 0;
            _plc.Write<float>(tag.TT, datas).Check("系统设置");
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
            IPLCOperation plc = (IPLCOperation)IPlatformService.Default.GetSingleton<IPLCOperation>();
            try
            {
                if (IsArray)
                {
                    if (SelectedTypeIndex == 0)
                    {
                        var op = plc.Read<bool>(PLCLabel, ElementCount);
                        if (op.IsSuccess)
                        {
                            PLCValue = op.Content.ToJsonString();
                        }
                    }
                    else if (SelectedTypeIndex == 1)
                    {
                        var op = plc.Read<short>(PLCLabel, ElementCount);
                        if (op.IsSuccess)
                        {
                            PLCValue = op.Content.ToJsonString();
                        }
                    }
                    else if (SelectedTypeIndex == 2)
                    {
                        var op = plc.Read<int>(PLCLabel, ElementCount);
                        if (op.IsSuccess)
                        {
                            PLCValue = op.Content.ToJsonString();
                        }
                    }
                    else if (SelectedTypeIndex == 3)
                    {
                        var op = plc.Read<float>(PLCLabel, ElementCount);
                        if (op.IsSuccess)
                        {
                            PLCValue = op.Content.ToJsonString();
                        }
                    }
                    else if (SelectedTypeIndex == 4)
                    {
                        var op = plc.Read<double>(PLCLabel, ElementCount);
                        if (op.IsSuccess)
                        {
                            PLCValue = op.Content.ToJsonString();
                        }
                    }
                    else if (SelectedTypeIndex == 5)
                    {
                        var op = plc.Read<long>(PLCLabel, ElementCount);
                        if (op.IsSuccess)
                        {
                            PLCValue = op.Content.ToJsonString();
                        }
                    }
                    else if (SelectedTypeIndex == 6)
                    {
                        var op = plc.Read<string>(PLCLabel, ElementCount);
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
            IPLCOperation plc = (IPLCOperation)IPlatformService.Default.GetSingleton<IPLCOperation>();
            try
            {
                if (IsArray)
                {
                    if (SelectedTypeIndex == 0)
                    {
                        var arr = PLCValue.FromJSON<bool[]>();
                        var res = plc.Write(PLCLabel, arr);
                        IPlatformService.Default.ShowToastMessage(res.IsSuccess.ToString());
                    }
                    else if (SelectedTypeIndex == 1)
                    {
                        var arr = PLCValue.FromJSON<short[]>();
                        var res = plc.Write(PLCLabel, arr);
                        IPlatformService.Default.ShowToastMessage(res.IsSuccess.ToString());
                    }
                    else if (SelectedTypeIndex == 2)
                    {
                        var arr = PLCValue.FromJSON<int[]>();
                        var res = plc.Write(PLCLabel, arr);
                        IPlatformService.Default.ShowToastMessage(res.IsSuccess.ToString());
                    }
                    else if (SelectedTypeIndex == 3)
                    {
                        var arr = PLCValue.FromJSON<float[]>();
                        var res = plc.Write(PLCLabel, arr);
                        IPlatformService.Default.ShowToastMessage(res.IsSuccess.ToString());
                    }
                    else if (SelectedTypeIndex == 4)
                    {
                        var arr = PLCValue.FromJSON<double[]>();
                        var res = plc.Write(PLCLabel, arr);
                        IPlatformService.Default.ShowToastMessage(res.IsSuccess.ToString());
                    }
                    else if (SelectedTypeIndex == 5)
                    {
                        var arr = PLCValue.FromJSON<long[]>();
                        var res = plc.Write(PLCLabel, arr);
                        IPlatformService.Default.ShowToastMessage(res.IsSuccess.ToString());
                    }
                    else
                    {
                        var arr = PLCValue.FromJSON<string[]>();
                        var res = plc.Write(PLCLabel, arr);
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
                        var res = plc.Write(PLCLabel, arr);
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
        /// 选择图像保存路径
        /// </summary>
        [RelayCommand]
        void SelectPath()
        {
            OpenFolderDialog dialog = new OpenFolderDialog()
            {
                Multiselect = false,
                //InitialDirectory = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestImg")
            };
            if ((bool)dialog.ShowDialog())
            {
                if (string.IsNullOrWhiteSpace(dialog.FolderName))
                {
                    IPlatformService.Default.ShowToastMessage("路径不存在或不合法,请重新选择");
                    return;
                }
                Service.SystemConfig.ImagePath = dialog.FolderName;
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
                if (Directory.Exists(System.IO.Path.GetDirectoryName(path)))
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
