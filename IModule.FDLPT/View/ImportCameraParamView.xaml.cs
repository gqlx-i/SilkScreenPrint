using IModule.FDLPT.CustomAttribute;
using IModule.FDLPT.Model;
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
    /// ImportCameraParamView.xaml 的交互逻辑
    /// </summary>
    [Singleton]
    public partial class ImportCameraParamView : UserControl, ICustomWindow
    {
        public string Title { get; set; } = "内参导入";
        public ECustomWindowSize Size { get; set; } = ECustomWindowSize.S;

        public ImportCameraParamView()
        {
            InitializeComponent();
        }
    }
}
