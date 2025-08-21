using HalconDotNet;
using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.MotionControl;
using IModule.FDLPT.PLC;
using IModule.FDLPT.View;
using Master.Core;
using Master.Core.Extensions;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace IModule.FDLPT.ViewModel
{
    public partial class TableOpertionViewModel : ObservableRecipient, ILoad
    {
        [ObservableProperty]
        TableParameter _tableParameter;
        [ObservableProperty]
        private bool _leftVacuumStatus;
        [ObservableProperty]
        private bool _rightVacuumStatus;
        [ObservableProperty]
        private bool _lightStatus;
        [ObservableProperty]
        private bool _tableStatus;
        [ObservableProperty]
        private bool _leftValveStatus;
        [ObservableProperty]
        private bool _rightValveStatus;

        private TableId _pos;
        //是否需要复位卷纸
        private bool _isNeedReset;
        private IPLCOperation _plc = IPlatformService.Default.GetSingleton<IPLCOperation>();
        private MotionController _motion = IPlatformService.Default.GetSingleton<IMotionController, MotionController>();

        public TableOpertionViewModel()
        {
            WeakReferenceMessenger.Default.Register<string, string>(this, "TableClick", OnTableInfoChanged);
        }

        /// <summary>
        /// 点击的台面变化通知
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="pos"></param>
        public void OnTableInfoChanged(object sender, string pos)
        {
            if (int.TryParse(pos, out int _))
            {
                _pos = Enum.GetValues<TableId>().FirstOrDefault(o => o.GetDescription() == pos);
            }
            else
            {
                _pos = Enum.Parse<TableId>(pos);
                pos = _pos.GetDescription();
            }
            TableParameter = SqlSugarHelper.DB.Queryable<TableParameter>().Where(o => o.Id == _pos).Single() ?? new TableParameter();
            TableParameter.Id = _pos;

            LogManager.GetInstance().Log(ELogType.Operation, "台盘{0}被点击", pos);
            HelperWindowModel.GetInstance().Show<TableOpertionView>($"台盘{pos}", Model.ECustomWindowSize.M);
        }

        #region Binding Command
        /// <summary>
        /// 更换卷纸
        /// </summary>
        [RelayCommand]
        public async Task ReplacePaper()
        {
            (await _plc.WriteAsync<bool>(PLCLabel.GetTableLabel("更换卷纸", _pos), true)).Check("更换卷纸");
        }
        /// <summary>
        /// 进纸
        /// </summary>
        public async Task ForwardPaper(bool status)
        {
            (await _plc.WriteAsync<bool>(PLCLabel.GetTableLabel("进纸", _pos), status)).Check($"进纸{status}", false);
        }
        /// <summary>
        /// 退纸
        /// </summary>
        public async Task BackPaper(bool status)
        {
            (await _plc.WriteAsync<bool>(PLCLabel.GetTableLabel("退纸", _pos), status)).Check($"退纸{status}", false);
        }
        /// <summary>
        /// 卷纸复位
        /// </summary>
        [RelayCommand]
        public async Task ResetPaper()
        {
            (await _plc.WriteAsync<bool>(PLCLabel.GetTableLabel("卷纸复位", _pos), true)).Check("卷纸复位");
        }
        /// <summary>
        /// 进一段纸
        /// </summary>
        [RelayCommand]
        public async Task ForwardExcerptParper()
        {
            (await _plc.WriteAsync<bool>(PLCLabel.GetTableLabel("进一段纸", _pos), true)).Check("进一段纸");
        }
        /// <summary>
        /// 切换左侧真空状态
        /// </summary>
        [RelayCommand]
        public async Task SwitchLeftVacuum()
        {
            (await _motion.SetTableVacuumAsync(_pos, TableSide.Left)).Check("左侧真空");
            LeftVacuumStatus = !LeftVacuumStatus;
        }
        /// <summary>
        /// 切换右侧真空状态
        /// </summary>
        [RelayCommand]
        public async Task SwitchRightVacuum()
        {
            (await _motion.SetTableVacuumAsync(_pos, TableSide.Right)).Check("右侧真空");
            RightVacuumStatus = !RightVacuumStatus;
        }
        /// <summary>
        /// 切换灯状态
        /// </summary>
        [RelayCommand]
        public async Task SwitchLight()
        {
            (await _motion.SetTableLightAsync(_pos)).Check("开台面光源"); // 1打开0关闭
            LightStatus = !LightStatus;
        }
        /// <summary>
        /// 切换台盘禁用状态
        /// </summary>
        [RelayCommand]
        public async Task SwitchTable()
        {
            (await _plc.WriteAsync(PLCLabel.GetTableLabel("禁用", _pos), !TableStatus)).Check("禁用");
            TableStatus = !TableStatus;
        }
        /// <summary>
        /// 切换台盘左侧大小气状态
        /// </summary>
        [RelayCommand]
        public async Task SwitchLeftValve()
        {
            (await _plc.WriteAsync(PLCLabel.GetTableLabel("大小气", _pos).Build("[", ((int)TableSide.Left + 1).ToString(), "]"), true)).Check("大小气");
            LeftValveStatus = !LeftValveStatus;
        }
        /// <summary>
        /// 切换台盘右侧大小气状态
        /// </summary>
        [RelayCommand]
        public async Task SwitchRightValve()
        {
            (await _plc.WriteAsync(PLCLabel.GetTableLabel("大小气", _pos).Build("[", ((int)TableSide.Right + 1).ToString(), "]"), true)).Check("大小气");
            RightValveStatus = !RightValveStatus;
        }

        [RelayCommand]
        public async Task ReadParamFromPLC()
        {
            var task1 = _motion.GetTableVacuumStatusAysnc(_pos, TableSide.Left);
            var task2 = _motion.GetTableVacuumStatusAysnc(_pos, TableSide.Right);
            var task3 = _plc.ReadAsync<bool>(PLCLabel.GetLightStatusLabel(_pos));
            var task4 = _plc.ReadAsync<bool>(PLCLabel.GetValveStatusLabel(_pos, TableSide.Left));
            var task5 = _plc.ReadAsync<bool>(PLCLabel.GetValveStatusLabel(_pos, TableSide.Right));
            var task6 = _plc.ReadAsync<bool>(PLCLabel.GetTableLabel("禁用", _pos));
            var task7 = ((CIP)_plc).ReadStructAsync<TableParameter>(PLCLabel.BuildLabel(PLCLabel.Turntable_Param_Struct, "[", _pos.GetDescription(), "]"), TableParameter);

            var task8 = _plc.ReadAsync<float>(PLCLabel.GetTableLabel("内轴当前卷径", _pos));
            var task9 = _plc.ReadAsync<float>(PLCLabel.GetTableLabel("外轴当前卷径", _pos));
            
            await Task.WhenAll(task1, task2, task3, task4, task5, task6, task7, task8, task9);

            //读取IO中状态
            LeftVacuumStatus = task1.Result.Content;
            RightVacuumStatus = task2.Result.Content;
            LightStatus = task3.Result.Content;
            LeftValveStatus = task4.Result.Content;
            RightValveStatus = task5.Result.Content;
            TableStatus = task6.Result.Content;

            task7.Result.Check("台面参数");

            TableParameter.FrontAxis = task8.Result.Content;
            TableParameter.RearAxis = task9.Result.Content;

            SqlSugarHelper.DB.Storageable(TableParameter).ExecuteCommand();
        }
        [RelayCommand]
        public async Task WriteParamToPLC()
        {
            //保存参数
            SqlSugarHelper.DB.Storageable<TableParameter>(TableParameter).ExecuteCommand();

            (await ((CIP)_plc).WriteStructAsync<TableParameter>(PLCLabel.BuildLabel(PLCLabel.Turntable_Param_Struct, "[", _pos.GetDescription(), "]"), TableParameter)).Check($"台面参数{_pos.GetDescription()}写入");
        }
        [RelayCommand]
        public void Exit()
        {
            if (_isNeedReset)
            {
                MessageBox.Show("需要复位卷纸");
                return;
            }
            HelperWindowModel.GetInstance().HideWindow();
        }

        public async void PreLoad()
        {
            await ReadParamFromPLC();
        }


        #endregion
    }
}
