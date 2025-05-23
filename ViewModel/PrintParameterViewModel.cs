using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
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
    public partial class PrintParameterViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private PrintParamSet _printParamSet;
        private GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();
        private IPLC _plc = IPlatformService.Default.GetSingleton<IPLC>();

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
            var tag = _plc.GetTagInfoByGroup("Operation").FirstOrDefault();
            _plc.Write<bool>(tag.Members[8].TT, true).Check();
        }
        /// <summary>
        /// 单次刮
        /// </summary>
        [RelayCommand]
        public void ScrapingOnce()
        {
            var tag = _plc.GetTagInfoByGroup("Operation").FirstOrDefault();
            _plc.Write<bool>(tag.Members[9].TT, true).Check();
        }
        /// <summary>
        /// 墨力提升
        /// </summary>
        [RelayCommand]
        public void ImproveInkPower()
        {
            var tag = _plc.GetTagInfoByGroup("Operation").FirstOrDefault();
            _plc.Write<bool>(tag.Members[10].TT, true).Check();
        }
        /// <summary>
        /// 单次回墨
        /// </summary>
        [RelayCommand]
        public void InkReturnOnce()
        {
            var tag = _plc.GetTagInfoByGroup("Operation").FirstOrDefault();
            _plc.Write<bool>(tag.Members[11].TT, true).Check();
        }
        /// <summary>
        /// 从PLC中读取参数
        /// </summary>
        [RelayCommand]
        public void ReadParamFromPLC()
        {

        }
        /// <summary>
        /// 写入参数到PLC
        /// </summary>
        [RelayCommand]
        public void WriteParamToPLC()
        {

        }
        /// <summary>
        /// 关闭窗口
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }
        #endregion
    }
}
