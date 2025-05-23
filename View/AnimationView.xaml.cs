using IModule.FDLPT.Animaton;
using IModule.FDLPT.Common;
using IModule.FDLPT.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace IModule.FDLPT.View
{
    /// <summary>
    /// AnimationView.xaml 的交互逻辑
    /// </summary>
    public partial class AnimationView : UserControl
    {
        public AnimationView()
        {
            InitializeComponent();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // 方式2：使用程序集相对路径
            //cell6.Source = new BitmapImage(new Uri("../Resources/Image/AuxServ_blue.png", UriKind.Relative));
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            ((AnimationViewModel)DataContext).Load();
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            ((AnimationViewModel)DataContext).Unload();
        }
    }
}
