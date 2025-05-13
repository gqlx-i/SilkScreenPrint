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

        [RelayCommand]
        private async void Test()
        {
            //var x = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).ReadStruct("application__GVL10__STTest");
            //double[] y = ((LabelData<double[]>)x.Content[3]).Data;
            HelperWindowModel.GetInstance().Show<BenchmarkTeachingView>("ass", ECustomWindowSize.L);
        }
    }
}
