using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace IModule.FDLPT.ViewModel
{
    public partial class PrintParameterViewModel : ObservableRecipient, ILoad
    {
        [ObservableProperty]
        private PrintParamSet _printParamSet;
        private GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();
        private IPLCOperation _plc = IPlatformService.Default.GetSingleton<IPLCOperation>();

        public PrintParameterViewModel()
        {
            PrintParamSet = _service.PrintParamSet;
        }

        #region Command Binding
        /// <summary>
        /// 补偿对象改变
        /// </summary>
        /// <param name="param">值:(0-4) 4为印刷头</param>
        [RelayCommand]
        public void OffsetObjSelectChanged(object param)
        {
            if (param is int mode)
            {
                PrintParamSet.SelectedPrintOffset = PrintParamSet.PrintOffsetList.FirstOrDefault(o => o.Mode == mode)!;
            }
        }
        /// <summary>
        /// 单次印刷
        /// </summary>
        [RelayCommand]
        public void PrintOnce()
        {
            _plc.Write<bool>(PLCLabel.Print_Issue_SinglePrint, true).Check("单次印刷");
        }
        /// <summary>
        /// 单次刮
        /// </summary>
        [RelayCommand]
        public void ScrapingOnce()
        {
            _plc.Write<bool>(PLCLabel.Print_Issue_SingleSqueegee, true).Check("单次刮");
        }
        /// <summary>
        /// 墨力提升
        /// </summary>
        [RelayCommand]
        public void CompressionCalib()
        {
            _plc.Write<bool>(PLCLabel.Print_Issue_SqueegeeCompressionCalib, true).Check("刮刀压缩量标定");
        }
        /// <summary>
        /// 单次回墨
        /// </summary>
        [RelayCommand]
        public void InkReturnOnce()
        {
            _plc.Write<bool>(PLCLabel.Print_Issue_SingleInkReturn, true).Check("单次回墨");
        }
        /// <summary>
        /// 从PLC中读取参数
        /// </summary>
        [RelayCommand]
        public async Task ReadParamFromPLC()
        {
            await ((CIP)_plc).ReadStructAsync<PrintParamSet>(PLCLabel.Print_Param_Struct, PrintParamSet);
            //压缩量
            var op = await _plc.ReadAsync<float>(PLCLabel.Print_Status_SqueegeeCompression);
            PrintParamSet.ScraperCylinderCompression = op.Content;
            //偏移
           
            //保存参数
            SqlSugarHelper.DB.Storageable<PrintParamSet>(PrintParamSet).ExecuteCommand();
        }
        /// <summary>
        /// 写入参数到PLC
        /// </summary>
        [RelayCommand]
        public async void WriteParamToPLC()
        {
            //压缩量(只读)

            //偏移

            SqlSugarHelper.DB.Storageable<PrintParamSet>(PrintParamSet).ExecuteCommand();
            
            //写入到PLC
            await ((CIP)_plc).WriteStructAsync<PrintParamSet>(PLCLabel.Print_Param_Struct, PrintParamSet);
        }
        /// <summary>
        /// 关闭窗口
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


        #endregion
    }
}
