using IModule.FDLPT.Alarm;
using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Media3D;

namespace IModule.FDLPT.ViewModel
{
    public partial class HelperWindowModel : ObservableRecipient
    {
        private static readonly Lazy<HelperWindowModel> _instance = new Lazy<HelperWindowModel>(() => new HelperWindowModel());
        public static HelperWindowModel GetInstance() => _instance.Value;

        private HelperWindowModel()
        {
            _window = new HelperWindow()
            {
                DataContext = this
            };
        }

        private double _width = 80;
        private double _height = 45;
        //单例窗口
        private HelperWindow _window;
        //参数窗口
        private Window _dialogWindow;

        [ObservableProperty]
        private UserControl _contentView;

        /// <summary>
        /// 窗口打开
        /// </summary>
        /// <typeparam name="T">注册单例的用户控件</typeparam>
        /// <param name="title">窗口名称</param>
        /// <param name="size">窗口大小</param>
        public void Show<T>(string title, ECustomWindowSize size) where T : UserControl
        {
            if (_window != null && _window.IsVisible)
            {
                _window.Topmost = true;
                _window.Show();
                _window.Topmost = false;
                _window.Focus();
                return;
            }
            _window.Width = _width * (int)size;
            _window.Height = _height * (int)size;
            //窗口居中
            CenterToScreenFix();
            _window.Title = title;
            ContentView = SingletonRegistry.GetView<T>();
            //窗口打开前执行
            if (ContentView.DataContext is IHandle handle)
            {
                handle.Load();
            }
            _window.Topmost = true;
            _window.Show();
            _window.Topmost = false;
            _window.Focus();
            LogManager.GetInstance().Log(ELogType.Operation, _window.Title + "窗口打开");
        }

        /// <summary>
        /// 窗口打开（打开时赋予DataContext）
        /// 用于传递参数、拿到修改后的值
        /// </summary>
        /// <typeparam name="T">需要显示的用户空间（不需要单例， 每次都是新窗口）</typeparam>
        /// <typeparam name="TParam">返回参数的类型</typeparam>
        /// <param name="title">窗口名称</param>
        /// <param name="size">窗口大小</param>
        /// <param name="viewModel">实现IViewModelParam<TParam>的ViewModel</param>
        /// <returns></returns>
        public Task<ViewModelParam<TParam>> ShowDialog<T, TParam>(string title, ECustomWindowSize size, IViewModelParam<TParam> viewModel) where T : UserControl
        {
            _dialogWindow = new Window();
            _dialogWindow.Width = _width * (int)size;
            _dialogWindow.Height = _height * (int)size;
            _dialogWindow.Title = title;
            var view = Activator.CreateInstance<T>();
            view.DataContext = viewModel;
            _dialogWindow.Content = view;

            var tcs = new TaskCompletionSource<ViewModelParam<TParam>>();
            // 处理窗口关闭事件
            _dialogWindow.Closing += (s, e) =>
            {
                if (viewModel is IViewModelParam<TParam> ivm)
                {
                    tcs.SetResult(new ViewModelParam<TParam>
                    {
                        IsConfirmed = ivm.IsConfirmed,
                        Result = ivm.Result,
                        Expanded = ivm.Expanded
                    });
                }
                else
                {
                    tcs.SetResult(new ViewModelParam<TParam>
                    {
                        IsConfirmed = false,
                        Result = default,
                        Expanded = null
                    });
                }
            };

            LogManager.GetInstance().Log(ELogType.Operation, _window.Title + "窗口打开");
            _dialogWindow.Show();
            return tcs.Task;
        }

        /// <summary>
        /// 实现ICustomWindow接口的View（不需要每次去输入名称和尺寸）
        /// </summary>
        /// <typeparam name="T">注册单例的用户控件</typeparam>
        public void Show<T>() where T : UserControl, ICustomWindow
        {
            //如果窗口存在，显示窗口
            if (_window != null && _window.IsVisible)
            {
                //设置窗口处于最上层
                _window.Topmost = true;
                _window.Show();
                _window.Topmost = false;
                _window.Focus();
                return;
            }
            ICustomWindow view = SingletonRegistry.GetView<T>();
            _window.Width = _width * (int)view.Size;
            _window.Height = _height * (int)view.Size;
            //窗口居中
            CenterToScreenFix();
            _window.Title = view.Title;
            ContentView = (UserControl)view;
            //窗口打开前执行
            if (ContentView.DataContext is IHandle handle)
            {
                handle.Load();
            }
            _window.Topmost = true;
            _window.Show();
            _window.Topmost = false;
            _window.Focus();
            LogManager.GetInstance().Log(ELogType.Operation, _window.Title + "窗口打开");
        }

        /// <summary>
        /// 单例窗口隐藏
        /// </summary>
        public void HideWindow()
        {
            _window.Hide();
            if (ContentView.DataContext is IHandle handle)
            {
                handle.Unload();
            }
        }

        /// <summary>
        /// 单例窗口关闭
        /// </summary>
        public void CloseWindow()
        {
            _window.Exit();
        }

        /// <summary>
        /// 参数window关闭
        /// </summary>
        public void CloseDialog()
        {
            _dialogWindow.Close();
            GC.Collect();
        }

        private void CenterToScreenFix()
        {
            // 获取主屏幕工作区域
            var screenWidth = SystemParameters.PrimaryScreenWidth;
            var screenHeight = SystemParameters.PrimaryScreenHeight;
            var windowWidth = _window.Width;
            var windowHeight = _window.Height;

            _window.Left = (screenWidth - windowWidth) / 2;
            _window.Top = (screenHeight - windowHeight) / 2;
        }
    }
}
