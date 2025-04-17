using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Common
{
    public class CommonInfo
    {
        /// <summary>
        /// Demo程序
        /// </summary>
        public static bool Demo = true;
        /// <summary>
        /// PLC解析文件的地址
        /// </summary>
        public static string PLCFile { get; set; } = "D:\\hpc\\FDLPT_M\\IModule.FDLPT\\PLC.csv";
        /// <summary>
        /// PLC连接地址
        /// </summary>
        public static string IPAddr { get; set; } = "127.0.0.1";
        /// <summary>
        /// PLC连接端口
        /// </summary>
        public static int Port { get; set; } = 502;
        /// <summary>
        /// PLC数据首地址
        /// </summary>
        public static int StartAddr { get; set; }

        /// <summary>
        /// 报警数据长度，单位：位 （可以从plc文件中解析）
        /// </summary>
        public static ushort AlarmDataLength { get; set; } = 10;
        /// <summary>
        /// Alarm数据刷新间隔，单位：毫秒ms
        /// </summary>
        public static int RefreshInterval { get; set; } = 100 * 3;

        /// <summary>
        /// 标定文件数据存放目录
        /// </summary>
        public static string CalibrationFileDirectory { get; set; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Calibration");
    }
}
