using IModule.FDLPT.ViewModel.Page;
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
using System.Windows.Threading;

namespace IModule.FDLPT.View.Page
{
    /// <summary>
    /// SystemSetting.xaml 的交互逻辑
    /// </summary>
    public partial class SystemSettingView : UserControl
    {
        private DispatcherTimer _inputTimer;
        private string _inputBuffer = string.Empty;

        public SystemSettingView(SystemSettingViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;

            // 初始化 DispatcherTimer
            _inputTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(0.5) // 设置延迟时间为1秒
            };
            _inputTimer.Tick += InputTimer_Tick;

            //this.KeyDown += UserKeyDown;
        }

        private void UserKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            // 重置计时器
            _inputTimer.Stop();
            _inputTimer.Start();

            // 将按键添加到输入缓冲区
            _inputBuffer += e.Key.ToString().ToLower();
        }

        private void InputTimer_Tick(object sender, EventArgs e)
        {
            _inputTimer.Stop();

            // 在此处处理输入完成后的操作
            //if (_inputBuffer == "r")
            //{
            //    HalconSourceCode.ReLoadFile();
            //}
            //else if (_inputBuffer == "dt")
            //{
            //    HalconSourceCode.SetDebugMode(true);
            //}
            //else if (_inputBuffer == "df")
            //{
            //    HalconSourceCode.SetDebugMode(true);
            //}

            // 清空输入缓冲区
            _inputBuffer = string.Empty;
        }
    }
}
