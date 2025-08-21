using IModule.FDLPT.View.QuickAccessToolBar;
using Master.Core.Module;
using System.Windows.Controls;

namespace IModule.FDLPT.Modules.QuickAccessToolBar
{
    public class QuickAccessToolBarModule : IQuickAccessToolBarModule<UserControl>
    {
        public QuickAccessToolBarModule(QuickAccessToolBarView view)
        {
            this.view = view;
        }
        UserControl view;
        public UserControl View =>view;
        
    }
}
