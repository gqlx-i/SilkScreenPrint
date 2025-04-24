using IModule.FDLPT.Camera;
using IModule.FDLPT.Common;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.ViewModel
{
    public partial class FindCameraViewModel : ObservableRecipient
    {
        private GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();
        [ObservableProperty]
        private List<DaHuaCamera> _cameras;

        public FindCameraViewModel()
        {
            _cameras = _service.Cameras.Where(o => o.IsConnected).ToList();
        }

        /// <summary>
        /// 关闭窗口
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }
    }
}
