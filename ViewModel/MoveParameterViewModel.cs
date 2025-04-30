using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.ViewModel
{
    public partial class MoveParameterViewModel : ObservableRecipient, IHandle
    {
        [ObservableProperty]
        private MoveParameter _moveParameter;
        public EventHandler Load()
        {
            return null;
        }

        public EventHandler Unload()
        {
            return null;
        }

        public MoveParameterViewModel()
        {
            MoveParameter = SqlSugarHelper.DB.Queryable<MoveParameter>().Single() ?? new MoveParameter();
        }
        /// <summary>
        /// 保存参数
        /// </summary>
        [RelayCommand]
        public void SaveParam()
        {
            SqlSugarHelper.DB.Storageable<MoveParameter>(MoveParameter).ExecuteCommand();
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
