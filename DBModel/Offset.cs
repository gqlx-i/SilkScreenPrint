using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.DBModel
{

    public partial class Offset : ObservableObjectWithLog
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>
        /// 补偿方式
        /// </summary>
        public int Mode { get; set; }
        public TableSide Side { get; set; }

        private double _x;
        public double X
        {
            get => _x;
            set => SetProperty(ref _x, value);
        }

        private double _y;
        public double Y
        {
            get => _y;
            set => SetProperty(ref _y, value);
        }

        private double _t;
        public double T
        {
            get => _t;
            set => SetProperty(ref _t, value);
        }
    }
}
