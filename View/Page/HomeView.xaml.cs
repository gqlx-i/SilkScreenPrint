using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using IModule.FDLPT.ViewModel.Page;
using Master.Core.Extensions;
using Master.Core.Module;
using System.Windows;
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
        GlobalService _service;
        public HomeView(HomeViewModel viewModel, GlobalService service)
        {
            InitializeComponent();

            //HSystem.SetSystem("graphic_stack_size", 1);
            HSystem.SetSystem("width", 5120);
            HSystem.SetSystem("height", 5120);

            DataContext = viewModel;
            _service = service;
        }

        private void HControl1_HInitWindow(object sender, EventArgs e)
        {
            CameraId id = CameraId.Mark1;
            var hWin = (sender as HSmartWindowControlWPF).HalconWindow;
            var camParam = _service.CameraParamList.FirstOrDefault(o => o.Name == id.ToString());
            if (camParam != null)
            {
                camParam.HWindowHanddle = hWin;
            }
            else
            {
                MessageBox.Show("窗口句柄初始化失败");
            }
            ((HomeViewModel)DataContext).HWindows[id] = hWin;
        }
        private void HControl3_HInitWindow(object sender, EventArgs e)
        {
            CameraId id = CameraId.Mark2;
            var hWin = (sender as HSmartWindowControlWPF).HalconWindow;
            var camParam = _service.CameraParamList.FirstOrDefault(o => o.Name == id.ToString());
            if (camParam != null)
            {
                camParam.HWindowHanddle = hWin;
            }
            else
            {
                MessageBox.Show("窗口句柄初始化失败");
            }
            ((HomeViewModel)DataContext).HWindows[id] = hWin;
        }
        private void HControl5_HInitWindow(object sender, EventArgs e)
        {
            CameraId id = CameraId.Check;
            var hWin = (sender as HSmartWindowControlWPF).HalconWindow;
            var camParam = _service.CameraParamList.FirstOrDefault(o => o.Name == id.ToString());
            if (camParam != null)
            {
                camParam.HWindowHanddle = hWin;
            }
            else
            {
                MessageBox.Show("窗口句柄初始化失败");
            }
            ((HomeViewModel)DataContext).HWindows[id] = hWin;
         
            item1.IsSelected = true;
        }
        private void HControl7_HInitWindow(object sender, EventArgs e)
        {
            CameraId id = CameraId.Mark3;
            var hWin = (sender as HSmartWindowControlWPF).HalconWindow;
            var camParam = _service.CameraParamList.FirstOrDefault(o => o.Name == id.ToString());
            if (camParam != null)
            {
                camParam.HWindowHanddle = hWin;
            }
            else
            {
                MessageBox.Show("窗口句柄初始化失败");
            }
            ((HomeViewModel)DataContext).HWindows[id] = hWin;
        }
        private void HControl9_HInitWindow(object sender, EventArgs e)
        {
            CameraId id = CameraId.Mark4;
            var hWin = (sender as HSmartWindowControlWPF).HalconWindow;
            var camParam = _service.CameraParamList.FirstOrDefault(o => o.Name == id.ToString());
            if (camParam != null)
            {
                camParam.HWindowHanddle = hWin;
            }
            else
            {
                MessageBox.Show("窗口句柄初始化失败");
            }
            ((HomeViewModel)DataContext).HWindows[id] = hWin;

            item2.IsSelected = true;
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