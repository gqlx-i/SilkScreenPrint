using HalconDotNet;
using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using IModule.FDLPT.View;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Windows;
using System.Windows.Forms;

namespace IModule.FDLPT.ViewModel
{
    public partial class TableOpertionViewModel : ObservableRecipientWithLog
    {
        [Display(Name = "大径")]
        [ObservableProperty]
        private double _lRadius;
        [Display(Name = "小径")]
        [ObservableProperty]
        private double _sRadius;
        [Display(Name = "进片距离")]
        [ObservableProperty]
        private double _inProductDistance;
        [Display(Name = "进一段纸距离")]
        [ObservableProperty]
        private double _inExcerptParperDistance;
        [Display(Name = "拍照延时")]
        [ObservableProperty]
        private double _takeImageDelay;
        [Display(Name = "破真空延时")]
        [ObservableProperty]
        private double _closeVacuumDelay;
        [Display(Name = "前轴")]
        [ObservableProperty]
        private double _frontAxis;
        [Display(Name = "后轴")]
        [ObservableProperty]
        private double _rearAxis;
        [Display(Name = "更换卷纸阈值")]
        [ObservableProperty]
        private double _replacePaperThreshold;

        [Display(Name = "左侧真空打开")]
        [ObservableProperty]
        private bool _leftVacuumStatus;
        [Display(Name = "右侧真空打开")]
        [ObservableProperty]
        private bool _rightVacuumStatus;
        [Display(Name = "进片阀打开")]
        [ObservableProperty]
        private bool _inProductValveStatus;
        [Display(Name = "灯打开")]
        [ObservableProperty]
        private bool _lightStatus;
        [Display(Name = "台盘禁用")]
        [ObservableProperty]
        private bool _tableStatus;

        private TableId _pos;
        //是否需要复位卷纸
        private bool _isNeedReset;

        public TableOpertionViewModel()
        {
            WeakReferenceMessenger.Default.Register<string, string>(this, "TableClick", OnTableInfoChanged);
            List<PLCDataInfo> dataInfos = new List<PLCDataInfo>();
            dataInfos.Add(new PLCDataInfo("", 0, 1, GetDisplayName(nameof(LeftVacuumStatus))));
            dataInfos.Add(new PLCDataInfo("", 0, 1, GetDisplayName(nameof(RightVacuumStatus))));
            dataInfos.Add(new PLCDataInfo("", 0, 1, GetDisplayName(nameof(InProductValveStatus))));
            dataInfos.Add(new PLCDataInfo("", 0, 1, GetDisplayName(nameof(LightStatus))));
            dataInfos.Add(new PLCDataInfo("", 0, 1, GetDisplayName(nameof(TableStatus))));
            //PLCArrayMonitor<bool> monitor = new PLCArrayMonitor<bool>(dataInfos, ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).OperationId);
            //monitor.ValueChanged += Monitor_ValueChanged;
            //if (!CommonInfo.Demo)
            //{
            //    monitor.Start();
            //}
        }

        private void Monitor_ValueChanged(object? sender, Tuple<string, bool> e)
        {
            if (e.Item1 == nameof(LeftVacuumStatus))
            {
                LeftVacuumStatus = e.Item2;
            }
            else if (e.Item1 == nameof(RightVacuumStatus))
            {
                RightVacuumStatus = e.Item2;
            }
            else if (e.Item1 == nameof(InProductValveStatus))
            {
                InProductValveStatus = e.Item2;
            }
            else if (e.Item1 == nameof(LightStatus))
            {
                LightStatus = e.Item2;
            }
            else if (e.Item1 == nameof(TableStatus))
            {
                TableStatus = e.Item2;
            }
        }

        /// <summary>
        /// 点击的台面变化通知
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="pos"></param>
        public void OnTableInfoChanged(object sender, string pos)
        {
            _pos = Enum.Parse<TableId>(pos);
            LogManager.GetInstance().Log(ELogType.Operation, "台盘{0}被点击", pos);
            HelperWindowModel.GetInstance().Show<TableOpertionView>($"台盘{pos}", Model.ECustomWindowSize.S);
        }

        #region Binding Command
        [RelayCommand]
        public void ReplacePaper()
        {
            _isNeedReset = true;
        }
        [RelayCommand]
        public void ForwardPaper()
        {

        }
        [RelayCommand]
        public void BackPaper()
        {

        }
        [RelayCommand]
        public void ResetPaper()
        {
            _isNeedReset = false;
        }
        [RelayCommand]
        public void ForwardExcerptParper()
        {

        }
        [RelayCommand]
        public void SwitchLeftVacuum()
        {
            LeftVacuumStatus = !LeftVacuumStatus;
        }
        [RelayCommand]
        public void SwitchRightVacuum()
        {
            RightVacuumStatus = !RightVacuumStatus;
        }
        [RelayCommand]
        public void SwitchInProductValve()
        {
            InProductValveStatus = !InProductValveStatus;
        }
        [RelayCommand]
        public void SwitchLight()
        {
            LightStatus = !LightStatus;
        }
        [RelayCommand]
        public void SwitchTable()
        {
            TableStatus = !TableStatus;
        }

        [RelayCommand]
        public void ReadParamFromPLC()
        {
            LRadius = 0;
            SRadius = 0;
            CloseVacuumDelay = 0;
            TakeImageDelay = 0;
            FrontAxis = 0;
            RearAxis = 0;
            InExcerptParperDistance = 0;
            InProductDistance = 0;

            LeftVacuumStatus = false;
            RightVacuumStatus = false;
            LightStatus = false;
            TableStatus = false;
            InProductValveStatus = false;
        }
        [RelayCommand]
        public void WriteParamToPLC()
        {
            LRadius = 1;
            SRadius = 1;
            CloseVacuumDelay = 1;
            TakeImageDelay = 1;
            FrontAxis = 1;
            RearAxis = 1;
            InExcerptParperDistance = 1;
            InProductDistance = 1;

            LeftVacuumStatus = true;
            RightVacuumStatus = true;
            LightStatus = true;
            TableStatus = true;
            InProductValveStatus = true;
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
        #endregion
    }
}
