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
        partial void OnSelectedAxisChanged(Axis value)
        {
            IsCanHome = value.AxisId < (int)EAxisName.CV1_A || value.AxisId > (int)EAxisName.DReelOut;
        }
        [ObservableProperty]
        private bool _isCanHome;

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
            if (SelectedAxis == null)
            {
                MessageBox.Show("请先选中轴");
                return;
            }
            _motionController.Home(SelectedAxis.AxisId); 
        }
        [RelayCommand]
        public void Reset()
        {
            if (SelectedAxis == null)
            {
                MessageBox.Show("请先选中轴");
                return;
            }
            _motionController.Reset(SelectedAxis.AxisId);
        }
        [RelayCommand]
        public void Stop()
        {
            if (SelectedAxis == null)
            {
                MessageBox.Show("请先选中轴");
                return;
            }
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
        public async Task AbsoluteMoveAsync()
        {
            if (SelectedAxis == null)
            {
                MessageBox.Show("请先选中轴");
                return;
            }
            await _motionController.AbsoluteMoveAsync(SelectedAxis.AxisId, SelectedAxis.AbsolutePosition, SelectedAxis.MoveSpeed); 

        }
        [RelayCommand]
        public async Task RelativeMoveAsync()
        {
            if (SelectedAxis == null)
            {
                MessageBox.Show("请先选中轴");
                return;
            }
            await _motionController.RelativeMoveAsync(SelectedAxis.AxisId, SelectedAxis.RelativeDistance, SelectedAxis.MoveSpeed);
        }
        [RelayCommand]
        public async Task MoveToPositionAsync(object param)
        {
            if (!(param is string posName))
            {
                MessageBox.Show("请确认参数");
                return;
            }
            if (SelectedAxis == null)
            {
                MessageBox.Show("请先选中轴");
                return;
            }
            if (SelectedAxis.SelectedAxisPosition == null)
            {
                MessageBox.Show("请先选中轴点位");
                return;
            }
            await _motionController.MoveToAxisPostion(SelectedAxis.AxisName, posName);
        }

        [RelayCommand]
        public async Task AddPositionAsync()
        {
            if (SelectedAxis == null)
            {
                MessageBox.Show("请先选中轴");
                return;
            }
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
        public async Task ModifyPositionAsync()
        {
            if (SelectedAxis == null)
            {
                MessageBox.Show("请先选中轴");
                return;
            }
            if (SelectedAxis.SelectedAxisPosition == null)
            {
                MessageBox.Show("请先选中轴点位");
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
            if (SelectedAxis == null)
            {
                MessageBox.Show("请先选中轴");
                return;
            }
            if (SelectedAxis.SelectedAxisPosition == null)
            {
                MessageBox.Show("请先选中轴点位");
                return;
            }
            SqlSugarHelper.DB.Deleteable<AxisPosition>().Where(o => o.Id == SelectedAxis.SelectedAxisPosition.Id).ExecuteCommand();
            SelectedAxis.AxisPositions.Remove(SelectedAxis.SelectedAxisPosition);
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

        public void PreLoad()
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
        #endregion
    }
}
