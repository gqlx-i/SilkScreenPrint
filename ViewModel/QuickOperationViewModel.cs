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

        private IPLCOperation _plc;
        Timer _timer;

        public QuickOperationViewModel()
        {
            _plc = IPlatformService.Default.GetSingleton<IPLCOperation>();
        }

        /// <summary>
        /// 更换刮墨刀
        /// </summary>
        [RelayCommand]
        public void ReplaceScraperInkBlade()
        {
            _plc.Write<bool>(PLCLabel.Print_Issue_ChangeSqueegeeInk, true).Check("更换刮墨刀");
        }
        /// <summary>
        /// 夹紧丝网
        /// </summary>
        [RelayCommand]
        public void ClampingWireMesh()
        {
            _plc.Write<bool>(PLCLabel.Print_Issue_ClampScreen, true).Check("夹紧丝网");
        }
        /// <summary>
        /// 转台转动
        /// </summary>
        [RelayCommand]
        public  void TurntableAction()
        {
            _plc.Write<bool>(PLCLabel.Turntable_Issue_Start, true).Check("转台转动");
        }
        /// <summary>
        /// 复位刮墨刀
        /// </summary>
        [RelayCommand]
        public void ResetScraperInkBlade()
        {
            _plc.Write<bool>(PLCLabel.Print_Issue_SqueegeeInkReturn, true).Check("复位刮墨刀");
        }
        /// <summary>
        /// 更换丝网
        /// </summary>
        [RelayCommand]
        public void ReplaceWireMesh()
        {
            _plc.Write<bool>(PLCLabel.Print_Issue_ChangeScreen, true).Check("更换丝网");
        }
        /// <summary>
        /// 进片状态
        /// </summary>
        [RelayCommand]
        public void NoNeedProduct()
        {
            _plc.Write<bool>(PLCLabel.System_Issue_NoSheet, IsNeedProduct).Check("进片状态切换");
            IsNeedProduct = !IsNeedProduct;
            //GlobalService.PLC.Write();
        }

        public void Load()
        {
            //刷新参数
            IsNeedProduct = _plc.Read<bool>(PLCLabel.System_Issue_NoSheet).GetValue();
            //_timer = new Timer();
            //_timer.Elapsed += _timer_Elapsed;
            //_timer.Interval = CommonInfo.RefreshInterval;
            //_timer.Start();
        }

        private void _timer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            
        }

        public void Unload()
        {
            //_timer.Stop();
            //_timer.Elapsed -= _timer_Elapsed;
            //_timer.Dispose();
        }
    }
}
