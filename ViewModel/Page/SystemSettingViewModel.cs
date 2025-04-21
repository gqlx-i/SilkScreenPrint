using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.View;
using IModule.FDLPT.Vision;
using Master.Core;
using Master.Core.Module;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.ViewModel.Page
{
    public partial class SystemSettingViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private SystemConfig _systemConfig = GlobalService.SystemConfig;

        [ObservableProperty]
        private string _pLCLabel;
        [ObservableProperty]
        private object _pLCValue;
        public SystemSettingViewModel()
        {
            Init();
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
        }
        #endregion

        #region 相机内参导入
        /// <summary>
        /// 相机内参导入
        /// </summary>
        [RelayCommand]
        void ImportCameraParam()
        {

            if (GlobalService.MainTaskRunStatus == RunStatus.Run)
            {
                IPlatformService.Default.ShowAlertMessage("请先暂停软件", AlertMessageType.Warn);
                return;
            }
            HelperWindowModel.GetInstance().Show<ImportCameraParamView>();
        }
        #endregion

        /// <summary>
        /// 模块初始化
        /// </summary>
        public void Init()
        {
          IPlatformService.Default.OnLogionChanged += LoginInfoChanged;
        }

        /// <summary>
        /// 保存通讯配置命令
        /// </summary>
        [RelayCommand]
        async Task Save()
        {
            SqlSugarHelper.DB.Updateable<SystemConfig>(SystemConfig).Where(o => o.Id == SystemConfig.Id).ExecuteCommand();
        }



        /// <summary>
        /// 刷新通讯配置命令
        /// </summary>
        [RelayCommand]
        void Refresh()
        {
            
        }
        /// <summary>
        /// PLC测试-读取标签命令
        /// </summary>
        [RelayCommand]
        async Task PLCReadSymbolVal(string item)
        {

            try
            {
                
            }
            catch (System.Exception ex)
            {

                IPlatformService.Default.ShowToastMessage("读取异常");
                LogManager.GetInstance().Log(ELogType.Error, $"读取PLC标签{item}失败\n{ex}");
            }
        }

        /// <summary>
        /// PLC测试-写入标签命令
        /// </summary>
        [RelayCommand]
        async Task PLCWriteSymbolVal(string item)
        {

            try
            {
                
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
