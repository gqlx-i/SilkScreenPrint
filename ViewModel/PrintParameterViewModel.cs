using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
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

        }
        /// <summary>
        /// 单次刮
        /// </summary>
        [RelayCommand]
        public void ScrapingOnce()
        {

        }
        /// <summary>
        /// 墨力提升
        /// </summary>
        [RelayCommand]
        public void ImproveInkPower()
        {

        }
        /// <summary>
        /// 单次回墨
        /// </summary>
        [RelayCommand]
        public void InkReturnOnce()
        {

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
