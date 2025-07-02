using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace IModule.FDLPT.ViewModel
{
    public partial class PrintParamSetViewModel : ObservableRecipient, ILoad
    {
        [ObservableProperty]
        private PrintParamSet _printParamSet; 
        private GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();
        private IPLCOperation _plc = IPlatformService.Default.GetSingleton<IPLCOperation>();
        public PrintParamSetViewModel()
        {
            PrintParamSet = _service.PrintParamSet;
        }

        /// <summary>
        /// 从PLC中读取参数
        /// </summary>
        public async void ReadParamFromPLC()
        {
            await ((CIP)_plc).ReadStructAsync<PrintParamSet>(PLCLabel.Print_Param_Struct, PrintParamSet);

            //压缩量
            //偏移

            //保存参数
            SqlSugarHelper.DB.Storageable<PrintParamSet>(PrintParamSet).ExecuteCommand();
        }

        /// <summary>
        /// 保存参数
        /// </summary>
        [RelayCommand]
        public async void SaveParam()
        {
            //压缩量
            //偏移

            SqlSugarHelper.DB.Storageable<PrintParamSet>(PrintParamSet).ExecuteCommand();

            //写入到PLC
            await ((CIP)_plc).WriteStructAsync<PrintParamSet>(PLCLabel.Print_Param_Struct, PrintParamSet);
        }

        /// <summary>
        /// 退出
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }

        public void PreLoad()
        {
            ReadParamFromPLC();
        }
    }
}
