using IModule.FDLPT.Alarm;
using IModule.FDLPT.Model;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.ViewModel.StatusBar
{
    public partial class StatusBarViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private List<LabelData<bool>> _machineStatusList = new List<LabelData<bool>>();
        [ObservableProperty]
        private string _machineInfo = string.Empty;

        public StatusBarViewModel()
        {
            if (!WeakReferenceMessenger.Default.IsRegistered<LabelData<bool>, string>(this, "MachineStatusChanged"))
            {
                WeakReferenceMessenger.Default.Register<LabelData<bool>, string>(this, "MachineStatusChanged", OnMachineStatusChanged);
            }
            if (!WeakReferenceMessenger.Default.IsRegistered<LabelData<bool>, string>(this, "MachineStatusChanged"))
            {
                WeakReferenceMessenger.Default.Register<LabelData<bool>, string>(this, "MachineStatusChanged", OnMachineStatusChanged);
            }
            if (!WeakReferenceMessenger.Default.IsRegistered<string, string>(this, "MachineInfoChanged"))
            {
                WeakReferenceMessenger.Default.Register<string, string>(this, "MachineInfoChanged", OnMachineInfoChanged);
            }
        }

        public void OnMachineStatusChanged(object obj, LabelData<bool> info)
        {
            var machine = MachineStatusList.FirstOrDefault(o => o.Label == info.Label);
            if (machine == null)
            {
                MachineStatusList.Add(info);
            }
            else
            {
                machine.Data = info.Data;
            }
        }
        public void OnMachineInfoChanged(object obj, string info)
        {
            
        }

        [RelayCommand]
        public void Clear()
        {
            
        }
    }
}
