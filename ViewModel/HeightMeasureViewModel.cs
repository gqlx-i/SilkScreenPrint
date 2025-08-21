using HandyControl.Tools.Converter;
using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Instrument;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.MotionControl;
using IModule.FDLPT.PLC;
using Master.Core;
using Master.Core.Extensions;
using Master.Core.Module;
using System.Drawing;
using System.IO;
using System.Reflection.PortableExecutable;
using System.Threading.Tasks;
using System.Windows;

namespace IModule.FDLPT.ViewModel
{
    public partial class HeightMeasureViewModel : ObservableRecipient, ILoad
    {
        private string path = Path.Combine(CommonInfo.ParameterFileDirectory, "Height.txt");
        private GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();

        [ObservableProperty]
        private int _selectedTabIndex;

        partial void OnSelectedTabIndexChanged(int value)
        {
            if (value == 1) //台面标定
            {
                Check(SelectedTableId);
            }
            else
            {
                IsShowNext = false;
            }
        }

        private async void _timer_Elapsed(object? sender, System.Timers.ElapsedEventArgs e)
        {
            List<Task<OperateResult<float>>> tasks = [];
            if (SelectedTabIndex == 1)
            {
                tasks.Add(_motion.GetCurrentPositionAsync((int)EAxisName.LeftPrintV));

                await Task.WhenAll(tasks);
                AxisZPos = (double)tasks[0].Result.GetValue();
            }
            else if (SelectedTabIndex == 2)
            {
                tasks.Add(_motion.GetCurrentPositionAsync((int)EAxisName.PrintH));
                tasks.Add(_motion.GetCurrentPositionAsync((int)EAxisName.Scraper));
                tasks.Add(_motion.GetCurrentPositionAsync((int)EAxisName.Ink));

                await Task.WhenAll(tasks);

                AxisPrintActPos = tasks[0].Result.GetValue();
                AxisScraperActPos = tasks[1].Result.GetValue();
                AxisInkActPos = tasks[2].Result.GetValue();
            }
        }

        #region 台面标定
        [ObservableProperty]
        private TableId _selectedTableId;

        partial void OnSelectedTableIdChanged(TableId value)
        {
            Check(value);
            UpdateParam();
        }

        [ObservableProperty]
        private TableId _currentTableId;
        [ObservableProperty]
        private List<bool> _actionsIsEnable = new List<bool> { true, false, false, false };

        private void HeightValueChaned(object? sender, double e)
        {
            HeightValue = e;
        }

        [ObservableProperty]
        private int _selectedOffsetIndex;
        [ObservableProperty]
        private int _selectedObjIndex;
        partial void OnSelectedObjIndexChanged(int value)
        {
            UpdateParam();
        }
        [ObservableProperty]
        private string _message;

        [ObservableProperty]
        private double _heightValue;
        [ObservableProperty]
        private double _heightTempValue;
        [ObservableProperty]
        private double _highMeasurePos;
        [ObservableProperty]
        private double _axisZPos;
        [ObservableProperty]
        private double _tableZero;
        [ObservableProperty]
        private List<List<LabelDataBase>> _calibrateResults = new List<List<LabelDataBase>>();
        [ObservableProperty]
        private List<LabelDataBase> _currentCalibrateResult = new List<LabelDataBase>();

        [ObservableProperty]
        private bool _isShowNext;

        private int _step;
        public int Step
        {
            get => _step;
            set
            {
                for (int i = 0; i < ActionsIsEnable.Count; i++)
                {
                    ActionsIsEnable[i] = i <= value;
                }
                _step = value;
                IsShowNext = value < 3;
                OnPropertyChanged(nameof(ActionsIsEnable));
            }
        }
        #endregion

        #region 轴标定
        [ObservableProperty]
        private float _axisPrintActPos;
        [ObservableProperty]
        private float _axisScraperActPos;
        [ObservableProperty]
        private float _axisInkActPos;
        [ObservableProperty]
        private float _selectedPrintSpeed;
        [ObservableProperty]
        private float _selectedScraperSpeed;
        [ObservableProperty]
        private float _selectedInkSpeed;
        [ObservableProperty]
        private PrintParamSet _printParam = IPlatformService.Default.GetSingleton<GlobalService>().PrintParamSet;
        [ObservableProperty]
        private List<float> _speeds = [0.1f, 1, 2, 5, 10];
        #endregion

        private IPLCOperation _plc = IPlatformService.Default.GetSingleton<IPLCOperation>();
        private System.Timers.Timer _timer;
        private MotionController _motion = (IPlatformService.Default.GetSingleton<IMotionController>()) as MotionController;

        public HeightMeasureViewModel()
        {
            _timer = new System.Timers.Timer();
            _timer.Elapsed += _timer_Elapsed;
            _timer.Interval = CommonInfo.RefreshInterval * 2    ;
            SelectedInkSpeed = Speeds[0];
            SelectedScraperSpeed = Speeds[0];
            SelectedPrintSpeed = Speeds[0];

            #region 台面标定
            var op = CalibrateResults.Read(path);
            if (op.IsSuccess)
            {
                if (op.Content != null)
                {
                    CalibrateResults = op.Content;
                    return;
                }
            }
            LogManager.GetInstance().LogInfo("无本地测高数据，初始化测高数据");
            List<LabelDataBase> ldbs;
            foreach (var item in Enum.GetValues<TableId>())
            {
                ldbs = new List<LabelDataBase>();
                ldbs.Add(new LabelData<string>("Obj", item.ToString()) { Description = "标定项", IsReadOnly = true });
                ldbs.Add(new LabelData<double>("TableZero", 0) { Description = "台面零点", IsReadOnly = true });
                ldbs.Add(new LabelData<double>("HeightValue", 0) { Description = "测高仪值" });
                ldbs.Add(new LabelData<double>("AxisZPos", 0) { Description = "Z轴值" });
                ldbs.Add(new LabelData<bool>("Finish", false) { Description = "标定状态" });
                CalibrateResults.Add(ldbs);
            }
            ldbs =
            [
                new LabelData<string>("Obj", "Silk") { Description = "标定项", IsReadOnly = true },
                new LabelData<double>("TableZero", 0) { Description = "台面零点", IsReadOnly = true },
                new LabelData<double>("HeightValue", 0) { Description = "测高仪值" },
                new LabelData<double>("AxisZPos", 0) { Description = "Z轴值" },
                new LabelData<bool>("Finish", false) { Description = "标定状态" }
            ];
            CalibrateResults.Add(ldbs);
            CalibrateResults.Write(path);
            #endregion
        }

        #region 台面标定
        /// <summary>
        /// 更新当前标定结果
        /// </summary>
        public void UpdateParam()
        {
            if (SelectedObjIndex == 0)
            {
                CurrentCalibrateResult = CalibrateResults[(int)SelectedTableId];
            }
            else
            {
                CurrentCalibrateResult = CalibrateResults[4];
            }
        }

        /// <summary>
        /// 设置台面零点
        /// </summary>
        [RelayCommand]
        public void SetHightTempValue() => HeightTempValue = HeightValue;

        /// <summary>
        /// 运动到测高位
        /// </summary>
        [RelayCommand]
        public async Task MoveToHighMeasurePosAsync()
        {
            try
            {
                await _plc.WriteAsync(PLCLabel.BuildLabel(PLCLabel.Position_Issue_Struct, ".", "升降轴", ".", "测高位置"), true);
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().LogError($"运动到测高位置失败{ex.Message}");
            }
        }

        /// <summary>
        /// 升降轴复位
        /// </summary>
        [RelayCommand]
        public async Task LeftPrintVResetAsync()
        {
            try
            {
                await _plc.WriteAsync(PLCLabel.BuildLabel(PLCLabel.Position_Issue_Struct, ".", "升降轴", ".", "待机位置"), true);
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().LogError($"运动到待机位置失败{ex.Message}");
            }
        }

        /// <summary>
        /// 设置台面零点
        /// </summary>
        [RelayCommand]
        public void SetTableZero()
        {
            //写入到PLC
            int tableId = (int)SelectedTableId;
            _plc.Write<float>(PLCLabel.Print_Param_Struct.Build(".", "升降轴", ".", "印刷高度", "[", SelectedTableId.GetDescription(), "]"), (float)TableZero);

            ((LabelData<string>)CalibrateResults[tableId][0]).Data = SelectedTableId.ToString();
            ((LabelData<double>)CalibrateResults[tableId][1]).Data = TableZero;
            ((LabelData<double>)CalibrateResults[tableId][2]).Data = HeightValue;
            ((LabelData<double>)CalibrateResults[tableId][3]).Data = AxisZPos;
            ((LabelData<bool>)CalibrateResults[tableId][4]).Data = true;

            bool flag = true;
            for (int i = 0; i < 4; i++)
            {
                if (!((LabelData<bool>)CalibrateResults[i][4]).Data)
                {
                    flag = false;
                    break;
                }
            }
            if (flag)
            {
                double zeroMin = CalibrateResults.Select(o => ((LabelData<double>)o[1]).Data).Min();
                double zeroMax = CalibrateResults.Select(o => ((LabelData<double>)o[1]).Data).Max();
                double highMin = CalibrateResults.Select(o => ((LabelData<double>)o[2]).Data).Min();
                double highMax = CalibrateResults.Select(o => ((LabelData<double>)o[2]).Data).Max();
                var tableHighs = CalibrateResults.Where(o => ((LabelData<bool>)o[4]).Data).Select(o => ((LabelData<double>)o[2]).Data).ToList();
                var average = tableHighs.Average();
                if (zeroMax - zeroMin > 0.3 || highMax - highMin > 0.5)
                {
                    MessageBox.Show("台面高度差距过大");
                }
                ((LabelData<string>)CalibrateResults[4][0]).Data = "Slik";
                ((LabelData<double>)CalibrateResults[4][1]).Data = TableZero;
                ((LabelData<double>)CalibrateResults[4][2]).Data = average;
                ((LabelData<double>)CalibrateResults[4][3]).Data = AxisZPos;
                ((LabelData<bool>)CalibrateResults[4][4]).Data = true;
            }
            CalibrateResults.Write(path);
        }

        /// <summary>
        /// 转台转动
        /// </summary>
        [RelayCommand]
        public async Task TurntableActionAsync()
        {
            CurrentTableId = (TableId)((((int)CurrentTableId) + 1) % 4);
            Check(SelectedTableId);
            await _motion.RotateTableAsync();
        }

        [RelayCommand]
        public void NextStep()
        {
            Step += 1;
            if (Step > 2)
            {
                TableZero = HeightValue - HeightTempValue + _printParam.SilkHeightDetectPos;
                Message = $"{CurrentTableId.GetDescription()}台面0点:{TableZero}";
            }
        }
        #endregion

        #region 轴标定
        /// <summary>
        /// 设置
        /// </summary>
        /// <param name="param"></param>
        [RelayCommand]
        public async void SetValue(object param)
        {
            if (!int.TryParse((string)param, out int num))
            {
                return;
            }
            switch (num)
            {
                case 1:
                    PrintParam.StartPrintPos = (float)AxisPrintActPos;
                    break;
                case 2:
                    PrintParam.EndPrintPos = (float)AxisPrintActPos;
                    break;
                case 3:
                    PrintParam.ScraperTopHeight = (float)AxisScraperActPos;
                    break;
                case 4:
                    PrintParam.ScraperBottomHeight = (float)AxisScraperActPos;
                    break;
                case 5:
                    PrintParam.InkBladeTopHeight = (float)AxisInkActPos;
                    break;
                case 6:
                    PrintParam.InkBladeBottomHeight = (float)AxisInkActPos;
                    break;
                default:
                    break;
            }
        }
        
        public async Task Forward(string name, bool status)
        {
            switch (name)
            {
                case "PrintForward":
                    if (status)
                    {
                        _motion.SetSpeedAsync((int)EAxisName.PrintH, SelectedPrintSpeed);
                    }
                    await _motion.JogPositiveAsync((int)EAxisName.PrintH, status);
                    break;
                case "ScraperForward":
                    if (status)
                    {
                        _motion.SetSpeedAsync((int)EAxisName.Scraper, SelectedScraperSpeed);
                    }
                    await _motion.JogPositiveAsync((int)EAxisName.Scraper, status);
                    break;
                case "InkForward":
                    if (status)
                    {
                        _motion.SetSpeedAsync((int)EAxisName.Ink, SelectedInkSpeed);
                    }
                    await _motion.JogPositiveAsync((int)EAxisName.Ink, status);
                    break;
                default:
                    break;
            }
        }

        public async Task Back(string name, bool status)
        {
            switch (name)
            {
                case "PrintBack":
                    if (status)
                    {
                        _motion.SetSpeedAsync((int)EAxisName.PrintH, SelectedPrintSpeed);
                    }
                    await _motion.JogNegativeAsync((int)EAxisName.PrintH, status);
                    break;
                case "ScraperBack":
                    if (status)
                    {
                        _motion.SetSpeedAsync((int)EAxisName.Scraper, SelectedScraperSpeed);
                    }
                    await _motion.JogNegativeAsync((int)EAxisName.Scraper, status);
                    break;
                case "InkBack":
                    if (status)
                    {
                        _motion.SetSpeedAsync((int)EAxisName.Ink, SelectedInkSpeed);
                    }
                    await _motion.JogNegativeAsync((int)EAxisName.Ink, status);
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// 下降
        /// </summary>
        [RelayCommand]
        public void CylinderDescent()
        {
            IPlatformService.Default.ShowAlertMessage("未实现", Master.Core.AlertMessageType.Info);
        }
        #endregion


        /// <summary>
        /// 关闭窗口
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            //关闭计时器
            _timer.Stop();
            Altimeter machine = MachineBase.GetMachine<Altimeter>() as Altimeter;
            machine.Close();
            machine.ValueChaned -= HeightValueChaned;
            HelperWindowModel.GetInstance().HideWindow();
        }

        public async void PreLoad()
        {
            _timer.Start();
            Altimeter machine = MachineBase.GetMachine<Altimeter>() as Altimeter;
            machine.Open();
            machine.ValueChaned += HeightValueChaned;
            //测高高度
            HighMeasurePos = _service.PrintParamSet.SilkHeightDetectPos;
            UpdateParam();
            var table_op = await _motion.GetTableIdByWorkPosAsync();
            if (!table_op.IsSuccess)
            {
                MessageBox.Show("当前台盘读取失败");
            }
            else
            {
                CurrentTableId = table_op.Content;
            }
            Check(SelectedTableId);
        }

        public void Check(TableId tableId)
        {
            if (tableId != CurrentTableId)
            {
                Step = -1;
                IsShowNext = false;
                Message = "台面与所选台面不一致，请旋转转台或重新选择";
            }
            else
            {
                Step = 0;
                IsShowNext = true;
                Message = "";
            }
        }
    }
}
