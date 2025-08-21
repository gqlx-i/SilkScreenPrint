using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.DBModel
{
    [SugarTable(TableName = nameof(StatisticsSetting))]
    public partial class StatisticsSetting : ObservableObject
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }

        private DateTime _handOverTime = new DateTime(2000, 1, 1, 8, 0, 0);
        /// <summary>
        /// 交接班时间
        /// </summary>
        public DateTime HandOverTime
        {
            get => _handOverTime;
            set
            {
                _handOverTime = value;
                OnPropertyChanged(nameof(HandOverTime));
            }
        }
        private int _statisticsInterval = 2;
        /// <summary>
        /// 统计间隔（小时）
        /// </summary>
        public int StatisticsInterval
        {
            get => _statisticsInterval;
            set
            {
                _statisticsInterval = value;
                OnPropertyChanged(nameof(StatisticsInterval));
            }
        }

        private DateTime _statisticsDate;
        /// <summary>
        /// 统计时间
        /// </summary>
        public DateTime StatisticsDate
        {
            get => _statisticsDate;
            set => SetProperty(ref _statisticsDate, value);
        }
        private double _productionNumber;
        /// <summary>
        /// 产量
        /// </summary>
        public double ProductionNumber
        {
            get => _productionNumber;
            set => SetProperty(ref _productionNumber, value);
        }
    }
}
