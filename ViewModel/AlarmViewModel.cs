using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using LiveChartsCore;
using LiveChartsCore.Kernel;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Drawing.Printing;
using Axis = LiveChartsCore.SkiaSharpView.Axis;

namespace IModule.FDLPT.ViewModel
{
    public partial class AlarmViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private ISeries[] _series;
        [ObservableProperty]
        private Axis[] _xAxes;
        [ObservableProperty]
        private Axis[] _yAxes;
        [ObservableProperty]
        private DateTime _startDateTime;
        [ObservableProperty]
        private DateTime _endDateTime;
        [ObservableProperty]
        private string _queryKey;

        /// <summary>
        /// 历史报警图表
        /// </summary>
        [ObservableProperty]
        private Dictionary<string, int> _historyAlarmsChart;
        /// <summary>
        /// 历史报警信息
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<AlarmInfo> _historyAlarms;
        /// <summary>
        /// 筛选后历史报警信息
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<AlarmInfo> _filterHistoryAlarms;

        [ObservableProperty]
        int _pageIndex = 1;
        int _pageSize = 10;

        partial void OnPageIndexChanged(int value)
        {
            int start = (PageIndex - 1) * _pageSize ;
            if (PageIndex < 1 || start > HistoryAlarms.Count)
            {
                FilterHistoryAlarms = new ObservableCollection<AlarmInfo>();
                return;
            };
            int over = (HistoryAlarms.Count - start);
            int end = over > _pageSize ? _pageSize : over; 
            var temp = Enumerable.Range(start, end).Select(o => HistoryAlarms[o]).ToList();
            FilterHistoryAlarms = new ObservableCollection<AlarmInfo>(temp);
        }

        public AlarmViewModel()
        {
            Inital();
            HistoryAlarmsChart = new Dictionary<string, int>();

            //读取数据库中记录的历史报警
            var temp = ReadHistoryFromDB();
            HistoryAlarms = new ObservableCollection<AlarmInfo>(temp);
            FilterHistoryAlarms = new ObservableCollection<AlarmInfo>(temp);
            UpdateAlarmChart();
        }

        private void Inital()
        {
            Series = new ISeries[] { new ColumnSeries<int>() { Values = new int[] { },
                DataLabelsFormatter = (o)=> o.ToString(),
                DataLabelsPosition = DataLabelsPosition.Top,
                // 修改 X 轴提示格式化器
                XToolTipLabelFormatter = (x) => $"ErrorCode: {HistoryAlarmsChart.Keys.ElementAt((int)x.Index)}",
                YToolTipLabelFormatter = (y) => $"Counts: {HistoryAlarmsChart.Values.ElementAt((int)y.Index)}",
            } };

            XAxes = new Axis[]
            {
                new Axis
                {
                    MinStep = 1,
                    MaxLimit = 16,

                    Name = "ErrorCode",
                    NamePaint = new SolidColorPaint(SKColors.Black),

                    LabelsPaint = new SolidColorPaint(SKColors.Blue),
                    TextSize = 20,
                    ForceStepToMin = true,

                    SeparatorsPaint = new SolidColorPaint(SKColors.LightSlateGray) { StrokeThickness = 2 }
                }
            };

            YAxes = new Axis[]
            {
                new Axis
                {
                    MinStep = 1,
                    MinLimit = 0,

                    Name = "OccurCount",
                    NamePaint = new SolidColorPaint(SKColors.Black),

                    LabelsPaint = new SolidColorPaint(SKColors.Blue),
                    TextSize = 20,

                    SeparatorsPaint = new SolidColorPaint(SKColors.LightSlateGray) { StrokeThickness = 2 }
                }
            };
        }

        private List<AlarmInfo> ReadHistoryFromDB()
        {
            return SqlSugarHelper.DB.Queryable<AlarmInfo>().ToList();
        }

        private void UpdateAlarmChart()
        {          
            try
            {
                // 更新报警统计
                HistoryAlarmsChart = HistoryAlarms.GroupBy(o => o.ErrorCode)
                         .OrderBy((o) => o.Key)
                         .ToDictionary(
                             group => group.Key.ToString(),
                             group => group.Count()
                         );
                // 更新坐标轴
                if (HistoryAlarmsChart.Any())
                {
                    Series[0].Values = HistoryAlarmsChart.Values;
                    XAxes[0].Labels = HistoryAlarmsChart.Keys.ToList();
                }
                else
                {
                    Series[0].Values = new List<int> { 0 };
                    XAxes[0].Labels = new List<string> { "0" };
                }
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().Log(ELogType.Error,
                    $"更新报警图表失败: {ex.Message}");
            }
        }
        
        [RelayCommand]
        public void QuaryAlarmByTimeSpan()
        {
            List<AlarmInfo> temp = ReadHistoryFromDB();
            bool p1 = StartDateTime.ToString() != null;
            bool p2 = EndDateTime.ToString() != null;

            if (!p1 && p2)
            {
                temp = temp.Where((o) => o.StartTime < EndDateTime).ToList();
            }
            else if (p1 && !p2)
            {
                temp = temp.Where((o) => o.StartTime > StartDateTime).ToList();
            }
            else if (p1 && p2)
            {
                temp = temp.Where((o) => o.StartTime > StartDateTime && o.StartTime < EndDateTime).ToList();
            }

            HistoryAlarms = new ObservableCollection<AlarmInfo>(temp);
            OnPageIndexChanged(0);
            UpdateAlarmChart();
        }
        [RelayCommand]
        public void QuaryAlarmByKey()
        {
            List<AlarmInfo> temp = ReadHistoryFromDB();

            if (QueryKey != null)
            {
                temp = temp.Where((o) => o.Info.Contains(QueryKey)
                        || o.ErrorCode.ToString().Contains(QueryKey)).ToList();
            }

            HistoryAlarms = new ObservableCollection<AlarmInfo>(temp);
            OnPageIndexChanged(0);
            UpdateAlarmChart();
        }

        [RelayCommand]
        public void JumpLastPage()
        {
            if (PageIndex > 1)
            {
                PageIndex -= 1;
            };
        }
        [RelayCommand]
        public void JumpNextPage()
        {
            //可以添加最大页数（超过1000万条数据不建议）
            if (PageIndex * _pageSize < HistoryAlarms.Count)
            {
                PageIndex += 1;
            }
        }

        [RelayCommand]
        public void QuaryAllAlarm()
        {
            QueryKey = string.Empty;
            EndDateTime = DateTime.Now;
            StartDateTime = DateTime.MinValue;
        }

        /// <summary>
        /// 关闭窗口
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }
    }
}
