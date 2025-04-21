using IModule.FDLPT.View.Ribbon;
using Master.Core.Module;
using System.Windows.Controls;

namespace IModule.FDLPT.Modules.Ribbon
{
    public class RibbonModule : IRibbonModule<UserControl>
    {
        public RibbonModule(RibbonView view)
        {
            this.view = view;
        }
        UserControl view;
        public UserControl View => view;

    }
}
