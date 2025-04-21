using IModule.FDLPT.ViewModel.Ribbon;
using System.Windows.Controls;

namespace IModule.FDLPT.View.Ribbon
{
    /// <summary>
    /// TopView.xaml 的交互逻辑
    /// </summary>
    public partial class RibbonView : UserControl
    {
        public RibbonView(RibbonViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
