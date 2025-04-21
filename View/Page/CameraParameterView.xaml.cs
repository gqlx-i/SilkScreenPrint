using IModule.FDLPT.ViewModel.Page;
using System.Windows.Controls;

namespace IModule.FDLPT.View.Page
{
    /// <summary>
    /// CameraParameter.xaml 的交互逻辑
    /// </summary>
    public partial class CameraParameterView : UserControl
    {
        public CameraParameterView(CameraParameterViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }  
    }
}
