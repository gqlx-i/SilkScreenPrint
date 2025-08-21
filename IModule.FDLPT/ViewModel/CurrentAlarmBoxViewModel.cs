using IModule.FDLPT.Alarm;
using IModule.FDLPT.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.ViewModel
{
    public partial class CurrentAlarmBoxViewModel : ObservableRecipient
    {
        /// <summary>
        /// 清除报警
        /// </summary>
        [RelayCommand]
        public void ClearAlarm()
        {
            AlarmManager.CurAlarms.Clear();
        }
    }
}
