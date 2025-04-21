using IModule.FDLPT.ViewModel.Page;
using System.Windows.Controls;

namespace IModule.FDLPT.View.Page
{
    /// <summary>
    /// Recipes.xaml 的交互逻辑
    /// </summary>
    public partial class RecipesView : UserControl
    {
        public RecipesView(RecipesViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}