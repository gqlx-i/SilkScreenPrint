using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Instrument;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using IModule.FDLPT.View;
using Master.Core;
using Master.Core.Module;
using Microsoft.Win32;
using System.IO;
using System.Threading.Tasks;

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
            IPlatformService.Default.ModuleActionsRegister(3, OnModuleSwitched, null, null);
            IPlatformService.Default.OnLogionChanged += LoginInfoChanged;
        }

        public async void OnModuleSwitched(bool isSwitch)
        {
            if (isSwitch)
            {
                await RefreshAsync();
            }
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
        public async Task RefreshAsync()
        {
            try
            {
                string[] labels = [
                Common.PLCLabel.System_Issue_AllowOutUnPrint,
                Common.PLCLabel.System_Issue_OverprintMode,
                Common.PLCLabel.System_Issue_InkReturnBeforePrint,
                Common.PLCLabel.System_Issue_SqueegeeAdvanceAction,
                Common.PLCLabel.System_Issue_NoPrintMode,
                Common.PLCLabel.System_Issue_ScreenDetectIgnore,
                Common.PLCLabel.System_Issue_AutoPaperRoll,
                Common.PLCLabel.System_Issue_TopLightEnable,
                Common.PLCLabel.System_Issue_CameraOn,
                Common.PLCLabel.System_Issue_BeltClean,
                Common.PLCLabel.System_Issue_Chiller,
                Common.PLCLabel.System_Issue_Direct,
                Common.PLCLabel.System_Issue_DifferentExposureTimeDelay,
                Common.PLCLabel.System_Issue_AOI
                ];

                List<Task<OperateResult<bool>>> tasks = [];
                for (int i = 0; i < labels.Length; i++)
                {
                    tasks.Add(_plc.ReadAsync<bool>(labels[i]));
                }
                await Task.WhenAll(tasks);
                Service.SystemConfig.IsCanUnprintOut = tasks[0].Result.Content;
                Service.SystemConfig.IsOverPrint = tasks[1].Result.Content;
                Service.SystemConfig.PrintType = tasks[2].Result.Content ? EPrintType.InkBeforePrint : EPrintType.PrintBeforeInk;
                Service.SystemConfig.IsScraperInkBladePreAction = tasks[3].Result.Content;
                Service.SystemConfig.IsNoProductPrint = tasks[4].Result.Content;
                Service.SystemConfig.IsIgnoreSilkCheck = tasks[5].Result.Content;
                Service.SystemConfig.IsAutoRollPaper = tasks[6].Result.Content;
                Service.SystemConfig.IsTopLightOpen = tasks[7].Result.Content;
                Service.SystemConfig.IsCameraOpen = tasks[8].Result.Content;
                Service.SystemConfig.IsBeltClear = tasks[9].Result.Content;
                Service.SystemConfig.IsCWMEnable = tasks[10].Result.Content;
                Service.SystemConfig.IsDirectPass = tasks[11].Result.Content;
                Service.SystemConfig.IsDifferentExposureTimeDelay = tasks[12].Result.Content;
                Service.SystemConfig.IsAOICheck = tasks[13].Result.Content;

                SqlSugarHelper.DB.Storageable(_service.SystemConfig).ExecuteCommand();
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().LogError($"读取配置失败\n{ex.Message}");
            }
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
            WriteParameterToPLC();
        }

        public async void WriteParameterToPLC()
        {
            string[] labels = [
                Common.PLCLabel.System_Issue_AllowOutUnPrint,
                Common.PLCLabel.System_Issue_OverprintMode,
                Common.PLCLabel.System_Issue_InkReturnBeforePrint,
                Common.PLCLabel.System_Issue_SqueegeeAdvanceAction,
                Common.PLCLabel.System_Issue_NoPrintMode,
                Common.PLCLabel.System_Issue_ScreenDetectIgnore,
                Common.PLCLabel.System_Issue_AutoPaperRoll,
                Common.PLCLabel.System_Issue_TopLightEnable,
                Common.PLCLabel.System_Issue_CameraOn,
                Common.PLCLabel.System_Issue_BeltClean,
                Common.PLCLabel.System_Issue_Chiller,
                Common.PLCLabel.System_Issue_Direct,
                Common.PLCLabel.System_Issue_DifferentExposureTimeDelay,
                Common.PLCLabel.System_Issue_AOI
                ];
            bool[] datas = [
                Service.SystemConfig.IsCanUnprintOut,
                Service.SystemConfig.IsOverPrint,
                Service.SystemConfig.PrintType == EPrintType.PrintBeforeInk ? false : true,
                Service.SystemConfig.IsScraperInkBladePreAction,
                Service.SystemConfig.IsNoProductPrint,
                Service.SystemConfig.IsIgnoreSilkCheck,
                Service.SystemConfig.IsAutoRollPaper,
                Service.SystemConfig.IsTopLightOpen,
                Service.SystemConfig.IsCameraOpen,
                Service.SystemConfig.IsBeltClear,
                Service.SystemConfig.IsCWMEnable,
                Service.SystemConfig.IsDirectPass,
                Service.SystemConfig.IsDifferentExposureTimeDelay,
                Service.SystemConfig.IsAOICheck
                ];

            List<Task<OperateResult>> tasks = [];
            for (int i = 0; i < labels.Length; i++)
            {
                tasks.Add(_plc.WriteAsync<bool>(labels[i], datas[i]));
            }
            await Task.WhenAll(tasks);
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
