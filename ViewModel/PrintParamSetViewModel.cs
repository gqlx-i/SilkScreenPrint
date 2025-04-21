using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.ViewModel
{
    public partial class PrintParamSetViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private PrintParamSet _printParamSet; 
        public PrintParamSetViewModel()
        {
            PrintParamSet = GlobalService.PrintParamSet;
        }

        /// <summary>
        /// 保存参数
        /// </summary>
        [RelayCommand]
        public void SaveParam()
        {
            SqlSugarHelper.DB.Updateable<PrintParamSet>(GlobalService.PrintParamSet).ExecuteCommand();
        }

        /// <summary>
        /// 退出
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }
    }
}
