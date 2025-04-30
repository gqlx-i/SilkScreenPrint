using HandyControl.Tools.Extension;
using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Model;
using IModule.FDLPT.MotionControl;
using IModule.FDLPT.View;
using Master.Core.Extensions;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace IModule.FDLPT.ViewModel
{
    public partial class AxisControlViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private List<Axis> _axes;

        [ObservableProperty]
        private Axis _selectedAxis;
        private MotionController _motionController;

        public AxisControlViewModel()
        {
            //禁止在构造函数中初始化AxisPositions（子集合）,否则导航查询拿不到子集合。
            //为了使用ObservableCollection,必须加ToList();
            Axes = SqlSugarHelper.DB.Queryable<Axis>().Includes(t => t.AxisPositions.ToList()).ToList();
            //Axes = SqlSugarHelper.DB.Queryable<Axis>().ToList();
            //foreach (Axis axis in Axes)
            //{
            //    var positions = SqlSugarHelper.DB.Queryable<AxisPosition>().Where(o => o.AxisId == axis.AxisId).ToList();
            //    axis.AxisPositions = new ObservableCollection<AxisPosition>(positions);
            //}
            //当查询到的集合与现有轴数量不符时重新添加轴
            if (Axes.Count != Enum.GetValues<EAxisName>().Length)
            {
                Axes = new List<Axis>();
                //清空表
                SqlSugarHelper.DB.DbMaintenance.TruncateTable("Axis");
                SqlSugarHelper.DB.DbMaintenance.TruncateTable("AxisPosition");
                foreach (var item in Enum.GetValues<EAxisName>())
                {
                    Axis axis = new Axis();
                    axis.AxisPositions = new ObservableCollection<AxisPosition>();
                    axis.AxisId = (int)item;
                    axis.AxisName = item.GetDescription();
                    AxisPosition position = new AxisPosition();
                    position.AxisId = (int)item;
                    position.Id = (int)item * 10000;
                    position.Name = "原点偏移";
                    position.IsInPosition = true;
                    axis.AxisPositions.Add(position);
                    Axes.Add(axis);
                }
                //为了使用ObservableCollection所以不使用导航查询，因为ObservableCollection会找不到主键(更新到5.1.4.188-preview11后可用)
                SqlSugarHelper.DB.InsertNav<Axis>(Axes).Include(z => z.AxisPositions.ToList()).ExecuteCommand();
                //SqlSugarHelper.DB.Insertable(Axes).ExecuteCommand();
                //foreach (var item in Axes)
                //{
                //    SqlSugarHelper.DB.Insertable<AxisPosition>(item.AxisPositions).ExecuteCommand();
                //}
            }
        }

        #region Command Binding
        [RelayCommand]
        public void Enable()
        {
            _motionController.EnableAsync(SelectedAxis.AxisId);
        }
        [RelayCommand]
        public void Disable()
        {
            _motionController.DisableAsync(SelectedAxis.AxisId);
        }
        [RelayCommand]
        public void Home()
        {
            _motionController.HomeAsync(SelectedAxis.AxisId);
        }
        [RelayCommand]
        public void Stop()
        {
            _motionController.StopAsync(SelectedAxis.AxisId);
        }
        [RelayCommand]
        public void JogPositive()
        {
            _motionController.JogPositiveAsync(SelectedAxis.AxisId, SelectedAxis.JogSpeed);
        }
        [RelayCommand]
        public void JogNegative()
        {
            _motionController.JogNegativeAsync(SelectedAxis.AxisId, SelectedAxis.JogSpeed);
        }
        [RelayCommand]
        public void AbsoluteMove()
        {
            _motionController.AbsoluteMoveAsync(SelectedAxis.AxisId, SelectedAxis.AbsolutePosition, SelectedAxis.MoveSpeed);
        }
        [RelayCommand]
        public void RelativeMove()
        {
            _motionController.RelativeMoveAsync(SelectedAxis.AxisId, SelectedAxis.RelativeDistance, SelectedAxis.MoveSpeed);
        }
        [RelayCommand]
        public void MoveToPosition()
        {
            _motionController.AbsoluteMoveAsync(SelectedAxis.AxisId, SelectedAxis.SelectedAxisPosition.Position, SelectedAxis.SelectedAxisPosition.Velocity);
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
        #endregion
    }
}
