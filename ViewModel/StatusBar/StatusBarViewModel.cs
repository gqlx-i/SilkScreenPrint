using IModule.FDLPT.Alarm;
using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace IModule.FDLPT.ViewModel.StatusBar
{
    public partial class StatusBarViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private List<LabelData<bool>> _machineStatusList = new List<LabelData<bool>>();
        [ObservableProperty]
        private string _info = string.Empty;

        private static readonly object _locker = new object();

        public StatusBarViewModel()
        {
            if (!WeakReferenceMessenger.Default.IsRegistered<LabelData<bool>, string>(this, "MachineStatusChanged"))
            {
                WeakReferenceMessenger.Default.Register<LabelData<bool>, string>(this, "MachineStatusChanged", OnMachineStatusChanged);
            }
            if (!WeakReferenceMessenger.Default.IsRegistered<string, string>(this, "InfoChanged"))
            {
                WeakReferenceMessenger.Default.Register<string, string>(this, "InfoChanged", OnInfoChanged);
            }
        }

        public void OnMachineStatusChanged(object obj, LabelData<bool> info)
        {
            lock (_locker)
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
                OnPropertyChanged(nameof(MachineStatusList));
            };
        }
        public void OnInfoChanged(object obj, string info)
        {
            Info = "相机".Build(info, "中");
        }

        [RelayCommand]
        public void Clear()
        {
            Info = "";
        }
    }
}
