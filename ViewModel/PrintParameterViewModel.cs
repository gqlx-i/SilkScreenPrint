using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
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
        private PrintParamSet selectedPrintParamSet;

        [ObservableProperty]
        private List<PrintParamSet> _printParamSetList;
        [ObservableProperty]
        private int _selectedIndex;

        /// <summary>
        /// 选中印刷头改变时触发
        /// </summary>
        /// <param name="value"></param>
        partial void OnSelectedIndexChanged(int value)
        {
            if (value >= 0)
            {
                selectedPrintParamSet = PrintParamSetList[value];
            }
            else
            {
                {
                    MessageBox.Show("!!!!!");
                }
            }
        }

        public PrintParameterViewModel()
        {
            PrintParamSetList = GlobalService.PrintParamSetList;
            selectedPrintParamSet = PrintParamSetList[0];
        }

        #region Command Binding
        /// <summary>
        /// 补偿对象改变
        /// </summary>
        /// <param name="param">值:(0-6) 6为印刷头</param>
        [RelayCommand]
        public void OffsetObjSelectChanged(object param)
        {
            if (param is int mode)
            {
                selectedPrintParamSet.SelectedPrintOffset = selectedPrintParamSet.PrintOffsetList.FirstOrDefault(o => o.Mode == mode)!;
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
        /// 退出窗口
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            
        }
        #endregion
    }
}
