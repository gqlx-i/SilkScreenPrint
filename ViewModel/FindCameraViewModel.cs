using IModule.FDLPT.Camera;
using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using Master.Core.Camera;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.ViewModel
{
    public partial class FindCameraViewModel : ObservableRecipient, IHandle
    {
        private GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();
        [ObservableProperty]
        private List<ICamera<HImage>> _cameras;

        public FindCameraViewModel()
        {
           
        }

        /// <summary>
        /// 关闭窗口
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }

        public void Load()
        {
            _cameras = _service.Cameras.Where(o => o.IsConnected).ToList();
        }

        public void Unload()
        {
            
        }
    }
}
