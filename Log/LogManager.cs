using HalconDotNet;
using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.View;
using IModule.FDLPT.ViewModel;
using Master.Core.Module;
using Microsoft.Extensions.Logging;
using Org.BouncyCastle.Utilities;
using System;
using System.Collections.Concurrent;
using System.Threading.Channels;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Timer = System.Timers.Timer;

namespace IModule.FDLPT.Log
{
    public class LogManager
    {
        Channel<LogInfo> _channel = Channel.CreateUnbounded<LogInfo>(new UnboundedChannelOptions()
        {
            SingleReader = true,
        });

        private static readonly Lazy<LogManager> _instance = new Lazy<LogManager>(() => new LogManager());
        public static LogManager GetInstance() => _instance.Value;

        private readonly int _batchSize = 300;
        Timer _timer;
        private LogManager()
        {
            // 监控界面操作
            EventManager.RegisterClassHandler(typeof(ComboBox), ComboBox.SelectionChangedEvent, new RoutedEventHandler(ComboBox_SelectionChanged));
            EventManager.RegisterClassHandler(typeof(ToggleButton), ToggleButton.CheckedEvent, new RoutedEventHandler(ToggleButton_Checked));
            EventManager.RegisterClassHandler(typeof(ToggleButton), ToggleButton.UncheckedEvent, new RoutedEventHandler(ToggleButton_Unchecked));
            EventManager.RegisterClassHandler(typeof(CheckBox), CheckBox.CheckedEvent, new RoutedEventHandler(CheckBox_Checked));
            EventManager.RegisterClassHandler(typeof(CheckBox), CheckBox.UncheckedEvent, new RoutedEventHandler(CheckBox_Unchecked));
            EventManager.RegisterClassHandler(typeof(TabControl), TabControl.SelectionChangedEvent, new RoutedEventHandler(TabControl_SelectionChanged));
            EventManager.RegisterClassHandler(typeof(TextBox), TextBox.LostFocusEvent, new RoutedEventHandler(TextBox_LostFocus));
            EventManager.RegisterClassHandler(typeof(Button), Button.ClickEvent, new RoutedEventHandler(Button_Click));

            // 启动后台任务
            _timer = new Timer();
            _timer.Interval = 1000 * 3;
            _timer.Elapsed += _timer_Elapsed; ;
            _timer.Start();
            batch = new List<LogInfo>(_batchSize);
        }

        private async void _timer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            await ProcessLogsAsync();
        }

        List<LogInfo> batch;

        /// <summary>
        /// 后台批量处理日志
        /// </summary>
        private async Task ProcessLogsAsync()
        {
            while (_channel.Reader.TryRead(out var log))
            {
                if (batch.Count < _batchSize)
                {
                    batch.Add(log);
                }
                else
                {
                    await FlushBatchAsync(batch);
                    batch.Clear();
                }
            }
        }

        /// <summary>
        /// 真正的批量写逻辑
        /// </summary>
        private Task<int> FlushBatchAsync(List<LogInfo> logs)
        {
            // 这里可以改成写数据库、调用API等
            return SqlSugarHelper.DB.Storageable<LogInfo>(logs).ExecuteCommandAsync();
        }

        /// <summary>
        /// 日志记录并添加到数据库
        /// </summary>
        /// <param name="type"></param>
        /// <param name="message"></param>
        /// <param name="args"></param>
        public void Log(ELogType type, string message, params object?[] args)
        {
            switch (type)
            {
                case ELogType.Info:
                    LogInfo(message, args);
                    break;
                case ELogType.Debug:
                    LogDebug(message, args);
                    break;
                case ELogType.Operation:
                    LogOperation(message, args);
                    break;
                case ELogType.Process:
                    LogProcess(message, args);
                    break;
                case ELogType.Error:
                    LogError(message, args);
                    break;
                default:
                    break;
            }
        }

        public void LogError(string message, params object?[] args)
        {
            //写入到日志控件
            IPlatformService.Default.Logger.LogError(message, args);
            LogInfo info = new LogInfo()
            {
                CreateTime = DateTime.Now,
                Info = string.Format(message, args),
                Type = ELogType.Error,
            };
            _channel.Writer.TryWrite(info);
        }
        public void LogInfo(string message, params object?[] args)
        {
            //写入到日志控件
            IPlatformService.Default.Logger.LogInformation(message, args);
            LogInfo info = new LogInfo()
            {
                CreateTime = DateTime.Now,
                Info = string.Format(message, args),
                Type = ELogType.Info,
            };
            _channel.Writer.TryWrite(info);
        }
        public void LogDebug(string message, params object?[] args)
        {
            //写入到日志控件
            IPlatformService.Default.Logger.LogDebug(message, args);
            //通知状态栏显示
            LogInfo info = new LogInfo()
            {
                CreateTime = DateTime.Now,
                Info = string.Format(message, args),
                Type = ELogType.Debug,
            };
            _channel.Writer.TryWrite(info);
        }
        public void LogOperation(string message, params object?[] args)
        {
            //写入到日志控件
            IPlatformService.Default.Logger.LogTrace(message, args);
            //通知状态栏显示
            LogInfo info = new LogInfo()
            {
                CreateTime = DateTime.Now,
                Info = string.Format(message, args),
                Type = ELogType.Operation,
            };
            _channel.Writer.TryWrite(info);
        }
        public void LogProcess(string message, params object?[] args)
        {
            //写入到日志控件
            IPlatformService.Default.Logger.LogInformation(message, args);
            //通知状态栏显示
            LogInfo info = new LogInfo()
            {
                CreateTime = DateTime.Now,
                Info = string.Format(message, args),
                Type = ELogType.Process,
            }; 
            _channel.Writer.TryWrite(info);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // 处理所有按钮的点击事件
            Button button = sender as Button;
            if (button != null)
            {
                string message = "{0}点击按钮。按钮命令命名空间：{1}，Button内容：{2}";
                Log(ELogType.Operation, message, IPlatformService.Default.CurrentLoginInfo.UserName, button.DataContext, button.Content);
            }
        }
        private void ComboBox_SelectionChanged(object sender, RoutedEventArgs e)
        {
            ComboBox comboBox = sender as ComboBox;
            if (comboBox != null)
            {
                string message = "{0}点击按钮。按钮命令命名空间：{1}，ComboBox选择内容：{2}";
                Log(ELogType.Operation, message, IPlatformService.Default.CurrentLoginInfo.UserName, comboBox.DataContext, comboBox.SelectedValue);
            }
        }
        private void TabControl_SelectionChanged(object sender, RoutedEventArgs e)
        {
            TabControl tabControl = sender as TabControl;
            if (tabControl != null)
            {
                string message = "{0}点击按钮。按钮命令命名空间：{1}，TabControl选择内容：{2}";
                Log(ELogType.Operation, message, IPlatformService.Default.CurrentLoginInfo.UserName, tabControl.DataContext, tabControl.SelectedValue);
            }
        }
        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox != null)
            {
                string message = "{0}点击按钮。按钮命令命名空间：{1}，TextBox文本内容：{2}";
                Log(ELogType.Operation, message, IPlatformService.Default.CurrentLoginInfo.UserName, textBox.DataContext, textBox.Text);
            }
        }
        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;
            if (checkBox != null)
            {
                string message = "{0}点击按钮。按钮命令命名空间：{1}，CheckBox内容：{2}, 选中";
                Log(ELogType.Operation, message, IPlatformService.Default.CurrentLoginInfo.UserName, checkBox.DataContext, checkBox.Content);
            }
        }
        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;
            if (checkBox != null)
            {
                string message = "{0}点击按钮。按钮命令命名空间：{1}，CheckBox内容：{2}, 取消选中";
                Log(ELogType.Operation, message, IPlatformService.Default.CurrentLoginInfo.UserName, checkBox.DataContext, checkBox.Content);
            }
        }

        private void ToggleButton_Checked(object sender, RoutedEventArgs e)
        {
            ToggleButton toggleButton = sender as ToggleButton;
            if (toggleButton != null)
            {
                string message = "{0}点击按钮。按钮命令命名空间：{1}，ToggleButton内容：{2}, 选中";
                Log(ELogType.Operation, message, IPlatformService.Default.CurrentLoginInfo.UserName, toggleButton.DataContext, toggleButton.Content);
            }
        }
        private void ToggleButton_Unchecked(object sender, RoutedEventArgs e)
        {
            ToggleButton toggleButton = sender as ToggleButton;
            if (toggleButton != null)
            {
                string message = "{0}点击按钮。按钮命令命名空间：{1}，ToggleButton内容：{2}, 取消选中";
                Log(ELogType.Operation, message, IPlatformService.Default.CurrentLoginInfo.UserName, toggleButton.DataContext, toggleButton.Content);
            }
        }
    }
}
