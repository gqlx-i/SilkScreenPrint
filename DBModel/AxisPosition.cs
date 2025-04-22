using IModule.FDLPT.Common;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.DBModel
{
    /// <summary>
    /// 轴点位
    /// </summary>
    [SugarTable(TableName = (nameof(AxisPosition)))]
    public partial class AxisPosition : ObservableObjectWithLog
    {
        #region Property
        private int _id;
        /// <summary>
        /// 点位唯一标识
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }
        private int _axisId;
        /// <summary>
        /// 所属轴Id
        /// </summary>
        public int AxisId
        {
            get => _axisId;
            set => SetProperty(ref _axisId, value);
        }
        private string _name;
        /// <summary>
        /// 点位名称
        /// </summary>
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        private double _position;
        /// <summary>
        /// 点位位置
        /// </summary>
        public double Position
        {
            get => _position;
            set => SetProperty(ref _position, value);
        }

        private double _velocity;
        /// <summary>
        /// 运动速度
        /// </summary>
        public double Velocity
        {
            get => _velocity;
            set => SetProperty(ref _velocity, value);
        }

        private double _tolerance = 0.01;
        /// <summary>
        /// 到位误差
        /// </summary>
        public double Tolerance
        {
            get => _tolerance;
            set => SetProperty(ref _tolerance, value);
        }

        private bool _isInPosition;
        /// <summary>
        /// 是否在位
        /// </summary>
        public bool IsInPosition
        {
            get => _isInPosition;
            set => SetProperty(ref _isInPosition, value);
        }
        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="axisId">所属轴Id</param>
        /// <param name="id">点位Id</param>
        /// <param name="name">点位名称</param>
        /// <param name="position">点位位置</param>
        public AxisPosition(int axisId, int id, string name, double position)
        {
            _axisId = axisId;
            _id = id;
            _name = name;
            _position = position;
        }
        /// <summary>
        /// 数据库使用
        /// </summary>
        public AxisPosition()
        {

        }
    }
}
