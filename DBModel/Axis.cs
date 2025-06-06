using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace IModule.FDLPT.DBModel
{
    /// <summary>
    /// 轴
    /// </summary>
    [SugarTable(TableName = nameof(Axis))]
    public class Axis : ObservableObjectWithLog
    {
        #region Property
        private int _axisId;
        /// <summary>
        /// 轴Id（唯一标识）
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public int AxisId
        {
            get => _axisId;
            set => SetProperty(ref _axisId, value);
        }
        private string _axisName;
        /// <summary>
        /// 轴名称
        /// </summary>
        public string AxisName
        {
            get => _axisName;
            set => SetProperty(ref _axisName, value);
        }
        private double _currentPosition;
        /// <summary>
        /// 轴当前位置
        /// </summary>
        public double CurrentPosition
        {
            get => _currentPosition;
            set => SetProperty(ref _currentPosition, value);
        }
        private double _currentSpeed;
        /// <summary>
        /// 轴当前速度
        /// </summary>
        public double CurrentSpeed
        {
            get => _currentSpeed;
            set => SetProperty(ref _currentSpeed, value);
        }
        private double _absolutePositon;
        /// <summary>
        /// 绝对位置
        /// </summary>
        public double AbsolutePosition
        {
            get => _absolutePositon;
            set => SetProperty(ref _absolutePositon, value);
        }
        private double _relativeDistance;
        /// <summary>
        /// 相对距离
        /// </summary>
        public double RelativeDistance
        {
            get => _relativeDistance;
            set => SetProperty(ref _relativeDistance, value);
        }
        private double _jogSpeed;
        /// <summary>
        /// Jog速度
        /// </summary>
        public double JogSpeed
        {
            get => _jogSpeed;
            set => SetProperty(ref _jogSpeed, value);
        }
        private double _moveSpeed;
        /// <summary>
        /// 移动速度
        /// </summary>
        public double MoveSpeed
        {
            get => _moveSpeed;
            set => SetProperty(ref _moveSpeed, value);
        }
        private bool _isMoving = false;
        /// <summary>
        /// 是否正在移动
        /// </summary>
        public bool IsMoving
        {
            get => _isMoving;
            set => SetProperty(ref _isMoving, value);
        }
        private bool _isEnabled = false;
        /// <summary>
        /// 是否具有使能
        /// </summary>
        public bool IsEnabled
        {
            get => _isEnabled;
            set => SetProperty(ref _isEnabled, value);
        }
        private bool _isHomed = false;
        /// <summary>
        /// 是否回零
        /// </summary>
        public bool IsHomed
        {
            get => _isHomed;
            set => SetProperty(ref _isHomed, value);
        }
        private bool _isPositiveLimit = false;
        /// <summary>
        /// 是否触碰正极限
        /// </summary>
        public bool IsPositiveLimit
        {
            get => _isPositiveLimit;
            set => SetProperty(ref _isPositiveLimit, value);
        }
        private bool _isNegativeLimit = false;
        /// <summary>
        /// 是否触碰负极限
        /// </summary>
        public bool IsNegativeLimit
        {
            get => _isNegativeLimit;
            set => SetProperty(ref _isNegativeLimit, value);
        }

        private ObservableCollection<AxisPosition> _axisPositions;
        /// <summary>
        /// 轴点位集合
        /// </summary>
        [Navigate(NavigateType.OneToMany, nameof(AxisPosition.AxisId))]
        public ObservableCollection<AxisPosition> AxisPositions
        {
            get => _axisPositions;
            set => SetProperty(ref _axisPositions, value);
        }
        #endregion
        private AxisPosition _selectedAxisPosition;
        /// <summary>
        /// 所选点位
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public AxisPosition SelectedAxisPosition
        {
            get => _selectedAxisPosition;
            set => SetProperty(ref _selectedAxisPosition, value);
        }
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="axisId">轴Id</param>
        public Axis(int axisId)
        {
            _axisId = axisId;
        }
        /// <summary>
        /// 数据库使用
        /// </summary>
        public Axis()
        {
        }
    }
}
