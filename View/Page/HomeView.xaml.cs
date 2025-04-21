using IModule.FDLPT.ViewModel.Page;
using System.Windows.Controls;

namespace IModule.FDLPT.View.Page
{
    /// <summary>
    /// AddFriendView.xaml 的交互逻辑
    /// </summary>
    public partial class HomeView : UserControl
    {
        public HomeView(HomeViewModel viewModel)
        {
            InitializeComponent();

            HSystem.SetSystem("graphic_stack_size", 1);
            HSystem.SetSystem("width", 2448);
            HSystem.SetSystem("height", 2048);

            DataContext = viewModel;
            HControl.HInitWindow += HControl_HInitWindow;
        }

        private void HControl_HInitWindow(object sender, EventArgs e)
        {
            ((HomeViewModel)DataContext).HWindow = (sender as HSmartWindowControlWPF).HalconWindow; 
        }
    }
}