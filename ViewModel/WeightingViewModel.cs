using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using Master.Core.Module;
using NPOI.OpenXmlFormats.Dml;
using SkiaSharp;
using SqlSugar.Extensions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using Axis = LiveChartsCore.SkiaSharpView.Axis;
using Timer = System.Timers.Timer;

namespace IModule.FDLPT.ViewModel
{
    public partial class WeightingViewModel : ObservableRecipient, ILoad
    {
        #region Property
        [ObservableProperty]
        private double _curWeight1;
        [ObservableProperty]
        private double _curWeight2;
        [ObservableProperty]
        private double _latestWeightUnprint;
        [ObservableProperty]
        private double _latestWeightPrinted;
        [ObservableProperty]
        private double _latestWetWeightRate;
        [ObservableProperty]
        private double _curWeightUnbake;
        [ObservableProperty]
        private double _curWeightBaked;
        [ObservableProperty]
        private double _latestWeightUnbake;
        [ObservableProperty]
        private double _latestWeightBaked;
        [ObservableProperty]
        private double _latestBakeRate;
        [ObservableProperty]
        private bool _isBakeWeightOpen;
        [ObservableProperty]
        private bool _isWeightContinueBake;
        [ObservableProperty]
        private bool _isRealTimeInnerCalibOpen;
        [ObservableProperty]
        private double _bakeCount;
        [ObservableProperty]
        private double _bakeRateLowerLimit;
        [ObservableProperty]
        private double _bakeRateUpperLimit;
        [ObservableProperty]
        private double _weightCount;
        [ObservableProperty]
        private double _weightSpeed1;
        [ObservableProperty]
        private double _weightReturnSpeed1;
        [ObservableProperty]
        private double _weightOffset1;
        [ObservableProperty]
        private double _weightPosition1;
        [ObservableProperty]
        private double _weightSpeed2;
        [ObservableProperty]
        private double _weightReturnSpeed2;
        [ObservableProperty]
        private double _weightOffset2;
        [ObservableProperty]
        private double _weightPosition2;
        [ObservableProperty]
        private int _selectedTableIndex = 0;
        [ObservableProperty]
        private double _wetWeightLowerLimit;
        [ObservableProperty]
        private double _wetWeightUpperLimit;
        [ObservableProperty]
        private string _weightSend1;
        [ObservableProperty]
        private string _weightReceive1;
        [ObservableProperty]
        private string _weightSend2;
        [ObservableProperty]
        private string _weightReceive2;
        [ObservableProperty]
        private int _selectedCalibIndex = 0;
        partial void OnSelectedCalibIndexChanged(int value)
        {
            for (int i = 0; i < CalibStatus.Count; i++)
            {
                CalibStatus[i].IsReadOnly = value % 2 != 0;
            }
        }
        [ObservableProperty]
        private bool _isWeightOrderView;
        [ObservableProperty]
        private List<WetWeightInfo> _wetWeightInfos;
        [ObservableProperty]
        private List<BakeInfo> _bakeInfos;

        [ObservableProperty]
        private string _error;
        [ObservableProperty]
        private string _calibInfo;
        [ObservableProperty]
        private List<LabelData<bool>> _weightStatus;
        [ObservableProperty]
        private List<LabelData<bool>> _calibStatus;
        [ObservableProperty]
        private DateTime _wetWeightQueryTime;
        [ObservableProperty]
        private DateTime _bakeQueryTime;

        //湿重图表
        [ObservableProperty]
        private ISeries[] _wetWeightSeries;
        [ObservableProperty]
        private Axis[] _wetWeightXAxes;
        [ObservableProperty]
        private Axis[] _wetWeightYAxes;
        //烘干图表
        [ObservableProperty]
        private ISeries[] _bakeSeries;
        [ObservableProperty]
        private Axis[] _bakeXAxes;
        [ObservableProperty]
        private Axis[] _bakeYAxes;
        #endregion

        Timer _timer;
        IPLCOperation _plc;
        private int _step = 0;

        public WeightingViewModel()
        {
            _timer = new Timer();
            _timer.Interval = CommonInfo.RefreshInterval;
            _timer.Elapsed += _timer_Elapsed;
            _plc = IPlatformService.Default.GetSingleton<IPLCOperation>();

            WeightStatus = new List<LabelData<bool>>();
            WeightStatus.Add(new LabelData<bool>("WeightHome1", false) { Description = "称重1原点" });
            WeightStatus.Add(new LabelData<bool>("WeightGet1", false) { Description = "称重1可取片" });
            WeightStatus.Add(new LabelData<bool>("WeightPut1", false) { Description = "称重1可放片" });
            WeightStatus.Add(new LabelData<bool>("WeightGetting1", false) { Description = "称重1取片中" });
            WeightStatus.Add(new LabelData<bool>("WeightPutting1", false) { Description = "称重1放片中" });
            WeightStatus.Add(new LabelData<bool>("WeightHome2", false) { Description = "称重2原点" });
            WeightStatus.Add(new LabelData<bool>("WeightGet2", false) { Description = "称重2可取片" });
            WeightStatus.Add(new LabelData<bool>("WeightPut2", false) { Description = "称重2可放片" });
            WeightStatus.Add(new LabelData<bool>("WeightGetting2", false) { Description = "称重2取片中" });
            WeightStatus.Add(new LabelData<bool>("WeightPutting2", false) { Description = "称重2放片中" });

            CalibStatus = new List<LabelData<bool>>();
            CalibStatus.Add(new LabelData<bool>(false) { IsReadOnly = false });
            CalibStatus.Add(new LabelData<bool>(false) { IsReadOnly = false });
            CalibStatus.Add(new LabelData<bool>(false) { IsReadOnly = false });
            CalibStatus.Add(new LabelData<bool>(false) { IsReadOnly = false });

            BakeSeries = new ISeries[]
            {
                new LineSeries<double>()
                {
                    Name = "BakeRate",
                    Values = new double[] { 0 },
                },
                new LineSeries<double>()
                {
                    Name = "Lower",
                    Values = new double[] { 0 },
                },
                new LineSeries<double>()
                {
                    Name = "Upper",
                    Values = new double[] { 0 },
                }
            };
            BakeXAxes = new Axis[]
            {
                new Axis
                {
                    Name = "次数",
                    LabelsRotation = 0,
                    Labels = new List<string>(){ "0" },
                    SeparatorsPaint = new SolidColorPaint(new SKColor(200, 200, 200)),
                    SeparatorsAtCenter = false,
                    TicksPaint = new SolidColorPaint(new SKColor(35, 35, 35)),
                    TicksAtCenter = true,
                    // By default the axis tries to optimize the number of 
                    // labels to fit the available space, 
                    // when you need to force the axis to show all the labels then you must: 
                    ForceStepToMin = true,
                    MinStep = 1,
                    MinLimit = 0,
                    MaxLimit = 8
                }
            };
            BakeYAxes = new Axis[]
            {
                new Axis
                {
                    MinStep = 1,
                    MinLimit = 0,

                    Name = "烘干率",
                    NamePaint = new SolidColorPaint(SKColors.Black),

                    LabelsPaint = new SolidColorPaint(SKColors.Blue),
                    TextSize = 20,

                    SeparatorsPaint = new SolidColorPaint(SKColors.LightSlateGray) { StrokeThickness = 2 }
                }
            };

            WetWeightSeries = new ISeries[]
            {
                new ColumnSeries<double>()
                {
                    Name = "WetWeight",
                    Values = new double[] { 0 },
                },
                new LineSeries<double>()
                {
                    Name = "Lower",
                    Values = new double[] { 0 },
                },
                new LineSeries<double>()
                {
                    Name = "Upper",
                    Values = new double[] { 0 },
                }
            };
            WetWeightXAxes = new Axis[]
            {
                new Axis
                {
                    Name = "台面",
                    LabelsRotation = 0,
                    Labels = new List<string>(){ "0" },
                    SeparatorsPaint = new SolidColorPaint(new SKColor(200, 200, 200)),
                    SeparatorsAtCenter = false,
                    TicksPaint = new SolidColorPaint(new SKColor(35, 35, 35)),
                    TicksAtCenter = true,
                    // By default the axis tries to optimize the number of 
                    // labels to fit the available space, 
                    // when you need to force the axis to show all the labels then you must: 
                    ForceStepToMin = true,
                    MinStep = 1,
                    MinLimit = 0,
                    MaxLimit = 8
                }
            };
            WetWeightYAxes = new Axis[]
            {
                new Axis
                {
                    MinStep = 1,
                    MinLimit = 0,

                    Name = "湿重",
                    NamePaint = new SolidColorPaint(SKColors.Black),

                    LabelsPaint = new SolidColorPaint(SKColors.Blue),
                    TextSize = 20,

                    SeparatorsPaint = new SolidColorPaint(SKColors.LightSlateGray) { StrokeThickness = 2 }
                }
            };

        }

        private void _timer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            //刷新PLC数据
        }

        public void PreLoad()
        {
            WetWeightInfos = SqlSugarHelper.DB.Queryable<WetWeightInfo>().ToList();
            BakeInfos = SqlSugarHelper.DB.Queryable<BakeInfo>().ToList();
            BakeQueryTime = DateTime.Now.Date;
            WetWeightQueryTime = DateTime.Now.Date;
            _timer.Start();
        }

        public void UpdateBake(DateTime dt)
        {
            UpdateBakeChart();
        }

        public void UpdateBakeChart()
        {
            BakeSeries = new ISeries[]
            {
                new LineSeries<double>()
                {
                    Name = "BakeRate",
                    //Values = ProductionStatistics.Select(o => o.Printed).ToList(),
                    //DataLabelsFormatter = (o)=> o.ToString(),
                    //DataLabelsPosition = DataLabelsPosition.Top,
                },
                new LineSeries<double>()
                {
                    Name = "Lower",
                    //Values = ProductionStatistics.Select(o => o.Printed).ToList(),
                    //DataLabelsFormatter = (o)=> o.ToString(),
                    //DataLabelsPosition = DataLabelsPosition.Top,
                },
                new LineSeries<double>()
                {
                    Name = "Upper",
                    //Values = ProductionStatistics.Select(o => o.Unprint).ToList(),
                    //DataLabelsFormatter = (o)=> o.ToString(),
                    //DataLabelsPosition = DataLabelsPosition.Top,
                }
            };
            BakeXAxes = new Axis[]
            {
                new Axis
                {
                    Name = "次数",
                    //Labels = ProductionStatistics.Select(o => o.StatisticsTime.Split('-')[0]).ToList(),
                    LabelsRotation = 0,
                    SeparatorsPaint = new SolidColorPaint(new SKColor(200, 200, 200)),
                    SeparatorsAtCenter = false,
                    TicksPaint = new SolidColorPaint(new SKColor(35, 35, 35)),
                    TicksAtCenter = true,
                    // By default the axis tries to optimize the number of 
                    // labels to fit the available space, 
                    // when you need to force the axis to show all the labels then you must: 
                    ForceStepToMin = true,
                    MinStep = 1,
                    MaxLimit = 8
                }
            };
        }

        public void UpdateWetWeight(DateTime dt, int tableIndex)
        {
            UpdateWetWeightChart();
        }

        public void UpdateWetWeightChart()
        {
            WetWeightSeries = new ISeries[]
            {
                new ColumnSeries<double>()
                {
                    Name = SelectedTableIndex.ToString(),
                    //Values = ProductionStatistics.Select(o => o.Printed).ToList(),
                    //DataLabelsFormatter = (o)=> o.ToString(),
                    //DataLabelsPosition = DataLabelsPosition.Top,
                },
                new LineSeries<double>()
                {
                    Name = "Lower",
                    //Values = ProductionStatistics.Select(o => o.Printed).ToList(),
                    //DataLabelsFormatter = (o)=> o.ToString(),
                    //DataLabelsPosition = DataLabelsPosition.Top,
                },
                new LineSeries<double>()
                {
                    Name = "Upper",
                    //Values = ProductionStatistics.Select(o => o.Unprint).ToList(),
                    //DataLabelsFormatter = (o)=> o.ToString(),
                    //DataLabelsPosition = DataLabelsPosition.Top,
                }
            };
            WetWeightXAxes = new Axis[]
            {
                new Axis
                {
                    Name = "台面",
                    //Labels = ProductionStatistics.Select(o => o.StatisticsTime.Split('-')[0]).ToList(),
                    LabelsRotation = 0,
                    SeparatorsPaint = new SolidColorPaint(new SKColor(200, 200, 200)),
                    SeparatorsAtCenter = false,
                    TicksPaint = new SolidColorPaint(new SKColor(35, 35, 35)),
                    TicksAtCenter = true,
                    // By default the axis tries to optimize the number of 
                    // labels to fit the available space, 
                    // when you need to force the axis to show all the labels then you must: 
                    ForceStepToMin = true,
                    MinStep = 1,
                    MaxLimit = 8
                }
            };
        }

        /// <summary>
        /// 排空
        /// </summary>
        [RelayCommand]
        public void ClearWeightAlarm()
        {

        }
        /// <summary>
        /// 称重机清零
        /// </summary>
        /// <param name="param">1:称重1  2:称重2</param>
        [RelayCommand]
        public void Clear(object param)
        {
            if (param is string flag)
            {
                int index = flag == "1" ? 1 : 2;
            }
        }
        /// <summary>
        /// 称重终止
        /// </summary>
        /// <param name="param">1:称重1  2:称重2</param>
        [RelayCommand]
        public void Stop(object param)
        {
            if (param is string flag)
            {
                int index = flag == "1" ? 1 : 2;
            }
        }
        /// <summary>
        /// 称重原点复位
        /// </summary>
        /// <param name="param">1:称重1  2:称重2</param>
        [RelayCommand]
        public void HomeReset(object param)
        {
            if (param is string flag)
            {
                int index = flag == "1" ? 1 : 2;
            }
        }
        /// <summary>
        /// 称重机械故障复位
        /// </summary>
        /// <param name="param">1:称重1  2:称重2</param>
        [RelayCommand]
        public void ErrorReset(object param)
        {
            if (param is string flag)
            {
                int index = flag == "1" ? 1 : 2;
            }
        }
        /// <summary>
        /// 称重出片
        /// </summary>
        /// <param name="param">1:称重1  2:称重2</param>
        [RelayCommand]
        public void Out(object param)
        {
            if (param is string flag)
            {
                int index = flag == "1" ? 1 : 2;
            }
        }
        /// <summary>
        /// 手动称重
        /// </summary>
        [RelayCommand]
        public void ManualWeight()
        {

        }
        /// <summary>
        /// 手动烘干
        /// </summary>
        [RelayCommand]
        public void ManualBake()
        {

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
    }
}
