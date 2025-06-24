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
        private OPC _plc = IPlatformService.Default.GetSingleton<OPC>();

        public TableOpertionViewModel()
        {
            WeakReferenceMessenger.Default.Register<string, string>(this, "TableClick", OnTableInfoChanged);
            //List<PLCDataInfo> dataInfos = new List<PLCDataInfo>();
            //dataInfos.Add(new PLCDataInfo("", 0, 1, GetDisplayName(nameof(LeftVacuumStatus))));
            //dataInfos.Add(new PLCDataInfo("", 0, 1, GetDisplayName(nameof(RightVacuumStatus))));
            //dataInfos.Add(new PLCDataInfo("", 0, 1, GetDisplayName(nameof(InProductValveStatus))));
            //dataInfos.Add(new PLCDataInfo("", 0, 1, GetDisplayName(nameof(LightStatus))));
            //dataInfos.Add(new PLCDataInfo("", 0, 1, GetDisplayName(nameof(TableStatus))));
            //PLCArrayMonitor<bool> monitor = new PLCArrayMonitor<bool>(dataInfos, ((EIP)IPlatformService.Default.GetSingleton<OPC>()).OperationId);
            //monitor.ValueChanged += Monitor_ValueChanged;
            //if (!CommonInfo.Demo)
            //{
            //    monitor.Start();
            //}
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
            HelperWindowModel.GetInstance().Show<TableOpertionView>($"台盘{pos}", Model.ECustomWindowSize.S);
        }

        #region Binding Command
        /// <summary>
        /// 更换卷纸
        /// </summary>
        [RelayCommand]
        public void ReplacePaper()
        {
            _isNeedReset = true;
            var tag = _plc.GetTagInfoByGroup("Paper")[(int)_pos];
            _plc.Write<float>(tag.Members[9].TT, 1f).Check("更换卷纸");
        }
        /// <summary>
        /// 进纸
        /// </summary>
        [RelayCommand]
        public void ForwardPaper()
        {
            var tag = _plc.GetTagInfoByGroup("Paper")[(int)_pos];
            _plc.Write<float>(tag.Members[10].TT, 1f).Check("进纸");
        }
        /// <summary>
        /// 退纸
        /// </summary>
        [RelayCommand]
        public void BackPaper()
        {
            var tag = _plc.GetTagInfoByGroup("Paper")[(int)_pos];
            _plc.Write<float>(tag.Members[11].TT, 1f).Check("退纸");
        }
        /// <summary>
        /// 卷纸复位
        /// </summary>
        [RelayCommand]
        public void ResetPaper()
        {
            _isNeedReset = false;
            var tag = _plc.GetTagInfoByGroup("Paper")[(int)_pos];
            _plc.Write<float>(tag.Members[12].TT, 1f).Check("卷纸复位");
        }
        /// <summary>
        /// 进一段纸
        /// </summary>
        [RelayCommand]
        public void ForwardExcerptParper()
        {
            var tag = _plc.GetTagInfoByGroup("Paper")[(int)_pos];
            _plc.Write<float>(tag.Members[13].TT, 1f).Check("进一段纸");
        }
        /// <summary>
        /// 切换左侧真空状态
        /// </summary>
        [RelayCommand]
        public void SwitchLeftVacuum()
        {
            var tag = _plc.GetTagInfoByGroup("Paper")[(int)_pos];
            _plc.Write<float>(tag.Members[14].TT, TableParameter.LeftVacuumStatus ? 2f : 1f).Check("切换左侧真空状态");
            TableParameter.LeftVacuumStatus = !TableParameter.LeftVacuumStatus;
        }
        /// <summary>
        /// 切换右侧真空状态
        /// </summary>
        [RelayCommand]
        public void SwitchRightVacuum()
        {
            var tag = _plc.GetTagInfoByGroup("Paper")[(int)_pos];
            _plc.Write<float>(tag.Members[15].TT, TableParameter.RightVacuumStatus ? 2f : 1f).Check("切换右侧真空状态");
            TableParameter.RightVacuumStatus = !TableParameter.RightVacuumStatus;
        }
        /// <summary>
        /// 切换灯状态
        /// </summary>
        [RelayCommand]
        public void SwitchLight()
        {
            var tag = _plc.GetTagInfoByGroup("Paper")[(int)_pos];
            _plc.Write<float>(tag.Members[16].TT, TableParameter.LightStatus ? 0f : 1f).Check("切换灯状态");
            TableParameter.LightStatus = !TableParameter.LightStatus;
        }
        /// <summary>
        /// 切换台盘禁用状态
        /// </summary>
        [RelayCommand]
        public void SwitchTable()
        {
            var tag = _plc.GetTagInfoByGroup("Paper")[(int)_pos];
            _plc.Write<float>(tag.Members[17].TT, TableParameter.TableStatus ? 0f : 1f).Check("切换台盘禁用状态");
            TableParameter.TableStatus = !TableParameter.TableStatus;
        }

        [RelayCommand]
        public void ReadParamFromPLC()
        {
            var tag = _plc.GetTagInfoByGroup("Paper")[(int)_pos];
            var datas = ((OPC)_plc).ReadArray<float>(tag.TT).GetValue();
            if (datas != null)
            {
                TableParameter.LRadius = datas[0];
                TableParameter.SRadius = datas[1];
                TableParameter.InProductDistance = datas[2];
                TableParameter.InExcerptParperDistance = datas[3];
                TableParameter.TakeImageDelay = datas[4];
                TableParameter.CloseVacuumDelay = datas[5];
                TableParameter.FrontAxis = datas[6];
                TableParameter.RearAxis = datas[7];
                TableParameter.ReplacePaperThreshold = datas[8];

                TableParameter.LeftVacuumStatus = datas[14] != 2;
                TableParameter.RightVacuumStatus = datas[15] != 2;
                TableParameter.LightStatus = datas[16] != 0;
                TableParameter.TableStatus = datas[17] != 0; //  不为1为启用状态
            }
        }
        [RelayCommand]
        public void WriteParamToPLC()
        {
            //保存参数
            SqlSugarHelper.DB.Storageable<TableParameter>(TableParameter).ExecuteCommand();

            var tag = _plc.GetTagInfoByGroup("Paper")[(int)_pos];
            var datas = new float[tag.ElemenCount];
            if (datas != null)
            {
                datas[0] = (float)TableParameter.LRadius;
                datas[1] = (float)TableParameter.SRadius;
                datas[2] = (float)TableParameter.InProductDistance;
                datas[3] = (float)TableParameter.InExcerptParperDistance;
                datas[4] = (float)TableParameter.TakeImageDelay;
                datas[5] = (float)TableParameter.CloseVacuumDelay;
                datas[6] = (float)TableParameter.FrontAxis;
                datas[7] = (float)TableParameter.RearAxis;
                datas[8] = (float)TableParameter.ReplacePaperThreshold;

                datas[14] = TableParameter.LeftVacuumStatus ? 1 : 2;    //1吸2破
                datas[15] = TableParameter.RightVacuumStatus ? 1 : 2;   //1吸2破
                datas[16] = TableParameter.LightStatus ? 1 : 0;   // 1打开0关闭
                datas[17] = TableParameter.TableStatus ? 1 : 0;   // 0启用1禁用
            }
            ((OPC)_plc).WriteArray<float>(tag.TT, datas.ToArray()).Check("卷纸参数");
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
