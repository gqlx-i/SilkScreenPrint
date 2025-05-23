using IModule.FDLPT.CustomAttribute;
using IModule.FDLPT.Model;
using IModule.FDLPT.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace IModule.FDLPT.View
{
    /// <summary>
    /// BenchmarkTeachingView.xaml 的交互逻辑
    /// </summary>
    [Singleton]
    public partial class BenchmarkTeachingView : UserControl, ICustomWindow
    {
        public string Title { get; set; } = "丝网矫正";
        public ECustomWindowSize Size { get; set; } = ECustomWindowSize.M;

        public BenchmarkTeachingView()
        {
            InitializeComponent();
            HControl1.HInitWindow += HControl1_HInitWindow;
            HControl3.HInitWindow += HControl3_HInitWindow;
            HControl7.HInitWindow += HControl7_HInitWindow;
            HControl9.HInitWindow += HControl9_HInitWindow;
        }

        private void HControl9_HInitWindow(object sender, EventArgs e)
        {
            ((BenchmarkTeachingViewModel)DataContext).HWindows[CameraId.Camera9] = HControl9.HalconWindow;
        }

        private void HControl7_HInitWindow(object sender, EventArgs e)
        {
            ((BenchmarkTeachingViewModel)DataContext).HWindows[CameraId.Camera7] = HControl7.HalconWindow;
        }

        private void HControl3_HInitWindow(object sender, EventArgs e)
        {
            ((BenchmarkTeachingViewModel)DataContext).HWindows[CameraId.Camera3] = HControl3.HalconWindow;
        }

        private void HControl1_HInitWindow(object sender, EventArgs e)
        {
            ((BenchmarkTeachingViewModel)DataContext).HWindows[CameraId.Camera1] = HControl1.HalconWindow;
        }
    }
}
