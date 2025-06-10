using IModule.FDLPT.Common;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.ViewModel.Ribbon
{
    public partial class RibbonViewModel : ObservableRecipient
    {
        [RelayCommand]
        public void Start()
        {
            IPlatformService.Default.GetSingleton<ProcessController>().Start();
        }
        [RelayCommand]
        public void Pause()
        {
            IPlatformService.Default.GetSingleton<ProcessController>().Pause();
        }
        [RelayCommand]
        public void Stop()
        {
            IPlatformService.Default.GetSingleton<ProcessController>().Stop();
        }
    }
}
