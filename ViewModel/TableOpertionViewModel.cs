using HalconDotNet;
using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using IModule.FDLPT.View;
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
    public partial class TableOpertionViewModel : ObservableRecipientWithLog, ILoad
    {
        [ObservableProperty]
        TableParameter _tableParameter;

        private TableId _pos;
        //是否需要复位卷纸
        private bool _isNeedReset;
        private IPLCOperation _plc = IPlatformService.Default.GetSingleton<IPLCOperation>();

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
            await _plc.WriteAsync<bool>(PLCLabel.GetTableLabel("更换卷纸", _pos), true);
        }
        /// <summary>
        /// 进纸
        /// </summary>
        [RelayCommand]
        public async Task ForwardPaper()
        {
            await _plc.WriteAsync<bool>(PLCLabel.GetTableLabel("进纸", _pos), true);
        }
        /// <summary>
        /// 退纸
        /// </summary>
        [RelayCommand]
        public async Task BackPaper()
        {
            await _plc.WriteAsync<bool>(PLCLabel.GetTableLabel("退纸", _pos), true);
        }
        /// <summary>
        /// 卷纸复位
        /// </summary>
        [RelayCommand]
        public async Task ResetPaper()
        {
            await _plc.WriteAsync<bool>(PLCLabel.GetTableLabel("卷纸复位", _pos), true);
        }
        /// <summary>
        /// 进一段纸
        /// </summary>
        [RelayCommand]
        public async Task ForwardExcerptParper()
        {
            await _plc.WriteAsync<bool>(PLCLabel.GetTableLabel("进一段纸", _pos), true);
        }
        /// <summary>
        /// 切换左侧真空状态
        /// </summary>
        [RelayCommand]
        public async Task SwitchLeftVacuum()
        {
            TableParameter.LeftVacuumStatus = !TableParameter.LeftVacuumStatus;
            string label;
            //破真空
            label = PLCLabel.GetVacuumLabel(_pos, TableSide.Left, false);
            Task close = _plc.WriteAsync(label, !TableParameter.LeftVacuumStatus);
            //吸真空
            label = PLCLabel.GetVacuumLabel(_pos, TableSide.Left, true);
            Task open = _plc.WriteAsync(label, TableParameter.LeftVacuumStatus);
            await Task.WhenAll(close, open);
            //if (TableParameter.LeftVacuumStatus)
            //{
            //    //破真空false
            //    label = PLCLabel.GetVacuumLabel(_pos, TableSide.Left, false);
            //    Task close = _plc.WriteAsync(label, !TableParameter.LeftVacuumStatus);
            //    //吸真空On
            //    label = PLCLabel.GetVacuumLabel(_pos, TableSide.Left, true);
            //    Task open = _plc.WriteAsync(label, TableParameter.LeftVacuumStatus);
            //    await Task.WhenAll(close, open);
            //}
            //else
            //{
            //    //吸真空false
            //    label = PLCLabel.GetVacuumLabel(_pos, TableSide.Left, false);
            //    Task close = _plc.WriteAsync(label, true);
            //    //破真空On
            //    label = PLCLabel.GetVacuumLabel(_pos, TableSide.Left, true);
            //    Task open = _plc.WriteAsync(label, false);
            //    await Task.WhenAll(close, open);
            //}
        }
        /// <summary>
        /// 切换右侧真空状态
        /// </summary>
        [RelayCommand]
        public async Task SwitchRightVacuum()
        {
            TableParameter.RightVacuumStatus = !TableParameter.RightVacuumStatus;
            string label;
            //破真空
            label = PLCLabel.GetVacuumLabel(_pos, TableSide.Left, false);
            Task close = _plc.WriteAsync(label, !TableParameter.RightVacuumStatus);
            //吸真空
            label = PLCLabel.GetVacuumLabel(_pos, TableSide.Left, true);
            Task open = _plc.WriteAsync(label, TableParameter.RightVacuumStatus);
            await Task.WhenAll(close, open);
        }
        /// <summary>
        /// 切换灯状态
        /// </summary>
        [RelayCommand]
        public async Task SwitchLight()
        {
            MessageBox.Show("未实现");
            await _plc.WriteAsync("开台面光源", TableParameter.LightStatus); // 1打开0关闭
        }
        /// <summary>
        /// 切换台盘禁用状态
        /// </summary>
        [RelayCommand]
        public async Task SwitchTable()
        {
            await _plc.WriteAsync(PLCLabel.GetTableLabel("禁用", _pos), TableParameter.TableStatus);
        }

        [RelayCommand]
        public async Task ReadParamFromPLC()
        {
            var op = await ((CIP)_plc).ReadStructAsync<TableParameter>(PLCLabel.BuildLabel(PLCLabel.Turntable_Param_Struct, "[", _pos.GetDescription(), "]"));
            if (op.IsSuccess && op.Content != null)
            {
                TableParameter = op.Content;
            }

            TableParameter.FrontAxis = _plc.Read<float>(PLCLabel.GetTableLabel("内轴当前卷径", _pos)).GetValue();
            TableParameter.RearAxis = _plc.Read<float>(PLCLabel.GetTableLabel("外轴当前卷径", _pos)).GetValue();
            TableParameter.LeftVacuumStatus = false; //1吸2破
            TableParameter.RightVacuumStatus = false;   //1吸2破
            TableParameter.LightStatus = false; // 1打开0关闭
            TableParameter.TableStatus = false;   // 0启用1禁用
        }
        [RelayCommand]
        public async Task WriteParamToPLC()
        {
            //保存参数
            SqlSugarHelper.DB.Storageable<TableParameter>(TableParameter).ExecuteCommand();

            await ((CIP)_plc).WriteStructAsync<TableParameter>(PLCLabel.BuildLabel(PLCLabel.Turntable_Param_Struct, "[", _pos.GetDescription(), "]"), TableParameter);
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

        public void PreLoad()
        {
            ReadParamFromPLC();
        }


        #endregion
    }
}
