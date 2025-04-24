using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using IModule.FDLPT.View;
using IModule.FDLPT.Vision;
using Master.Core;
using Master.Core.Module;
using Microsoft.Extensions.Logging;
using Opc.Ua;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace IModule.FDLPT.ViewModel.Page
{
    public partial class SystemSettingViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();
        [ObservableProperty]
        private int _selectedIndex = 0;

        [ObservableProperty]
        private string _pLCLabel;
        [ObservableProperty]
        private object _pLCValue;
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
            if (SelectedIndex == 0)
            {
                var op = await Service.PLC.ConnectServer();
                if (!op.IsSuccess)
                {
                    res = false;
                    IPlatformService.Default.ShowToastMessage(op.Message);
                }
            }
            else if (SelectedIndex == 1)
            {
                try
                {
                    await Task.Run(() =>
                    {
                        using (SerialPort serialPort = new SerialPort())
                        {
                            // 配置串口参数
                            serialPort.PortName = $"COM{Service.SystemConfig.CWMSerialPort}";
                            serialPort.BaudRate = (int)Service.SystemConfig.CWMBaudRate; 
                            serialPort.DataBits = (int)Service.SystemConfig.CWMDataBits;
                            serialPort.StopBits = Service.SystemConfig.CWMStopBits;
                            serialPort.Parity = Service.SystemConfig.CWMParity;

                            // 尝试打开串口
                            if (!serialPort.IsOpen)
                            {
                                serialPort.Open();
                            }

                            // 发送测试命令
                            byte[] testCommand = new byte[] { /* 你的测试命令 */ };
                            serialPort.Write(testCommand, 0, testCommand.Length);

                            // 等待响应
                            Thread.Sleep(100);

                            if (serialPort.BytesToRead > 0)
                            {
                                byte[] response = new byte[serialPort.BytesToRead];
                                serialPort.Read(response, 0, response.Length);

                                // 验证响应
                                //bool isValid = ValidateChillerResponse(response);
                                //IsConnected = isValid;

                                //if (isValid)
                                //{
                                //    LogManager.GetInstance().Log(ELogType.Info, "冷水机连接成功");
                                //}
                                //else
                                //{
                                //    LogManager.GetInstance().Log(ELogType.Error, "冷水机响应无效");
                                //}
                            }
                            else
                            {
                                res = false;
                                LogManager.GetInstance().Log(ELogType.Error, "冷水机无响应");
                            }
                        }
                    });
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

            }
        }

        /// <summary>
        /// 刷新通讯配置命令
        /// </summary>
        [RelayCommand]
        public void Refresh()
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
