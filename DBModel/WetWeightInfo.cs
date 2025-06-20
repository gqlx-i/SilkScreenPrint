using IModule.FDLPT.Model;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.DBModel
{
    public partial class WetWeightInfo : ObservableObject
    {
        /// <summary>
        /// Id
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public int Id { get; set; }

        [ObservableProperty]
        private DateTime _startTime;
        [ObservableProperty]
        private DateTime _endTime;
        [ObservableProperty]
        private double _weightUnbake;
        [ObservableProperty]
        private double _weightBaked;
        [ObservableProperty]
        private double _bakeRate;
        [ObservableProperty]
        private int _bakeStatus;
    }
}
