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
        private IPLCOperation _plc;
        Timer _timer;

        public MachineInfoViewModel()
        {
            _plc = IPlatformService.Default.GetSingleton<IPLCOperation>();
            _timer = new Timer();
            _timer.Elapsed += _timer_Elapsed;
            _timer.Interval = CommonInfo.RefreshInterval;
        }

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

        public void Load()
        {
            _timer.Start();
        }

        private void _timer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            //刷新参数
            try
            {
                var tag = new PlcTag();
                float[] datas = _plc.Read<float>(tag.TT, 10).GetValue();
                if (datas == null)
                {
                    return;
                }
                InProductNumber = datas[17];
                OutProductNumber = datas[18];
                CTTime = datas[19];
                RunningTime = datas[20];
                UnPrintProductNum = datas[21];
                PrintedProductNum = datas[22];
                PrintTime = datas[23];
                BootTime = datas[24];
                TurntableInProductTime = datas[25];
                TurntableOutProductTime = datas[26];
                TurntableActionTime = datas[27];

                //CameraReverseTime = datas[28];
                CameraReverseTime = 0;
            }
            catch (Exception ex)
            {
                IPlatformService.Default.ShowToastMessage(ex.Message);
            }
        }

        public void Unload()
        {
            _timer.Stop();
        }
    }
}
