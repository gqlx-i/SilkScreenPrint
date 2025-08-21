using IModule.FDLPT.View.StatusBar;
using Master.Core.Module;
using System.Windows.Controls;

namespace IModule.FDLPT.Modules.StatusBar
{
    public class StatusBarModule : IStatusBarModule<UserControl>
    {
        public StatusBarModule(StatusBarView view)
        {
            this.view = view;
        }
        UserControl view;
        public UserControl View => view;

    }
}
