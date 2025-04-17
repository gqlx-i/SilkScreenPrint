using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.ViewModel
{
    public partial class MachineInfoViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private int _inProductNumber;
        [ObservableProperty]
        private int _outProductNumber;
        [ObservableProperty]
        private TimeSpan _cTTime;
        [ObservableProperty]
        private TimeSpan _runningTime;
        [ObservableProperty]
        private int _unPrintProductNum;
        [ObservableProperty]
        private int _printedProductNum;
        [ObservableProperty]
        private TimeSpan _printTime;
        [ObservableProperty]
        private TimeSpan _bootTime;
        [ObservableProperty]
        private TimeSpan _turntableInProductTime;
        [ObservableProperty]
        private TimeSpan _turntableOutProductTime;
        [ObservableProperty]
        private TimeSpan _turntableActionTime;
        [ObservableProperty]
        private TimeSpan _cameraReverseTime;
    }
}
