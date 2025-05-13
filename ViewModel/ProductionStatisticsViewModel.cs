using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using LiveChartsCore;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using Master.Core.Module;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Axis = LiveChartsCore.SkiaSharpView.Axis;

namespace IModule.FDLPT.ViewModel
{
    public partial class ProductionStatisticsViewModel : ObservableRecipient, IHandle
    {
        [ObservableProperty]
        private ISeries[] _series;
        [ObservableProperty]
        private Axis[] _xAxes;
        [ObservableProperty]
        private Axis[] _yAxes;

        [ObservableProperty]
        private StatisticsSetting _statisticsSetting;
        private bool _isInsert = false;

        /// <summary>
        /// 筛选日期
        /// </summary>
        [ObservableProperty]
        private DateTime _date = DateTime.Now.Date;
        /// <summary>
        /// 间隔列表
        /// </summary>
        [ObservableProperty]
        private List<int> _intervalList = new List<int>()
        {
            1, 2, 3, 4, 6, 12, 24
        };

        /// <summary>
        /// 当前班次
        /// </summary>
        [ObservableProperty]
        private string _currentShift;
        /// <summary>
        /// 当前班次产量
        /// </summary>
        [ObservableProperty]
        private int _currentShiftNumber;

        [ObservableProperty]
        private ObservableCollection<ProductionStatistics> _productionStatistics;
        /// <summary>
        /// 产品集合图表
        /// </summary>
        [ObservableProperty]
        private Dictionary<string, int> _productInfosChart;
        /// <summary>
        /// 产品集合
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<ProductInfo> _productInfos;
        /// <summary>
        /// 筛选后产品集合
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<ProductInfo> _filterProductInfos;

        public ProductionStatisticsViewModel()
        {
            Series = new ISeries[]
            {
                new ColumnSeries<int>()
                {
                    Name = "Printed",
                    Values = new int[] { 0 },
                },
                new ColumnSeries<int>()
                {
                    Name = "Unprint",
                    Values = new int[] { 0 },
                }
            };
            XAxes = new Axis[]
            {
                new Axis
                {
                    Name = "Time",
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
                    MaxLimit = 8
                }
            };
            YAxes = new Axis[]
            {
                new Axis
                {
                    MinStep = 1,
                    MinLimit = 0,

                    Name = "Number",
                    NamePaint = new SolidColorPaint(SKColors.Black),

                    LabelsPaint = new SolidColorPaint(SKColors.Blue),
                    TextSize = 20,

                    SeparatorsPaint = new SolidColorPaint(SKColors.LightSlateGray) { StrokeThickness = 2 }
                }
            };
            StatisticsSetting = SqlSugarHelper.DB.Queryable<StatisticsSetting>().Single();
            if (StatisticsSetting == null)
            {
                StatisticsSetting = new StatisticsSetting();
                _isInsert = true;
            }
        }

        /// <summary>
        /// 筛选白班数据
        /// </summary>
        [RelayCommand]
        public void FilterDayShift()
        {
            DateTime start = Date.AddHours(StatisticsSetting.HandOverTime.Hour).AddMinutes(StatisticsSetting.HandOverTime.Minute);
            DateTime end = start.AddHours(12);
            Update(start, end);
            CurrentShift = "白班";
        }
        /// <summary>
        /// 筛选夜班数据
        /// </summary>
        [RelayCommand]
        public void FilterNightShift()
        {
            DateTime start = Date.AddHours(StatisticsSetting.HandOverTime.Hour).AddMinutes(StatisticsSetting.HandOverTime.Minute).AddHours(12);
            DateTime end = start.AddHours(12);
            Update(start, end);
            CurrentShift = "夜班";
        }
        /// <summary>
        /// 筛选当天全部数据
        /// </summary>
        [RelayCommand]
        public void FilterCurDateAll()
        {
            DateTime start = Date.AddHours(StatisticsSetting.HandOverTime.Hour).AddMinutes(StatisticsSetting.HandOverTime.Minute);
            DateTime end = start.AddDays(1);
            Update(start, end);
            CurrentShift = "全部";
        }

        public void Update(DateTime start, DateTime end)
        {
            CurrentShiftNumber = 0;
            var data = SqlSugarHelper.DB.Queryable<ProductInfo>().Where(o => o.PrintTime >= start && o.PrintTime < end).ToList();
            FilterProductInfos = new ObservableCollection<ProductInfo>(data);
            ProductionStatistics = new ObservableCollection<ProductionStatistics>();
            DateTime next;
            for (DateTime i = start; i < end; i = next)
            {
                next = i.AddHours(StatisticsSetting.StatisticsInterval);
                ProductionStatistics item = new ProductionStatistics();
                for (int j = 0; j <= StatisticsSetting.StatisticsInterval; j++)
                {
                    //读取每小时数据
                    item.Printed += j;
                    item.Unprint += j;
                }
                item.StatisticsTime = $"{i.ToString("HH:mm")}-{next.ToString("HH:mm")}";
                ProductionStatistics.Add(item);
                CurrentShiftNumber += item.Printed + item.Unprint;
            }
            UpdateChart();
        }

        public void UpdateChart()
        {
            Series = new ISeries[]
            {
                new ColumnSeries<int>()
                {
                    Name = "Printed",
                    Values = ProductionStatistics.Select(o => o.Printed).ToList(),
                    //DataLabelsFormatter = (o)=> o.ToString(),
                    //DataLabelsPosition = DataLabelsPosition.Top,
                },
                new ColumnSeries<int>()
                {
                    Name = "Unprint",
                    Values = ProductionStatistics.Select(o => o.Unprint).ToList(),
                    //DataLabelsFormatter = (o)=> o.ToString(),
                    //DataLabelsPosition = DataLabelsPosition.Top,
                }
            };
            XAxes = new Axis[]
            {
                new Axis
                {
                    Name = "Time",
                    Labels = ProductionStatistics.Select(o => o.StatisticsTime.Split('-')[0]).ToList(),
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
        /// 保存参数
        /// </summary>
        [RelayCommand]
        public void SaveParam()
        {
            if (_isInsert)
            {
                SqlSugarHelper.DB.Insertable<StatisticsSetting>(StatisticsSetting).ExecuteCommand();
                _isInsert = false;
            }
            else
            {
                SqlSugarHelper.DB.Updateable<StatisticsSetting>(StatisticsSetting).ExecuteCommand();
            }
        }
        /// <summary>
        /// 退出
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }

        public void Load()
        {
            Date = DateTime.Now.Date;   
            FilterCurDateAll();
        }

        public void Unload()
        {
            //throw new NotImplementedException();
        }
    }
}
