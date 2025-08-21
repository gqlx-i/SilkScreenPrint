using IModule.FDLPT.Model;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.DBModel
{
    public partial class BakeInfo : ObservableObject
    {
        /// <summary>
        /// Id
        /// </summary>
        [SugarColumn (IsPrimaryKey = true)]
        public int Id { get; set; }

        [ObservableProperty]
        private DateTime _startTime;
        [ObservableProperty]
        private DateTime _endTime;
        [ObservableProperty]
        private DateTime _weightTime;
        [ObservableProperty]
        private TableId _tableId;
        [ObservableProperty]
        private double _weightUnprint;
        [ObservableProperty]
        private double _weightPrinted;
        [ObservableProperty]
        private double _wetWeightRate;
        [ObservableProperty]
        private int _wetWeightStatus;
        [ObservableProperty]
        private double _silkLife;
        [ObservableProperty]
        private string _silkNumber;
        [ObservableProperty]
        private string _remark;
    }
}
