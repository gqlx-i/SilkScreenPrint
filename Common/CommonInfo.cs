using IModule.FDLPT.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace IModule.FDLPT.Common
{
    public class CommonInfo
    {
        /// <summary>
        /// Demo程序
        /// </summary>
        public static bool Demo { get; } = false;

        public static int TableNum { get; } = 4;

        /// <summary>
        /// 需要加工的台面
        /// </summary>
        public static TableSide ProcessSide { get; } = TableSide.Right;

        /// <summary>
        /// PLC解析文件的地址
        /// </summary>
        public static string PLCFile { get; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "OPC.csv");//"C:\\Users\\Lenovo\\Desktop\\新建.csv";
        public static string PLCDescriptionFile { get; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "OPC_D.csv");//"C:\\Users\\Lenovo\\Desktop\\新建.csv";

        public static string AlarmInfoFile { get; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AlarmInfo.csv");

        /// <summary>
        /// Alarm数据刷新间隔，单位：毫秒ms
        /// </summary>
        public static int RefreshInterval { get; } = 10 * 10;

        /// <summary>
        /// 标定文件数据存放目录
        /// </summary>
        public static string CalibrationFileDirectory { get; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Calibration");
        public static string ParameterFileDirectory { get; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Parameter");

        /// <summary>
        /// 标定图片存放目录
        /// </summary>
        public static string CalibrationImageDirectory { get; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "CalibrationImage");
        public static string NGImageDirectory { get; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "SplintersImage");

        /// <summary>
        /// 标定板图纸坐标
        /// </summary>
        public static Dictionary<CameraId, List<HPointXY>> WorldPoint { get; set; }

        public static CameraId[] MarkCamIdGroup { get; } = [CameraId.Mark1, CameraId.Mark2, CameraId.Mark3, CameraId.Mark4];
        public static CameraId[] TopCamIdGroup { get; } = [CameraId.Mark1, CameraId.Mark2, CameraId.Check, CameraId.Mark3, CameraId.Mark4];
    }
}
