using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using IModule.FDLPT.Vision;
using Master.Core.Module;
using Opc.Ua;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.ViewModel
{
    public partial class TestViewModel : ObservableRecipient, ILoad
    {
        [ObservableProperty]
        private Dictionary<string, List<PlcTag>> _data;




        [RelayCommand]
        public void fun()
        {
            //Data = IPlatformService.Default.GetSingleton<IPLCOperation>().PLCHashTable;
        }
        [RelayCommand]
        public void Exit()
        {
            //IPlatformService.Default.GetSingleton<IPLCOperation>().Unsubscribe("test111");
            HelperWindowModel.GetInstance().HideWindow();
        }

        public void PreLoad()
        {
            //SubscribeModel model = new SubscribeModel("test111", "ns=3;i=1008");
            //IPlatformService.Default.GetSingleton<IPLCOperation>().Subscribe(model);
            //IPlatformService.Default.GetSingleton<IPLCOperation>().ValueChanged += ValueChanged;
        }

        private void ValueChanged(string name, object value, DateTime timestamp, Opc.Ua.StatusCode status)
        {
            if (name == "test111")
            {
                Debug.WriteLine("test111-value:" + ((double)value));
            }
        }


    }
}
