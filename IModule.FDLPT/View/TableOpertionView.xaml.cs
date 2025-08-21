using IModule.FDLPT.CustomAttribute;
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
    /// TableOpertionView.xaml 的交互逻辑
    /// </summary>
    [Singleton]
    public partial class TableOpertionView : UserControl
    {
        public TableOpertionView()
        {
            InitializeComponent();
        }

        private async void ForwordPaperChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            await ((TableOpertionViewModel)DataContext).ForwardPaper((bool)e.NewValue);
        }

        private async void BackPaperChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            await ((TableOpertionViewModel)DataContext).BackPaper((bool)e.NewValue);
        }
    }
}
