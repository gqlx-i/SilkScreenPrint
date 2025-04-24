using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.MotionControl;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.ViewModel
{
    public partial class QuickOperationViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private bool _isNeedProduct = true;
        [RelayCommand]
        public void ReplaceScraperInkBlade()
        {
            //GlobalService.PLC.Write();
        }
        [RelayCommand]
        public void ClampingWireMesh()
        {
            //GlobalService.PLC.Write();
        }
        [RelayCommand]
        public  void TurntableAction()
        {
            ((MotionController)IPlatformService.Default.GetSingleton<IMotionController>()).RotateTableAsync();
        }
        [RelayCommand]
        public void ResetScraperInkBlade()
        {
            //GlobalService.PLC.Write();
        }
        [RelayCommand]
        public void ReplaceWireMesh()
        {
            //GlobalService.PLC.Write();
        }
        [RelayCommand]
        public void NoNeedProduct()
        {
            if (_isNeedProduct)
            {

            }
            else
            {

            }
            IsNeedProduct = !IsNeedProduct;
            //GlobalService.PLC.Write();
        }
    }
}
