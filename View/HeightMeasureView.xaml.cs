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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace IModule.FDLPT.View
{
    /// <summary>
    /// HeightMeasureView.xaml 的交互逻辑
    /// </summary>
    [Singleton]
    public partial class HeightMeasureView : UserControl, ICustomWindow
    {
        public string Title { get; set; } = "测高";
        public ECustomWindowSize Size { get; set; } = ECustomWindowSize.S;

        public HeightMeasureView()
        {
            InitializeComponent();
        }

        private void Button_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            Debug.WriteLine("Down");
            MessageBox.Show("123");
        }

        private void Button_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            Debug.WriteLine("Up");
        }

        private void Button_MouseLeave(object sender, MouseEventArgs e)
        {
            Debug.WriteLine("Leave");
        }

        private async void Forward_IsMouseCapturedChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            var name = (sender as Button).Name;
            await ((HeightMeasureViewModel)DataContext).Forward(name, (bool)e.NewValue);
            
        }

        private async void Back_IsMouseCapturedChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            var name = (sender as Button).Name;
            await((HeightMeasureViewModel)DataContext).Back(name, (bool)e.NewValue);
        }
    }
}
