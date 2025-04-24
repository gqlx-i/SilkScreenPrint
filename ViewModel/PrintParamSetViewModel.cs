using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using Master.Core.Module;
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
        private GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();
        public PrintParamSetViewModel()
        {
            PrintParamSet = _service.PrintParamSet;
        }

        /// <summary>
        /// 保存参数
        /// </summary>
        [RelayCommand]
        public void SaveParam()
        {
            SqlSugarHelper.DB.Updateable<PrintParamSet>(_service.PrintParamSet).ExecuteCommand();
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
