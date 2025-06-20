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
    /// LatestSplintersView.xaml 的交互逻辑
    /// </summary>
    [Singleton]
    public partial class LatestSplintersView : UserControl, ICustomWindow
    {
        public string Title { get; set; } = "最新裂片";
        public ECustomWindowSize Size { get; set; } = ECustomWindowSize.S;

        public LatestSplintersView()
        {
            InitializeComponent();
        }

        private void HSmartWindowControlWPF_HInitWindow(object sender, EventArgs e)
        {
            ((LatestSplintersViewModel)DataContext).Window = (sender as HSmartWindowControlWPF).HalconWindow;
        }
    }
}
