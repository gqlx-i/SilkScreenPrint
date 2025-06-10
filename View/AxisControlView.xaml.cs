using IModule.FDLPT.Common;
using IModule.FDLPT.CustomAttribute;
using IModule.FDLPT.Model;
using IModule.FDLPT.ViewModel;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using System.Windows.Shapes;

namespace IModule.FDLPT.View
{
    /// <summary>
    /// AxisControlView.xaml 的交互逻辑
    /// </summary>
    [Singleton]
    public partial class AxisControlView : UserControl, ICustomWindow
    {
        public string Title { get; set; } = "轴控制";
        public ECustomWindowSize Size { get; set; } = ECustomWindowSize.L;

        public AxisControlView()
        {
            InitializeComponent();
        }
        private async void PJog_IsMouseCapturedChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            await ((AxisControlViewModel)DataContext).JogPositiveAsync((bool)e.NewValue);
        }
        private async void NJog_IsMouseCapturedChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            await ((AxisControlViewModel)DataContext).JogNegativeAsync((bool)e.NewValue);
        }
    }
}
