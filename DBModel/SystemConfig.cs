using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using Microsoft.VisualBasic;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.DBModel
{
    [SugarTable(TableName = (nameof(SystemConfig)))]
    public class SystemConfig : ObservableObject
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
        #endregion
    }
}
