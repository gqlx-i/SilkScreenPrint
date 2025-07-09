using IModule.FDLPT.Model;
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
        public static bool Demo { get; set; } = true;

        public static int TableNum { get; } = 4;

        /// <summary>
        /// 需要加工的台面
        /// </summary>
        public static TableSide ProcessSide { get; set; } = TableSide.Right;

        /// <summary>
        /// PLC解析文件的地址
        /// </summary>
        public static string PLCFile { get; set; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "OPC.csv");//"C:\\Users\\Lenovo\\Desktop\\新建.csv";
        public static string PLCDescriptionFile { get; set; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "OPC_D.csv");//"C:\\Users\\Lenovo\\Desktop\\新建.csv";

        /// <summary>
        /// 报警数据长度，单位：位 （可以从plc文件中解析）
        /// </summary>
        public static ushort AlarmDataLength { get; set; } = 10;

        /// <summary>
        /// Alarm数据刷新间隔，单位：毫秒ms
        /// </summary>
        public static int RefreshInterval { get; set; } = 10 * 10;

        /// <summary>
        /// 标定文件数据存放目录
        /// </summary>
        public static string CalibrationFileDirectory { get; set; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Calibration");
        public static string ParameterFileDirectory { get; set; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Parameter");
        public static string NGImageDirectory { get; set; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Splinters");

        public static Dictionary<CameraId, List<HPointXY>> WorldPoint { get; set; }

        public static CameraId[] MarkCamIdGroup { get; } = [CameraId.Camera1, CameraId.Camera3, CameraId.Camera7, CameraId.Camera9];
        public static CameraId[] TopCamIdGroup { get; } = [CameraId.Camera1, CameraId.Camera3, CameraId.Camera5, CameraId.Camera7, CameraId.Camera9];
    }
}
