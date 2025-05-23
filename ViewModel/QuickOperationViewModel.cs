using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.MotionControl;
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
    public partial class QuickOperationViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private bool _isNeedProduct = true;

        private IPLC _plc;
        Timer _timer;

        public QuickOperationViewModel()
        {
            _plc = IPlatformService.Default.GetSingleton<IPLC>();
        }

        [RelayCommand]
        public void ReplaceScraperInkBlade()
        {
            var tag = _plc.GetTagInfoByGroup("Operation").FirstOrDefault();
            _plc.Write<bool>(tag.Members[2].TT, true).Check();
        }
        [RelayCommand]
        public void ClampingWireMesh()
        {
            var tag = _plc.GetTagInfoByGroup("Operation").FirstOrDefault();
            _plc.Write<bool>(tag.Members[3].TT, true).Check();
        }
        [RelayCommand]
        public  void TurntableAction()
        {
            var tag = _plc.GetTagInfoByGroup("Operation").FirstOrDefault();
            _plc.Write<bool>(tag.Members[4].TT, true).Check();
        }
        [RelayCommand]
        public void ResetScraperInkBlade()
        {
            var tag = _plc.GetTagInfoByGroup("Operation").FirstOrDefault();
            _plc.Write<bool>(tag.Members[5].TT, true).Check();
        }
        [RelayCommand]
        public void ReplaceWireMesh()
        {
            var tag = _plc.GetTagInfoByGroup("Operation").FirstOrDefault();
            _plc.Write<bool>(tag.Members[6].TT, true).Check();
        }
        [RelayCommand]
        public void NoNeedProduct()
        {
            var tag = _plc.GetTagInfoByGroup("Operation").FirstOrDefault();
            _plc.Write<bool>(tag.Members[7].TT, IsNeedProduct).Check();
            IsNeedProduct = !IsNeedProduct;
            //GlobalService.PLC.Write();
        }

        public void Load()
        {
            //刷新参数
            var tag = _plc.GetTagInfoByGroup("Operation").FirstOrDefault();
            IsNeedProduct = _plc.Read<bool>(tag.Members[7].TT).GetValue();
            //_timer = new Timer();
            //_timer.Elapsed += _timer_Elapsed;
            //_timer.Interval = 1000 * 2;
            //_timer.Start();
        }

        private void _timer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            
        }

        public void Unload()
        {
            //_timer.Stop();
        }
    }
}
