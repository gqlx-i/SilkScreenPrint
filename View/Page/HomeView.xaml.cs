using IModule.FDLPT.Model;
using IModule.FDLPT.ViewModel.Page;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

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
            HControl1.HInitWindow += HControl1_HInitWindow;
            HControl3.HInitWindow += HControl3_HInitWindow;
            HControl5.HInitWindow += HControl5_HInitWindow;
            HControl7.HInitWindow += HControl7_HInitWindow;
            HControl9.HInitWindow += HControl9_HInitWindow;
        }

        private void HControl1_HInitWindow(object sender, EventArgs e)
        {
            ((HomeViewModel)DataContext).HWindows[CameraId.Camera1] = (sender as HSmartWindowControlWPF).HalconWindow;
        }
        private void HControl3_HInitWindow(object sender, EventArgs e)
        {
            ((HomeViewModel)DataContext).HWindows[CameraId.Camera3] = (sender as HSmartWindowControlWPF).HalconWindow;
        }
        private void HControl5_HInitWindow(object sender, EventArgs e)
        {
            ((HomeViewModel)DataContext).HWindows[CameraId.Camera5] = (sender as HSmartWindowControlWPF).HalconWindow;
        }
        private void HControl7_HInitWindow(object sender, EventArgs e)
        {
            ((HomeViewModel)DataContext).HWindows[CameraId.Camera7] = (sender as HSmartWindowControlWPF).HalconWindow;
        }
        private void HControl9_HInitWindow(object sender, EventArgs e)
        {
            ((HomeViewModel)DataContext).HWindows[CameraId.Camera9] = (sender as HSmartWindowControlWPF).HalconWindow;
        }
        int rowindex = 0;
        int colunmindex = 0;
        bool status = true;
        
        private void GroupBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is HSmartWindowControlWPF)
            {
                e.Handled = true;
                return;
            }
            if (sender is GroupBox control)
            {
                if (status)
                {
                    rowindex = Grid.GetRow(control);
                    colunmindex = Grid.GetColumn(control);
                    Grid.SetZIndex(control, 1);
                    Grid.SetRow(control, 0);
                    Grid.SetRowSpan(control, 3);
                    Grid.SetColumn(control, 0);
                    Grid.SetColumnSpan(control, 3);
                }
                else
                {
                    Grid.SetColumn(control, colunmindex);
                    Grid.SetColumnSpan(control, 1);
                    Grid.SetRow(control, rowindex);
                    Grid.SetRowSpan(control, 1);
                    Grid.SetZIndex(control, 0);
                }
                e.Handled = true;
                status = !status;
            }
        }
    }
}