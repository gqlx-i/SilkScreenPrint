using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Model;
using IModule.FDLPT.View;
using MasterServices.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.ViewModel
{
    public partial class ModifyAxisPositionViewModel : ObservableRecipient, IViewModelParam<AxisPosition>
    {
        [ObservableProperty]
        private AxisPosition _axisPosition;

        public ModifyAxisPositionViewModel(AxisPosition axisPosition)
        {
            _axisPosition = axisPosition;
        }

        public AxisPosition Result { get; set; }
        public bool IsConfirmed { get; set; }
        public object Expanded { get; set; }

        [RelayCommand]
        public void Cancel()
        {
            IsConfirmed = false;
            HelperWindowModel.GetInstance().CloseDialog();
        }
        [RelayCommand]
        public void Save()
        {
            try
            {
                IsConfirmed = true;
                Result = new AxisPosition()
                {
                    Id = AxisPosition.Id,
                    AxisId = AxisPosition.AxisId,
                    Name = AxisPosition.Name,
                    Position = AxisPosition.Position,
                    Velocity = AxisPosition.Velocity,
                    Tolerance = AxisPosition.Tolerance
                };
                HelperWindowModel.GetInstance().CloseDialog();
            }
            catch (Exception ex)
            {
            
            }
        }
    }
}
