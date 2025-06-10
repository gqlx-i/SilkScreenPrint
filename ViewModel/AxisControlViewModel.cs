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
    public partial class AxisControlViewModel : ObservableRecipient, IHandle
    {
        [ObservableProperty]
        private List<Axis> _axes;

        [ObservableProperty]
        private Axis _selectedAxis;

        Timer _timer;
        private MotionController _motionController = IPlatformService.Default.GetSingleton<IMotionController, MotionController>();

        public AxisControlViewModel()
        {
            Axes = IPlatformService.Default.GetSingleton<GlobalService>().Axes;
            _timer = new Timer();
            _timer.Interval = 1000 * 1;
            _timer.Elapsed += _timer_Elapsed;
        }

        #region Command Binding
        [RelayCommand]
        public void Enable()
        {
            if (SelectedAxis == null)
            {
                MessageBox.Show("请先选中轴");
                return;
            }
            _motionController.Enable(SelectedAxis.AxisId);
        }
        [RelayCommand]
        public void Disable()
        {
            if (SelectedAxis == null)
            {
                MessageBox.Show("请先选中轴");
                return;
            }
            _motionController.Disable(SelectedAxis.AxisId);
        }
        [RelayCommand]
        public void Home()
        {
            _motionController.Home(SelectedAxis.AxisId);
        }
        [RelayCommand]
        public void Reset()
        {
            _motionController.Reset(SelectedAxis.AxisId);
        }
        [RelayCommand]
        public void Stop()
        {
            _motionController.Stop(SelectedAxis.AxisId);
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
                _motionController.SetJogSpeed(SelectedAxis.AxisId, SelectedAxis.JogSpeed);
            }
            await _motionController.JogPositiveAsync(SelectedAxis.AxisId, status);
        }
        public async Task JogNegativeAsync(bool status)
        {
            if (status)
            {
                _motionController.SetJogSpeed(SelectedAxis.AxisId, SelectedAxis.JogSpeed);
            }
            await _motionController.JogNegativeAsync(SelectedAxis.AxisId, status);
        }
        [RelayCommand]
        public async void AbsoluteMoveAsync()
        {
            await _motionController.AbsoluteMoveAsync(SelectedAxis.AxisId, SelectedAxis.AbsolutePosition, SelectedAxis.MoveSpeed);
        }
        [RelayCommand]
        public async void RelativeMoveAsync()
        {
            await _motionController.RelativeMoveAsync(SelectedAxis.AxisId, SelectedAxis.RelativeDistance, SelectedAxis.MoveSpeed);
        }
        [RelayCommand]
        public async void MoveToPositionAsync()
        {
            var id = SelectedAxis.SelectedAxisPosition.Id % (SelectedAxis.AxisId * 10000);
            await _motionController.AbsoluteMoveAsync(SelectedAxis.AxisId, SelectedAxis.SelectedAxisPosition.Position, SelectedAxis.SelectedAxisPosition.Velocity, (short)id);
        }

        [RelayCommand]
        public async void AddPositionAsync()
        {

            var axisPosition = new AxisPosition()
            {
                Id = SelectedAxis.AxisPositions.Select(o => o.Id).Max() + 1,
                AxisId = SelectedAxis.AxisId
            };

            var res = await HelperWindowModel.GetInstance().ShowDialog<ModifyAxisPositionView, AxisPosition>("新建点位", ECustomWindowSize.S, new ModifyAxisPositionViewModel(axisPosition));
            if (res.IsConfirmed)
            {
                //数据库中添加
                SqlSugarHelper.DB.Insertable<AxisPosition>(res.Result).ExecuteCommand();
                //集合中添加
                SelectedAxis.AxisPositions.Add(res.Result);
            }
        }
        [RelayCommand]
        public async void ModifyPositionAsync()
        {
            if (SelectedAxis == null || SelectedAxis.SelectedAxisPosition == null)
            {
                MessageBox.Show("请先选中轴或点位");
                return;
            }
            var axisPosition = new AxisPosition()
            {
                Id = SelectedAxis.SelectedAxisPosition.Id,
                AxisId = SelectedAxis.AxisId,
                Name = SelectedAxis.SelectedAxisPosition.Name,
                Position = SelectedAxis.SelectedAxisPosition.Position,
                Velocity = SelectedAxis.SelectedAxisPosition.Velocity,
                Tolerance = SelectedAxis.SelectedAxisPosition.Tolerance
            };
            var res = await HelperWindowModel.GetInstance().ShowDialog<ModifyAxisPositionView, AxisPosition>("修改点位", ECustomWindowSize.S, new ModifyAxisPositionViewModel(axisPosition));
            if (res.IsConfirmed)
            {
                SqlSugarHelper.DB.Updateable<AxisPosition>(res.Result).Where(o => o.Id == res.Result.Id).ExecuteCommand();
                int index = SelectedAxis.AxisPositions.ToList().FindIndex(o => o.Id == res.Result.Id);
                SelectedAxis.AxisPositions[index] = res.Result;
            }
        }

        [RelayCommand]
        public void DeletePosition()
        {
            if (SelectedAxis.SelectedAxisPosition != null)
            {
                SqlSugarHelper.DB.Deleteable<AxisPosition>().Where(o => o.Id == SelectedAxis.SelectedAxisPosition.Id).ExecuteCommand();
                SelectedAxis.AxisPositions.Remove(SelectedAxis.SelectedAxisPosition);
            }
            else
            {
                MessageBox.Show("请先选中需要删除的点位");
            }
        }

        /// <summary>
        /// 关闭窗口
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }

        public void Load()
        {
            _timer.Start();
        }

        private async void _timer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            try
            {
                //Stopwatch sw = new Stopwatch();
                //sw.Start();
                foreach (var item in Axes)
                {
                    //使能状态
                    var enable = _motionController.GetIsEnabledAsync(item.AxisId);

                    //正负限位状态
                    var status = _motionController.GetLimitStatusAsync(item.AxisId);

                    //回零状态
                    //解析轴参数中的homed
                    var homed = _motionController.GetIsHomedAsync(item.AxisId);

                    //当前位置
                    var pos = _motionController.GetCurrentPositionAsync(item.AxisId);

                    //当前速度
                    var speed = _motionController.GetCururentSpeedAsync(item.AxisId);

                    await Task.WhenAll(enable, status, homed, pos, speed).WaitAsync(TimeSpan.FromMilliseconds(800));

                    item.IsEnabled = enable.Result.GetValue();
                    item.IsHomed = homed.Result.GetValue();
                    item.IsPositiveLimit = status.Result.Content2;
                    item.IsNegativeLimit = status.Result.Content1;
                    item.CurrentPosition = pos.Result.GetValue();
                    item.CurrentSpeed = speed.Result.GetValue();
                }
                //sw.Stop();
                //Debug.WriteLine(sw.ElapsedMilliseconds);
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().LogError(ex.Message);
            }
        }

        public void Unload()
        {
            _timer.Stop();
        }
        #endregion
    }
}
