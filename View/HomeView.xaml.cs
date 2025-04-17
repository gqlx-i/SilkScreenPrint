using MasterSolutionWPF;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace IModule.FDLPT.View
{
    /// <summary>
    /// AddFriendView.xaml 的交互逻辑
    /// </summary>
    public partial class HomeView : UserControl
    {
        public HomeView()
        {
            //加载LiveChartsCore.SkiaSharpView.WPF.dll
            Debug.WriteLine(typeof(LiveChartsCore.SkiaSharpView.WPF.Chart).Name);
            InitializeComponent();

            HSystem.SetSystem("graphic_stack_size", 1);
            HSystem.SetSystem("width", 2448);
            HSystem.SetSystem("height", 2048);
        }
    }
}