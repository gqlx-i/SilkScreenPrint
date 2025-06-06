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
    public partial class TestViewModel : ObservableRecipient, IHandle
    {
        [ObservableProperty]
        private Dictionary<string, List<PlcTag>> _data;




        [RelayCommand]
        public void fun()
        {
            Data = IPlatformService.Default.GetSingleton<IPLC>().PLCHashTable;
        }
        [RelayCommand]
        public void Exit()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }

        public void Load()
        {
            SubscribeModel model = new SubscribeModel("test111", "ns=3;i=1008");
            ((OPC)IPlatformService.Default.GetSingleton<IPLC>()).Subscribe(model);
            ((OPC)IPlatformService.Default.GetSingleton<IPLC>()).ValueChanged += ValueChanged;
        }

        private void ValueChanged(string name, object value, DateTime timestamp, Opc.Ua.StatusCode status)
        {
            if (name == "test111")
            {
                Debug.WriteLine("test111-value:" + ((double)value));
            }
        }

        public void Unload()
        {
            ((OPC)IPlatformService.Default.GetSingleton<IPLC>()).Unsubscribe("test111");
        }
    }
}
