using HandyControl.Tools.Extension;
using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.MotionControl;
using IModule.FDLPT.PLC;
using IModule.FDLPT.View;
using LiveChartsCore.SkiaSharpView;
using Master.Core.Extensions;
using Master.Core.Module;
using Microsoft.IdentityModel.Logging;
using SqlSugar;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using Axis = IModule.FDLPT.DBModel.Axis;
using Timer = System.Timers.Timer;

namespace IModule.FDLPT.ViewModel
{
    public partial class AxisControlViewModel : ObservableRecipient, ILoad
    {
        [ObservableProperty]
        private List<Axis> _axes;

        [ObservableProperty]
        private Axis _selectedAxis;
        [ObservableProperty]
        private bool _isCanHome;

        Timer _timer;
        private MotionController _motionController = IPlatformService.Default.GetSingleton<IMotionController, MotionController>();

        public AxisControlViewModel()
        {
            Axes = IPlatformService.Default.GetSingleton<GlobalService>().Axes;
            _timer = new Timer();
            _timer.Interval = CommonInfo.RefreshInterval * 2;
            _timer.Elapsed += _timer_Elapsed;
        }

        #region Command Binding
        [RelayCommand]
        public async Task EnableAsync()
        {
            if (SelectedAxis == null)
            {
                MessageBox.Show("请先选中轴");
                return;
            }
            await _motionController.EnableAsync(SelectedAxis.AxisId);
        }
        [RelayCommand]
        public async Task DisableAsync()
        {
            if (SelectedAxis == null)
            {
                MessageBox.Show("请先选中轴");
                return;
            }
            await _motionController.DisableAsync(SelectedAxis.AxisId);
        }
        [RelayCommand]
        public async Task HomeAsync()
        {
            if (SelectedAxis == null)
            {
                MessageBox.Show("请先选中轴");
                return;
            }
            await _motionController.HomeAsync(SelectedAxis.AxisId); 
        }
        [RelayCommand]
        public async Task ResetAsync()
        {
            if (SelectedAxis == null)
            {
                MessageBox.Show("请先选中轴");
                return;
            }
            await _motionController.ResetAsync(SelectedAxis.AxisId);
        }
        [RelayCommand]
        public async Task StopAsync()
        {
            if (SelectedAxis == null)
            {
                MessageBox.Show("请先选中轴");
                return;
            }
            await _motionController.StopAsync(SelectedAxis.AxisId);
        }
        [RelayCommand]
        public async Task SetAxisParam()
        {
            if (SelectedAxis == null)
            {
                MessageBox.Show("请先选中轴");
                return;
            }
            AxisParam param = new AxisParam();
            param.Speed = SelectedAxis.Speed;
            param.Position = SelectedAxis.Position;
            param.Compensation = SelectedAxis.Compensation;

            await _motionController.UpdateAxisParamAsync(SelectedAxis, param);
        }
        public async Task JogPositiveAsync(bool status)
        {
            if (SelectedAxis == null)
            {
                MessageBox.Show("请先选中轴");
                return;
            }
            if (status)
            {
                await _motionController.SetSpeedAsync(SelectedAxis.AxisId, SelectedAxis.Speed);
            }
            await _motionController.JogPositiveAsync(SelectedAxis.AxisId, status);
        }
        public async Task JogNegativeAsync(bool status)
        {
            if (SelectedAxis == null)
            {
                MessageBox.Show("请先选中轴");
                return;
            }
            if (status)
            {
                await _motionController.SetSpeedAsync(SelectedAxis.AxisId, SelectedAxis.Speed);
            }
            await _motionController.JogNegativeAsync(SelectedAxis.AxisId, status);
        }
        [RelayCommand]
        public async Task AbsoluteMoveAsync()
        {
            if (SelectedAxis == null)
            {
                MessageBox.Show("请先选中轴");
                return;
            }
            await _motionController.AbsoluteMoveAsync(SelectedAxis.AxisId, SelectedAxis.Position, SelectedAxis.Speed); 

        }
        [RelayCommand]
        public async Task RelativeMoveAsync()
        {
            if (SelectedAxis == null)
            {
                MessageBox.Show("请先选中轴");
                return;
            }
            await _motionController.RelativeMoveAsync(SelectedAxis.AxisId, SelectedAxis.Position, SelectedAxis.Speed);
        }

        /// <summary>
        /// 关闭窗口
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            _timer.Stop();
            HelperWindowModel.GetInstance().HideWindow();
        }

        public async void PreLoad()
        {
            List<Task> tasks = new List<Task>();
            foreach (var axis in Axes)
            {
                tasks.Add(_motionController.UpdateAxisParamAsync(axis));
            }
            await Task.WhenAll(tasks);
            _timer.Start();
        }

        private async void _timer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            try
            {
                List<Task> tasks = new List<Task>();
                //Stopwatch sw = new Stopwatch();
                //sw.Start();
                foreach (var axis in Axes)
                {
                    tasks.Add(_motionController.UpdateAxisStatusAsync(axis));
                }
                await Task.WhenAll(tasks);
                //Debug.WriteLine(sw.ElapsedMilliseconds);
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().LogError(ex.Message);
            }
        }
        #endregion
    }
}
