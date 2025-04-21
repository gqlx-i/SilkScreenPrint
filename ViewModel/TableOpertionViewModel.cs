using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using IModule.FDLPT.View;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Forms;

namespace IModule.FDLPT.ViewModel
{
    public partial class TableOpertionViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private double _lRradius;
        [ObservableProperty]
        private double _sRradius;
        [ObservableProperty]
        private double _inProductDistance;
        [ObservableProperty]
        private double _inExcerptParperDistance;
        [ObservableProperty]
        private double _takeImageDelay;
        [ObservableProperty]
        private double _closeVacuumDelay;
        [ObservableProperty]
        private double _frontAxis;
        [ObservableProperty]
        private double _rearAxis;
        [ObservableProperty]
        private double _replacePaperThreshold;

        [ObservableProperty]
        private bool _leftVacuumStatus;
        [ObservableProperty]
        private bool _rightVacuumStatus;
        [ObservableProperty]
        private bool _inProductValveStatus;
        [ObservableProperty]
        private bool _lightStatus;
        [ObservableProperty]
        private bool _tableStatus;

        private TableId _pos;
        //是否需要复位卷纸
        private bool _isNeedReset;

        public TableOpertionViewModel()
        {
            WeakReferenceMessenger.Default.Register<string, string>(this, "TableClick", OnTableInfoChanged);
            List<PLCDataInfo> dataInfos = new List<PLCDataInfo>();
            dataInfos.Add(new PLCDataInfo("", 0, 1, nameof(LeftVacuumStatus)));
            dataInfos.Add(new PLCDataInfo("", 0, 1, nameof(RightVacuumStatus)));
            dataInfos.Add(new PLCDataInfo("", 0, 1, nameof(InProductValveStatus)));
            dataInfos.Add(new PLCDataInfo("", 0, 1, nameof(LightStatus)));
            dataInfos.Add(new PLCDataInfo("", 0, 1, nameof(TableStatus)));
            PLCArrayMonitor<bool> monitor = new PLCArrayMonitor<bool>(dataInfos);
            monitor.ValueChanged += Monitor_ValueChanged;
            if (!CommonInfo.Demo)
            {
                monitor.Start();
            }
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

        }
        [RelayCommand]
        public void WriteParamToPLC()
        {

        }
        [RelayCommand]
        public void Exit()
        {
            if (_isNeedReset)
            {
                MessageBox.Show("需要复位卷纸");
            }
        }
        #endregion
    }
}
