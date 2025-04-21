using IModule.FDLPT.ViewModel.StatusBar;
using System.Windows.Controls;

namespace IModule.FDLPT.View.StatusBar
{
    /// <summary>
    /// BottomView.xaml 的交互逻辑
    /// </summary>
    public partial class StatusBarView : UserControl
    {
        public StatusBarView(StatusBarViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
