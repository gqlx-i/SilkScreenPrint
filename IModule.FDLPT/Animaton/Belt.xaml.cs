using IModule.FDLPT.Model;
using System.Windows;
using System.Windows.Media;

namespace IModule.FDLPT.Animaton
{
    /// <summary>
    /// Belt.xaml 的交互逻辑
    /// </summary>
    public partial class Belt : Product
    {
        protected override void OnPosChanged(DependencyPropertyChangedEventArgs e)
        {
            this.pos.Text = (string)e.NewValue;
        }


        protected override void OnInfoLChanged(DependencyPropertyChangedEventArgs e)
        {
            var info = ((ProductItem)e.NewValue);
            this.infoL_id.Text = info == null || info.Status == EProductStatus.Empty ? "" : info.Id;
            this.infoL_status.Fill = GetColorByStatus(info?.Status);
        }


        protected override void OnInfoRChanged(DependencyPropertyChangedEventArgs e)
        {
            var info = ((ProductItem)e.NewValue);
            this.infoR_id.Text = info.Status == EProductStatus.Empty ? "" : info.Id;
            this.infoR_status.Fill = GetColorByStatus(info.Status);
        }
        public Belt()
        {
            InitializeComponent();
        }

        private static Brush GetColorByStatus(EProductStatus? status)
        {
            return status switch
            {
                EProductStatus.Empty => Brushes.Transparent,
                EProductStatus.Undefine => Brushes.Yellow,
                EProductStatus.UnPrint => Brushes.Gray,
                EProductStatus.Printed => Brushes.Green,
                _ => Brushes.Transparent
            };
        }
    }
}
