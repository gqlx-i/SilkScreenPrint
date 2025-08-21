using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using Timer = System.Timers.Timer;

namespace IModule.FDLPT.ViewModel
{
    public partial class MachineInfoViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private TurntableStatus _turntableStatus;

        [ObservableProperty]
        private double _inProductNumber;
        [ObservableProperty]
        private double _outProductNumber;
        [ObservableProperty]
        private double _cTTime;
        [ObservableProperty]
        private double _runningTime;
        [ObservableProperty]
        private double _unPrintProductNum;
        [ObservableProperty]
        private double _printedProductNum;
        [ObservableProperty]
        private double _printTime;
        [ObservableProperty]
        private double _bootTime;
        [ObservableProperty]
        private double _turntableInProductTime;
        [ObservableProperty]
        private double _turntableOutProductTime;
        [ObservableProperty]
        private double _turntableActionTime;
        [ObservableProperty]
        private double _cameraReverseTime;

        private IPLCOperation _plc;
        Timer _timer;

        public MachineInfoViewModel()
        {
            _plc = IPlatformService.Default.GetSingleton<IPLCOperation>();
        }

        public void Load()
        {
            //TurntableStatus = CommonData.TurntableStatus;
        }

        public void Unload()
        {

        }

        [RelayCommand]
        public async Task TimeReset()
        {
            (await _plc.WriteAsync<bool>(PLCLabel.System_Issue_StatisticsClear, true)).Check("清零");
        }
    }
}
