
using HalconDotNet;
using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace IModule.FDLPT.View
{
    /// <summary>
    /// ROIView.xaml 的交互逻辑
    /// </summary>
    public partial class ROIView : UserControl
    {
        public ROIView()
        {
            InitializeComponent();
        }

        private void hSmartWindow_HInitWindow(object sender, EventArgs e)
        {
            ((ROIViewModel)DataContext).HInitWindow(sender as HSmartWindowControlWPF);
        }
    }
}