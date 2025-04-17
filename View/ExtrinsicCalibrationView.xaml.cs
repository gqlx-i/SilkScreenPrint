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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace IModule.FDLPT.View
{
    /// <summary>
    /// ExtrinsicCalibrationView.xaml 的交互逻辑
    /// </summary>
    public partial class ExtrinsicCalibrationView : UserControl
    {
        public ExtrinsicCalibrationView()
        {
            InitializeComponent();
            HControl1.HInitWindow += HControl1_HInitWindow;
            HControl2.HInitWindow += HControl2_HInitWindow;
            HControl3.HInitWindow += HControl3_HInitWindow;
        }

        private void HControl1_HInitWindow(object sender, EventArgs e)
        {
            ((ExtrinsicCalibrationViewModel)DataContext).HWindow1 = HControl1.HalconWindow;
        }
        private void HControl2_HInitWindow(object sender, EventArgs e)
        {
            ((ExtrinsicCalibrationViewModel)DataContext).HWindow2 = HControl2.HalconWindow;
        }
        private void HControl3_HInitWindow(object sender, EventArgs e)
        {
            ((ExtrinsicCalibrationViewModel)DataContext).HWindow3 = HControl3.HalconWindow;
        }

        int rowindex = 0;
        int colunmindex = 0;
        bool status = true;
        private void GroupBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is HSmartWindowControlWPF)
            {
                e.Handled = true;
                return;
            }
            if (sender is System.Windows.Controls.GroupBox control)
            {

                if (status)
                {
                    rowindex = Grid.GetRow(control);

                    colunmindex = Grid.GetColumn(control);
                    Grid.SetZIndex(control, 1);
                    //if (GlobalVar.SystemConfig.GridRows > 1)
                    {
                        Grid.SetRow(control, 0);
                    }

                    //if (grid.RowDefinitions.Count > 0)
                    {
                        Grid.SetRowSpan(control, 2);
                    }
                    //if (GlobalVar.SystemConfig.GridColumns > 1)
                    {
                        Grid.SetColumn(control, 0);
                    }

                    //if (grid.ColumnDefinitions.Count > 0)
                    {
                        Grid.SetColumnSpan(control, 3);
                    }





                }
                else
                {
                    //if (GlobalVar.SystemConfig.GridColumns > 1)
                    {
                        Grid.SetColumn(control, colunmindex);
                    }

                    //if (grid.ColumnDefinitions.Count > 0)
                    {
                        Grid.SetColumnSpan(control, 1);
                    }
                    //if (GlobalVar.SystemConfig.GridRows > 1)
                    {
                        Grid.SetRow(control, rowindex);
                    }

                    //if (grid.RowDefinitions.Count > 0)
                    {
                        Grid.SetRowSpan(control, 1);
                    }
                    Grid.SetZIndex(control, 0);
                }

                e.Handled = true;
                status = !status;
            }
        }
    }
}
