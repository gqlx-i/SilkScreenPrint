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
        private ETapeDirection _tapeDirection;
        /// <summary>
        /// 流片方向
        /// </summary>
        public ETapeDirection TapeDirection
        {
            get => _tapeDirection;
            set => SetProperty(ref _tapeDirection, value);
        }

        private bool _isOverPrint;
        /// <summary>
        /// 叠印
        /// </summary>
        public bool IsOverPrint
        {
            get => _isOverPrint;
            set => SetProperty(ref _isOverPrint, value);
        }
        private EPrintType _printType;
        /// <summary>
        /// 印刷类型
        /// </summary>
        public EPrintType PrintType
        {
            get => _printType;
            set => SetProperty(ref _printType, value);
        }

        private bool _isDirectPass;
        /// <summary>
        /// 直通
        /// </summary>
        public bool IsDirectPass
        {
            get => _isDirectPass;
            set => SetProperty(ref _isDirectPass, value);
        }

        private bool _isBeltClear;
        /// <summary>
        /// 皮带清洁
        /// </summary>
        public bool IsBeltClear
        {
            get => _isBeltClear;
            set => SetProperty(ref _isBeltClear, value);
        }

        private bool _isCanUnprintOut;
        /// <summary>
        /// 允许未印出片
        /// </summary>
        public bool IsCanUnprintOut
        {
            get => _isCanUnprintOut;
            set => SetProperty(ref _isCanUnprintOut, value);
        }

        private bool _isIgnoreSilkCheck;
        /// <summary>
        /// 忽略丝网检知
        /// </summary>
        public bool IsIgnoreSilkCheck
        {
            get => _isIgnoreSilkCheck;
            set => SetProperty(ref _isIgnoreSilkCheck, value);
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

        private bool _isCameraOpen;
        /// <summary>
        /// 相机启用
        /// </summary>
        public bool IsCameraOpen
        {
            get => _isCameraOpen;
            set => SetProperty(ref _isCameraOpen, value);
        }

        private bool _isAOICheck;
        /// <summary>
        /// AOI检测启用
        /// </summary>
        public bool IsAOICheck
        {
            get => _isAOICheck;
            set => SetProperty(ref _isAOICheck, value);
        }

        private bool _isScraperInkBladePreAction;
        /// <summary>
        /// 刮墨刀预动作
        /// </summary>
        public bool IsScraperInkBladePreAction
        {
            get => _isScraperInkBladePreAction;
            set => SetProperty(ref _isScraperInkBladePreAction, value);
        }
        private bool _isDifferentExposureTimeDelay;
        /// <summary>
        /// 分开曝光启用
        /// </summary>
        public bool IsDifferentExposureTimeDelay
        {
            get => _isDifferentExposureTimeDelay;
            set => SetProperty(ref _isDifferentExposureTimeDelay, value);
        }
        private bool _isAutoRollPaper;
        /// <summary>
        /// 自动卷纸控制
        /// </summary>
        public bool IsAutoRollPaper
        {
            get => _isAutoRollPaper;
            set => SetProperty(ref _isAutoRollPaper, value);
        }

        private bool _isTopLightOpen;
        /// <summary>
        /// 上光源启用
        /// </summary>
        public bool IsTopLightOpen
        {
            get => _isTopLightOpen;
            set => SetProperty(ref _isTopLightOpen, value);
        }

        private bool _isNoProductPrint;
        /// <summary>
        /// 无片印刷
        /// </summary>
        public bool IsNoProductPrint
        {
            get => _isNoProductPrint;
            set => SetProperty(ref _isNoProductPrint, value);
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
        private bool _isShowWaferId;
        /// <summary>
        /// 显示WaferId
        /// </summary>
        public bool IsShowWaferId
        {
            get => _isShowWaferId;
            set => SetProperty(ref _isShowWaferId, value);
        }
        #endregion

        #region 路径设置
        private string _imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestImg");
        public string ImagePath
        {
            get => _imagePath;
            set => SetProperty(ref _imagePath, value);
        }
        #endregion
    }
}
