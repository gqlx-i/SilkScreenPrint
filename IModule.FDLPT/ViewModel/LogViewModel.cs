using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace IModule.FDLPT.ViewModel
{
    public partial class LogViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private DateTime _startDateTime;
        [ObservableProperty]
        private DateTime _endDateTime;

        [ObservableProperty]
        int _pageIndex = 1;
        int _pageSize = 100;

        partial void OnPageIndexChanged(int value)
        {
            List<LogInfo> temp = ReadHistoryFromDB(SelectedType);
            HistoryLogs = new ObservableCollection<LogInfo>(temp);
        }

        /// <summary>
        /// 查询关键字
        /// </summary>
        [ObservableProperty]
        private string _queryKey;
        /// <summary>
        /// 所选择的日志类型
        /// </summary>
        [ObservableProperty]
        private ELogType _selectedType = ELogType.All;
        /// <summary>
        /// 历史报警信息
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<LogInfo> _historyLogs;
        /// <summary>
        /// 筛选后历史报警信息
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<LogInfo> _filterHistoryLogs;
        public LogViewModel()
        {
            HistoryLogs = new ObservableCollection<LogInfo>(ReadHistoryFromDB());
        }
        partial void OnSelectedTypeChanged(ELogType value)
        {
            List<LogInfo> temp = ReadHistoryFromDB(value);
            HistoryLogs = new ObservableCollection<LogInfo>(temp);
        }

        private List<LogInfo> ReadHistoryFromDB(ELogType type = ELogType.All)
        {
            var list = SqlSugarHelper.DB.Queryable<LogInfo>().OrderBy(o => o.CreateTime, OrderByType.Desc);
            return (type == ELogType.All) ?
                list.ToOffsetPage(PageIndex, _pageSize):
                list.Where(o => o.Type == SelectedType).ToOffsetPage(PageIndex, _pageSize);
        }

        [RelayCommand]
        public void QuaryAlarmByTimeSpan()
        {
            var list = SqlSugarHelper.DB.Queryable<LogInfo>().OrderBy(o => o.CreateTime, OrderByType.Desc);
            if (SelectedType != ELogType.All)
            {
                list = list.Where(o => o.Type == SelectedType);
            }
            bool p1 = StartDateTime.ToString() != null;
            bool p2 = EndDateTime.ToString() != null;

            List<LogInfo> temp = [];
            if (!p1 && p2)
            {
                temp = list.Where((o) => o.CreateTime < EndDateTime).ToOffsetPage(PageIndex, _pageSize);
            }
            else if (p1 && !p2)
            {
                temp = list.Where((o) => o.CreateTime > StartDateTime).ToOffsetPage(PageIndex, _pageSize);
            }
            else if (p1 && p2)
            {
                temp = list.Where((o) => o.CreateTime > StartDateTime && o.CreateTime < EndDateTime).ToOffsetPage(PageIndex, _pageSize);
            }
            HistoryLogs = new ObservableCollection<LogInfo>(temp);
        }
        [RelayCommand]
        public void QuaryAlarmByKey()
        {
            var list = SqlSugarHelper.DB.Queryable<LogInfo>().OrderBy(o => o.CreateTime, OrderByType.Desc);
            if (SelectedType != ELogType.All)
            {
                list = list.Where(o => o.Type == SelectedType);
            }
            if (QueryKey != null)
            {
                var temp = list.Where((o) => o.Info.Contains(QueryKey)).ToOffsetPage(PageIndex, _pageSize);
                HistoryLogs = new ObservableCollection<LogInfo>(temp);
            }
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
            PageIndex += 1;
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
