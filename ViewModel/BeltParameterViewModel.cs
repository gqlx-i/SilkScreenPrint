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
    public partial class BeltParameterViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private BeltParameter _beltParameter;

        public BeltParameterViewModel()
        {
            BeltParameter = SqlSugarHelper.DB.Queryable<BeltParameter>().Single() ?? new BeltParameter();
        }

        /// <summary>
        /// 保存参数
        /// </summary>
        [RelayCommand]
        public void SaveParam()
        {
            SqlSugarHelper.DB.Storageable<BeltParameter>(BeltParameter).ExecuteCommand();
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
