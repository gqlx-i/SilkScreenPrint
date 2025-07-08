using IModule.FDLPT.CustomAttribute;
using IModule.FDLPT.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;


namespace IModule.FDLPT.View
{
    /// <summary>
    /// MachineTestView.xaml 的交互逻辑
    /// </summary>
    [Singleton]
    public partial class MachineTestView : UserControl, ICustomWindow
    {
        public string Title { get; set; } = "机台测试";
        public ECustomWindowSize Size { get; set; } = ECustomWindowSize.S;

        public MachineTestView()
        {
            InitializeComponent();
        }
    }
}
