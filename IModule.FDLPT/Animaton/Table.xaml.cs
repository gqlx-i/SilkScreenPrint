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

namespace IModule.FDLPT.Animaton
{
    /// <summary>
    /// Table.xaml 的交互逻辑
    /// </summary>
    public partial class Table : Product
    {
        // 定义Command依赖属性
        public static readonly DependencyProperty CommandProperty =
            DependencyProperty.Register("Command", typeof(ICommand), typeof(Table), new PropertyMetadata(null));

        // Command属性
        public ICommand Command
        {
            get { return (ICommand)GetValue(CommandProperty); }
            set { SetValue(CommandProperty, value); }
        }

        // 定义CommandParameter依赖属性（可选）
        public static readonly DependencyProperty CommandParameterProperty =
            DependencyProperty.Register("CommandParameter", typeof(object), typeof(Table), new PropertyMetadata(null));

        // CommandParameter属性
        public object CommandParameter
        {
            get { return GetValue(CommandParameterProperty); }
            set { SetValue(CommandParameterProperty, value); }
        }

        public Table()
        {
            InitializeComponent();
            // 添加事件处理程序，例如点击事件
            this.MouseLeftButtonDown += OnMouseLeftButtonDown;
        }

        private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // 执行Command
            ExecuteCommand();
        }

        // 执行Command的方法
        protected virtual void ExecuteCommand()
        {
            if (Command != null && Command.CanExecute(CommandParameter))
            {
                Command.Execute(CommandParameter);
            }
        }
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
