using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using Microsoft.VisualBasic;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.DBModel
{
    [SugarTable(TableName = (nameof(SystemConfig)))]
    public partial class SystemConfig : ObservableObject
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>
        /// 当前产品Id
        /// </summary>
        public int ProductId { get; set; }

        #region PLC
        private string _localIP;
        /// <summary>
        /// 本地 IP地址
        /// </summary>
        public string LocalIP
        {
            get => _localIP;
            set => SetProperty(ref _localIP, value);
        }
        private string _remoteIP;
        /// <summary>
        /// PLC IP地址
        /// </summary>
        public string RemoteIP
        {
            get => _remoteIP;
            set => SetProperty(ref _remoteIP, value);
        }

        private double _port;
        /// <summary>
        /// PLC 端口号
        /// </summary>
        public double Port
        {
            get => _port;
            set => SetProperty(ref _port, value);
        }

        private double _writeInterval;
        /// <summary>
        /// PLC 写入间隔
        /// </summary>
        public double WriteInterval
        {
            get => _writeInterval;
            set => SetProperty(ref _writeInterval, value);
        }

        private double _readInterval;
        /// <summary>
        /// PLC 读取间隔
        /// </summary>
        public double ReadInterval
        {
            get => _readInterval;
            set => SetProperty(ref _readInterval, value);
        }

        private bool _isCheckConnectError;
        /// <summary>
        /// 检查连接异常
        /// </summary>
        public bool IsCheckConnectError
        {
            get => _isCheckConnectError;
            set => SetProperty(ref _isCheckConnectError, value);
        }
        #endregion

        #region 冷水机
        private double _cwmSerialPort;
        /// <summary>
        /// 冷水机串口号
        /// </summary>
        public double CWMSerialPort
        {
            get => _cwmSerialPort;
            set => SetProperty(ref _cwmSerialPort, value);
        }

        private double _cwmBaudRate;
        /// <summary>
        /// 冷水机波特率
        /// </summary>
        public double CWMBaudRate
        {
            get => _cwmBaudRate;
            set => SetProperty(ref _cwmBaudRate, value);
        }

        private Parity _cwmParity;
        /// <summary>
        /// 冷水机奇偶校验
        /// </summary>
        public Parity CWMParity
        {
            get => _cwmParity;
            set => SetProperty(ref _cwmParity, value);
        }

        private double _cwmDataBits;
        /// <summary>
        /// 冷水机数据位
        /// </summary>
        public double CWMDataBits
        {
            get => _cwmDataBits;
            set => SetProperty(ref _cwmDataBits, value);
        }

        private StopBits _cwmStopBits;
        /// <summary>
        /// 冷水机停止位
        /// </summary>
        public StopBits CWMStopBits
        {
            get => _cwmStopBits;
            set => SetProperty(ref _cwmStopBits, value);
        }

        /// <summary>
        /// 冷水机启用
        /// </summary>
        private bool _isCWMEnable;
        public bool IsCWMEnable
        {
            get => _isCWMEnable;
            set => SetProperty(ref _isCWMEnable, value);
        }

        /// <summary>
        /// 冷书机监控启用
        /// </summary>
        private bool _isCWMMonitorEnable;
        public bool IsCWMMonitorEnable
        {
            get => _isCWMMonitorEnable;
            set => SetProperty(ref _isCWMMonitorEnable, value);
        }
        #endregion

        #region 测距仪
        private double _altimeterSerialPort;
        /// <summary>
        /// 测高仪串口号
        /// </summary>
        public double AltimeterSerialPort
        {
            get => _altimeterSerialPort;
            set => SetProperty(ref _altimeterSerialPort, value);
        }

        private double _altimeterBaudRate;
        /// <summary>
        /// 测高仪波特率
        /// </summary>
        public double AltimeterBaudRate
        {
            get => _altimeterBaudRate;
            set => SetProperty(ref _altimeterBaudRate, value);
        }

        private Parity _altimeterParity;
        /// <summary>
        /// 测高仪奇偶校验
        /// </summary>
        public Parity AltimeterParity
        {
            get => _altimeterParity;
            set => SetProperty(ref _altimeterParity, value);
        }

        private double _altimeterDataBits;
        /// <summary>
        /// 测高仪数据位
        /// </summary>
        public double AltimeterDataBits
        {
            get => _altimeterDataBits;
            set => SetProperty(ref _altimeterDataBits, value);
        }

        private StopBits _altimeterStopBits;
        /// <summary>
        /// 测高仪停止位
        /// </summary>
        public StopBits AltimeterStopBits
        {
            get => _altimeterStopBits;
            set => SetProperty(ref _altimeterStopBits, value);
        }
        #endregion

        #region 印刷设置
        private TableId _inProductTable;
        /// <summary>
        /// 印片称重进片台盘
        /// </summary>
        [Display(Name = "进片台面", GroupName = "PrintSetting")]
        public TableId InProductTable
        {
            get => _inProductTable;
            set => SetProperty(ref _inProductTable, value);
        }
        private bool _isTableMissCornerDetect;
        /// <summary>
        /// 台面缺角检测
        /// </summary>
        public bool IsTableMissCornerDetect
        {
            get => _isTableMissCornerDetect;
            set => SetProperty(ref _isTableMissCornerDetect, value);
        }
        private bool _isSizeDetect;
        /// <summary>
        /// 尺寸检测
        /// </summary>
        public bool IsSizeDetect
        {
            get => _isSizeDetect;
            set => SetProperty(ref _isSizeDetect, value);
        }

        private EPrintMachineType _printMachineType;
        /// <summary>
        /// 印刷机类型
        /// </summary>
        [Display(Name = "印刷机类型", GroupName = "PrintSetting")]
        public EPrintMachineType PrintMachineType
        {
            get => _printMachineType;
            set => SetProperty(ref _printMachineType, value);
        }

        private ETapeDirection _tapeDirection;
        /// <summary>
        /// 流片方向
        /// </summary>
        [Display(Name = "流片方向", GroupName = "PrintSetting")]
        public ETapeDirection TapeDirection
        {
            get => _tapeDirection;
            set => SetProperty(ref _tapeDirection, value);
        }

        private bool _isIgnoreSilkCheck;
        /// <summary>
        /// 忽略丝网检知
        /// </summary>
        [Display(Name = "忽略丝网检知", GroupName = "PrintSetting")]
        public bool IsIgnoreSilkCheck
        {
            get => _isIgnoreSilkCheck;
            set => SetProperty(ref _isIgnoreSilkCheck, value);
        }

        private bool _isShowCornerAngle;
        /// <summary>
        /// 显示四角角度
        /// </summary>
        [Display(Name = "显示四角角度", GroupName = "PrintSetting")]
        public bool IsShowCornerAngle
        {
            get => _isShowCornerAngle;
            set => SetProperty(ref _isShowCornerAngle, value);
        }

        private bool _isMonitorSilkGap;
        /// <summary>
        /// 网距检测开启
        /// </summary>
        [Display(Name = "网距检测开启", GroupName = "PrintSetting")]
        public bool IsMonitorSilkGap
        {
            get => _isMonitorSilkGap;
            set => SetProperty(ref _isMonitorSilkGap, value);
        }

        private bool _isSoftTrigger;
        /// <summary>
        /// 软触发
        /// </summary>
        [Display(Name = "软触发", GroupName = "PrintSetting")]
        public bool IsSoftTrigger
        {
            get => _isSoftTrigger;
            set => SetProperty(ref _isSoftTrigger, value);
        }

        private bool _isConnectStove;
        /// <summary>
        /// 接炉子
        /// </summary>
        [Display(Name = "接炉子", GroupName = "PrintSetting")]
        public bool IsConnectStove
        {
            get => _isConnectStove;
            set => SetProperty(ref _isConnectStove, value);
        }

        private bool _isOverPrint;
        /// <summary>
        /// 叠印
        /// </summary>
        [Display(Name = "叠印", GroupName = "PrintSetting")]
        public bool IsOverPrint
        {
            get => _isOverPrint;
            set => SetProperty(ref _isOverPrint, value);
        }

        private bool _isSingleCrystal;
        /// <summary>
        /// 单晶
        /// </summary>
        [Display(Name = "单晶", GroupName = "PrintSetting")]
        public bool IsSingleCrystal
        {
            get => _isSingleCrystal;
            set => SetProperty(ref _isSingleCrystal, value);
        }

        private bool _isAOICheck;
        /// <summary>
        /// AOI检测启用
        /// </summary>
        [Display(Name = "AOI检测启用", GroupName = "PrintSetting")]
        public bool IsAOICheck
        {
            get => _isAOICheck;
            set => SetProperty(ref _isAOICheck, value);
        }

        private bool _isAOILift;
        /// <summary>
        /// AOI检测顶起
        /// </summary>
        [Display(Name = "AOI检测顶起", GroupName = "PrintSetting")]
        public bool IsAOILift
        {
            get => _isAOILift;
            set => SetProperty(ref _isAOILift, value);
        }

        private bool _isLogCamInfo;
        /// <summary>
        /// 相机日志开启
        /// </summary>
        [Display(Name = "相机日志开启", GroupName = "PrintSetting")]
        public bool IsLogCamInfo
        {
            get => _isLogCamInfo;
            set => SetProperty(ref _isLogCamInfo, value);
        }

        private bool _isLogPrintOffset;
        /// <summary>
        /// 印刷补偿日志开启
        /// </summary>
        [Display(Name = "印刷补偿日志开启", GroupName = "PrintSetting")]
        public bool IsLogPrintOffset
        {
            get => _isLogPrintOffset;
            set => SetProperty(ref _isLogPrintOffset, value);
        }

        private bool _isSaveNGImage;
        /// <summary>
        /// Mark点异常图片保存
        /// </summary>
        [Display(Name = "Mark点异常图片保存", GroupName = "PrintSetting")]
        public bool IsSaveNGImage
        {
            get => _isSaveNGImage;
            set => SetProperty(ref _isSaveNGImage, value);
        }

        private bool _isLogMarkDistance;
        /// <summary>
        /// 记录Mark间距
        /// </summary>
        [Display(Name = "记录Mark间距", GroupName = "PrintSetting")]
        public bool IsLogMarkDistance
        {
            get => _isLogMarkDistance;
            set => SetProperty(ref _isLogMarkDistance, value);
        }

        private bool _isContinueLayoutLocation;
        /// <summary>
        /// 启用连续轮廓定位
        /// </summary>
        [Display(Name = "启用连续轮廓定位", GroupName = "PrintSetting")]
        public bool IsContinueLayoutLocation
        {
            get => _isContinueLayoutLocation;
            set => SetProperty(ref _isContinueLayoutLocation, value);
        }

        private double _continueLayoutLocationNum;
        /// <summary>
        /// 连续片数
        /// </summary>
        [Display(Name = "连续片数", GroupName = "PrintSetting")]
        public double ContinueLayoutLocationNum
        {
            get => _continueLayoutLocationNum;
            set => SetProperty(ref _continueLayoutLocationNum, value);
        }

        private bool _isWeighing;
        /// <summary>
        /// 称重功能开启
        /// </summary>
        [Display(Name = "称重功能开启", GroupName = "PrintSetting")]
        public bool IsWeighing
        {
            get => _isWeighing;
            set => SetProperty(ref _isWeighing, value);
        }

        private double _weighingOffset;
        /// <summary>
        /// 称重间补偿值
        /// </summary>
        [Display(Name = "称重间补偿值", GroupName = "PrintSetting")]
        public double WeighingOffset
        {
            get => _weighingOffset;
            set => SetProperty(ref _weighingOffset, value);
        }

        private double _machineId;
        /// <summary>
        /// 设备号
        /// </summary>
        [Display(Name = "设备号", GroupName = "PrintSetting")]
        public double MachineId
        {
            get => _machineId;
            set => SetProperty(ref _machineId, value);
        }

        private bool _isCameraOpen;
        /// <summary>
        /// 相机启用
        /// </summary>
        [Display(Name = "相机启用", GroupName = "PrintSetting")]
        public bool IsCameraOpen
        {
            get => _isCameraOpen;
            set => SetProperty(ref _isCameraOpen, value);
        }

        private bool _isNoProductPrint;
        /// <summary>
        /// 无片印刷
        /// </summary>
        [Display(Name = "无片印刷", GroupName = "PrintSetting")]
        public bool IsNoProductPrint
        {
            get => _isNoProductPrint;
            set => SetProperty(ref _isNoProductPrint, value);
        }

        private bool _isIdleOver;
        /// <summary>
        /// 空闲超时启用
        /// </summary>
        [Display(Name = "空闲超时启用", GroupName = "PrintSetting")]
        public bool IsIdleOver
        {
            get => _isIdleOver;
            set => SetProperty(ref _isIdleOver, value);
        }

        private bool _isRunOver;
        /// <summary>
        /// 运行超时启用
        /// </summary>
        [Display(Name = "运行超时启用", GroupName = "PrintSetting")]
        public bool IsRunOver
        {
            get => _isRunOver;
            set => SetProperty(ref _isRunOver, value);
        }

        private double _idleOverTime;
        /// <summary>
        /// 空闲超时设置
        /// </summary>
        [Display(Name = "空闲超时设置", GroupName = "PrintSetting")]
        public double IdleOverTime
        {
            get => _idleOverTime;
            set => SetProperty(ref _idleOverTime, value);
        }

        private double _runOverTime;
        /// <summary>
        /// 运行超时设置
        /// </summary>
        [Display(Name = "运行超时设置", GroupName = "PrintSetting")]
        public double RunOverTime
        {
            get => _runOverTime;
            set => SetProperty(ref _runOverTime, value);
        }

        private EPrintType _printType;
        /// <summary>
        /// 印刷类型
        /// </summary>
        [Display(Name = "印刷类型", GroupName = "PrintSetting")]
        public EPrintType PrintType
        {
            get => _printType;
            set => SetProperty(ref _printType, value);
        }

        private bool _isSmartCache;
        /// <summary>
        /// 智能缓存
        /// </summary>
        [Display(Name = "智能缓存", GroupName = "PrintSetting")]
        public bool IsSmartCache
        {
            get => _isSmartCache;
            set => SetProperty(ref _isSmartCache, value);
        }

        private bool _isDirectPass;
        /// <summary>
        /// 直通
        /// </summary>
        [Display(Name = "直通", GroupName = "PrintSetting")]
        public bool IsDirectPass
        {
            get => _isDirectPass;
            set => SetProperty(ref _isDirectPass, value);
        }

        private bool _isDisCharge;
        /// <summary>
        /// 排空
        /// </summary>
        [Display(Name = "排空", GroupName = "PrintSetting")]
        public bool IsDisCharge
        {
            get => _isDisCharge;
            set => SetProperty(ref _isDisCharge, value);
        }

        private bool _isBeltClear;
        /// <summary>
        /// 皮带清洁
        /// </summary>
        [Display(Name = "皮带清洁", GroupName = "PrintSetting")]
        public bool IsBeltClear
        {
            get => _isBeltClear;
            set => SetProperty(ref _isBeltClear, value);
        }

        private bool _isCanUnprintOut;
        /// <summary>
        /// 允许未印出片
        /// </summary>
        [Display(Name = "允许未印出片", GroupName = "PrintSetting")]
        public bool IsCanUnprintOut
        {
            get => _isCanUnprintOut;
            set => SetProperty(ref _isCanUnprintOut, value);
        }
        #endregion
    }
}
