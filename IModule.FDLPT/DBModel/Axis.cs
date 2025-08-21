using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using Master.ProtocolHub;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Automation;

namespace IModule.FDLPT.DBModel
{
    /// <summary>
    /// 轴
    /// </summary>
    [SugarTable(TableName = nameof(Axis))]
    public partial class Axis : ObservableObject, IDataTransfer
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

        [ObservableProperty]
        private bool _mainPower;
        private bool _isEnabled = false;
        /// <summary>
        /// 是否具有使能
        /// </summary>
        public bool IsEnabled
        {
            get => _isEnabled;
            set => SetProperty(ref _isEnabled, value);
        } 
        [ObservableProperty]
        private bool _isReady;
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
        [ObservableProperty]
        private bool _discrete;
        [ObservableProperty]
        private bool _continuous;
        [ObservableProperty]
        private bool _synchronized;
        [ObservableProperty]
        private bool _coordinated;
        [ObservableProperty]
        private bool _homing;
        [ObservableProperty]
        private bool _stopping;
        [ObservableProperty]
        private bool _cSP;
        [ObservableProperty]
        private bool _cSV;
        [ObservableProperty]
        private bool _cST;
        [ObservableProperty]
        private bool _error;
        [ObservableProperty]
        private float _cmdPos;
        private float _currentPosition;
        /// <summary>
        /// 轴当前位置
        /// </summary>
        public float CurrentPosition
        {
            get => _currentPosition;
            set 
            { 
                if (value != _currentPosition)
                {
                    _currentPosition = value;
                    PositionChanged?.Invoke(this, value);
                    OnPropertyChanged();
                }            
            }
        }
        private float _currentSpeed;
        /// <summary>
        /// 轴当前速度
        /// </summary>
        public float CurrentSpeed
        {
            get => _currentSpeed;
            set => SetProperty(ref _currentSpeed, value);
        }
        [ObservableProperty]
        private float _actTrq;
        [ObservableProperty]
        private short _errorID;
        
        private float _positon;
        /// <summary>
        /// 绝对位置
        /// </summary>
        public float Position
        {
            get => _positon;
            set => SetProperty(ref _positon, value);
        }

        private float _speed;
        /// <summary>
        /// 速度
        /// </summary>
        public float Speed
        {
            get => _speed;
            set => SetProperty(ref _speed, value);
        }
        private float _compensation;
        /// <summary>
        /// 原点偏移量
        /// </summary>
        public float Compensation
        {
            get => _compensation;
            set => SetProperty(ref _compensation, value);
        }
        #endregion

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

        [SugarColumn(IsIgnore = true)]
        public ushort ReadCount => 1;

        public void ParseSource(byte[] Content)
        {
            if (Content == null)
            {
                return;
            }
            ByteReader reader = new ByteReader(Content);
            MainPower = reader.Read<bool>(0);
            IsEnabled = reader.Read<bool>(1);
            IsReady = reader.Read<bool>(2);
            IsHomed = reader.Read<bool>(3);
            IsPositiveLimit = reader.Read<bool>(4);
            IsNegativeLimit = reader.Read<bool>(5);
            Discrete = reader.Read<bool>(6);
            Continuous = reader.Read<bool>(7);
            Synchronized = reader.Read<bool>(0);
            Coordinated = reader.Read<bool>(1);
            Homing = reader.Read<bool>(2);
            Stopping = reader.Read<bool>(3);
            CSP = reader.Read<bool>(4);
            CSV = reader.Read<bool>(5);
            CST = reader.Read<bool>(6);
            Error = reader.Read<bool>(7);
            CmdPos = reader.Read<float>();
            CurrentPosition = reader.Read<float>();
            CurrentSpeed = reader.Read<float>();
            ActTrq = reader.Read<float>();
            ErrorID = reader.Read<short>();
        }

        public event EventHandler<float> PositionChanged;
        public byte[] ToSource()
        {
            throw new NotImplementedException();
        }
    }
}
