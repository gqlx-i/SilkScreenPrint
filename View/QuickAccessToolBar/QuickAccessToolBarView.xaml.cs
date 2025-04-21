using IModule.FDLPT.ViewModel.QuickAccessToolBar;
using System.Windows.Controls;

namespace IModule.FDLPT.View.QuickAccessToolBar
{
    /// <summary>
    /// QuickAccessToolBarView.xaml 的交互逻辑
    /// </summary>
    public partial class QuickAccessToolBarView : UserControl
    {
        public QuickAccessToolBarView(QuickAccessToolBarViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
