using IModule.FDLPT.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.ViewModel
{
    public partial class WeightingViewModel : ObservableRecipient, IHandle
    {
        public void Load()
        {
            //throw new NotImplementedException();
        }

        public void Unload()
        {
            //throw new NotImplementedException();
        }

        /// <summary>
        /// 关闭窗口
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }
    }
}
