using HarfBuzzSharp;
using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using IModule.FDLPT.View;
using Master.Core;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.ViewModel.QuickAccessToolBar
{
    public partial class QuickAccessToolBarViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private DateTime _now;

        [RelayCommand]
        public void OpenBaseDirectory()
        {
            // 方法1：使用 ProcessStartInfo 设置参数
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = AppDomain.CurrentDomain.BaseDirectory,
                UseShellExecute = true
            };
            Process.Start(startInfo);
        }

        [RelayCommand]
        public void OpenLogWindow()
        {
            HelperWindowModel.GetInstance().Show<LogView>();
        }

        [RelayCommand]
        public void OpenAlarmWindow()
        {
            HelperWindowModel.GetInstance().Show<AlarmView>();
        }

        [ObservableProperty]
        private object value;
        [ObservableProperty]
        private bool read;
        [ObservableProperty]
        private int index = 0;
        bool val = false;
        [RelayCommand]
        private async void Test()
        {
            try
            {

                if (!Read)
                {
                    OperateResult res = new OperateResult();
                    if (Index == 0)
                    {
                        string tag = "application.GVL10.a";
                        val = !val;
                        res = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).Write(tag, val);
                    }
                    else if (Index == 1)
                    {
                        string tag = "application.GVL10.b";
                        res = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).Write(tag, (short)Random.Shared.Next());
                    }
                    else if (Index == 2)
                    {
                        string tag = "application.GVL10.c";
                        res = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).Write(tag, (float)Random.Shared.NextDouble());
                    }
                    else if (Index == 3)
                    {
                        string tag = "application.GVL10.d";
                        res = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).Write(tag, Random.Shared.Next().ToString());
                    }
                    else if (Index == 4)
                    {
                        string tag = "application.GVL10.e";
                        bool[] array = new bool[20];
                        for (int i = 0; i < 20; i++)
                        {
                            val = !val;
                            array[i] = val; 
                        }
                        res = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).WriteTagArray(tag, array);
                    }
                    else if (Index == 5)
                    {
                        string tag = "application.GVL10.d1";
                        res = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).Write(tag, "123123123123123123");
                    }
                    else if (Index == 6)
                    {
                        string tag = "application.GVL10.f";
                        res = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).WriteString(tag, "是的", codingName:EncodingName.GB2312);
                    }
                    else if (Index == 7)
                    {
                        string tag = "application.GVL10._long";
                        res = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).Write(tag, (long)Random.Shared.Next());
                    }
                    else if (Index == 8)
                    {
                        string tag = "application.GVL10._double";
                        res = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).Write(tag, Random.Shared.NextDouble());
                    }
                    else if (Index == 9)
                    {
                        string tag = "application.GVL10._int";
                        res = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).Write(tag, Random.Shared.Next());
                    }
                    else if (Index == 10)
                    {
                        string tag = "application.GVL10._string1";
                        string[] array = new string[20] { "1", "2", "3", "3", "2", "1", "1", "2", "3", "3", "2", "1", "1", "2", "3", "3", "2", "1", "1", "2"};
                        res = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).WriteStringArray(tag, array);
                    }
                    else if (Index == 11)
                    {
                        string tag = "application.GVL10._int1";
                        int[] array = new int[20];
                        for (int i = 0; i < 20; i++)
                        {
                            array[i] = Random.Shared.Next();
                        }
                        res = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).WriteTagArray(tag, array);
                    }

                    if (res.IsSuccess)
                    {
                        //Value = xx;
                    }
                    else
                    {
                        IPlatformService.Default.ShowAlertMessage(res.Message, Master.Core.AlertMessageType.Error);
                    }
                }
                else
                {
                    if (Index == 0)
                    {
                        string tag = "application.GVL10.a";
                        var res = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).Read<bool>(tag);
                        if (res.IsSuccess)
                        {
                            Value = res.Content;
                        }
                        else
                        {
                            IPlatformService.Default.ShowAlertMessage(res.Message, Master.Core.AlertMessageType.Error);
                        }
                    }
                    else if (Index == 1)
                    {
                        string tag = "application.GVL10.b";
                        var res = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).Read<short>(tag);
                        if (res.IsSuccess)
                        {
                            Value = res.Content;
                        }
                        else
                        {
                            IPlatformService.Default.ShowAlertMessage(res.Message, Master.Core.AlertMessageType.Error);
                        }
                    }
                    else if (Index == 2)
                    {
                        string tag = "application.GVL10.c";
                        var res = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).Read<float>(tag);
                        if (res.IsSuccess)
                        {
                            Value = res.Content;
                        }
                        else
                        {
                            IPlatformService.Default.ShowAlertMessage(res.Message, Master.Core.AlertMessageType.Error);
                        }
                    }
                    else if (Index == 3)
                    {
                        string tag = "application.GVL10.d";
                        var res = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).Read<string>(tag);
                        if (res.IsSuccess)
                        {
                            Value = res.Content;
                        }
                        else
                        {
                            IPlatformService.Default.ShowAlertMessage(res.Message, Master.Core.AlertMessageType.Error);
                        }
                    }
                    else if (Index == 4)
                    {
                        string tag = "application.GVL10.e";
                        var res = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).ReadTagArray<bool>(tag, 20);
                        if (res.IsSuccess)
                        {
                            Value = res.Content;
                        }
                        else
                        {
                            IPlatformService.Default.ShowAlertMessage(res.Message, Master.Core.AlertMessageType.Error);
                        }
                    }
                    else if (Index == 5)
                    {
                        string tag = "application.GVL10.d1";
                        var res = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).Read<string>(tag);
                        if (res.IsSuccess)
                        {
                            Value = res.Content;
                        }
                        else
                        {
                            IPlatformService.Default.ShowAlertMessage(res.Message, Master.Core.AlertMessageType.Error);
                        }
                    }
                    else if (Index == 6)
                    {
                        string tag = "application.GVL10.f";
                        var res = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).ReadString(tag, codingName:EncodingName.UTF8);
                        if (res.IsSuccess)
                        {
                            Value = res.Content;
                        }
                        else
                        {
                            IPlatformService.Default.ShowAlertMessage(res.Message, Master.Core.AlertMessageType.Error);
                        }
                    }
                    else if (Index == 7)
                    {
                        string tag = "application.GVL10._long";
                        var res = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).Read<long>(tag);
                        if (res.IsSuccess)
                        {
                            Value = res.Content;
                        }
                        else
                        {
                            IPlatformService.Default.ShowAlertMessage(res.Message, Master.Core.AlertMessageType.Error);
                        }
                    }
                    else if (Index == 8)
                    {
                        string tag = "application.GVL10._double";
                        var res = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).Read<double>(tag);
                        if (res.IsSuccess)
                        {
                            Value = res.Content;
                        }
                        else
                        {
                            IPlatformService.Default.ShowAlertMessage(res.Message, Master.Core.AlertMessageType.Error);
                        }
                    }
                    else if (Index == 9)
                    {
                        string tag = "application.GVL10._int";
                        var res = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).Read<int>(tag);
                        if (res.IsSuccess)
                        {
                            Value = res.Content;
                        }
                        else
                        {
                            IPlatformService.Default.ShowAlertMessage(res.Message, Master.Core.AlertMessageType.Error);
                        }
                    }
                    else if (Index == 10)
                    {
                        string tag = "application.GVL10._string1";
                        var res = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).ReadStringArray(tag, 20);
                        if (res.IsSuccess)
                        {
                            Value = res.Content;
                        }
                        else
                        {
                            IPlatformService.Default.ShowAlertMessage(res.Message, Master.Core.AlertMessageType.Error);
                        }
                    }
                    else if (Index == 11)
                    {
                        string tag = "application.GVL10._int1";
                        var res = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).ReadTagArray<int>(tag, 20);
                        if (res.IsSuccess)
                        {
                            Value = res.Content;
                        }
                        else
                        {
                            IPlatformService.Default.ShowAlertMessage(res.Message, Master.Core.AlertMessageType.Error);
                        }
                    }

                }
                //HWindow.AttachBackgroundToWindow(new HImage(@"C:\Users\Lenovo\Downloads\modified_image_corrected.png"));

                //HelperWindowModel.GetInstance().Show<FindCameraView>();
            }
            catch (Exception ex)
            {

            }
        }
    }
}
