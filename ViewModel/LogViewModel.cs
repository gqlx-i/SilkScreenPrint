using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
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
            return (type == ELogType.All) ?
                SqlSugarHelper.DB.Queryable<LogInfo>().ToList() :
                SqlSugarHelper.DB.Queryable<LogInfo>().Where(o => o.Type == SelectedType).ToList();
        }

        [RelayCommand]
        public void QuaryAlarmByTimeSpan()
        {
            var list = ReadHistoryFromDB(SelectedType);
            bool p1 = StartDateTime.ToString() != null;
            bool p2 = EndDateTime.ToString() != null;

            if (!p1 && p2)
            {
                list = list.Where((o) => o.CreateTime < EndDateTime).ToList();
            }
            else if (p1 && !p2)
            {
                list = list.Where((o) => o.CreateTime > StartDateTime).ToList();
            }
            else if (p1 && p2)
            {
                list = list.Where((o) => o.CreateTime > StartDateTime && o.CreateTime < EndDateTime).ToList();
            }
            HistoryLogs = new ObservableCollection<LogInfo>(list);
        }
        [RelayCommand]
        public void QuaryAlarmByKey()
        {
            var list = ReadHistoryFromDB(SelectedType);

            if (QueryKey != null)
            {
                list = list.Where((o) => o.Info.Contains(QueryKey)).ToList();
            }
            HistoryLogs = new ObservableCollection<LogInfo>(list);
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
