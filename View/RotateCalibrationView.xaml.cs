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
using System.Xaml;

namespace IModule.FDLPT.View
{
    /// <summary>
    /// RotateCalibrationView.xaml 的交互逻辑
    /// </summary>
    public partial class RotateCalibrationView : UserControl
    {
        public RotateCalibrationView()
        {
            InitializeComponent();
            HControl.HInitWindow += HControl_HInitWindow;
        }

        private void HControl_HInitWindow(object sender, EventArgs e)
        {
            ((RotateCalibrationViewModel)DataContext).HWindow = HControl.HalconWindow;
        }
    }
}
