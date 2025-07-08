using HandyControl.Controls;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using Master.Core.Module;
using MathNet.Numerics;
using MathNet.Numerics.Interpolation;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Xml.Serialization;

namespace IModule.FDLPT.Common
{
    public partial class CameraCalibrationData : ObservableObject
    {
        public Dictionary<CameraId, IntrinsicData> IntrinsicDatas { get; set; }

        // 旋转中心标定（仅相机4）
        public RotateCalibrationData CamToRotateCalibration { get; set; }

        // 九点标定（仅相机4）
        public NineCalibrationData CamToNineCalibration { get; set; }

        /// <summary>
        /// 外参标定数据（按台面和相机组）
        /// </summary>
        public Dictionary<TableId, TableData> CamToTableCalibration { get; set; }

        /// <summary>
        /// 基准位置示教
        /// </summary>
        public Dictionary<TableId, TableBenchmarkTeachingData> TableBenchmarkTeachingData { get; set; }

        public CameraCalibrationData()
        {
            //InitializeSystem();
            IntrinsicDatas = LoadParameter<Dictionary<CameraId, IntrinsicData>>("IntrinsicCalibrationData.json") ?? new Dictionary<CameraId, IntrinsicData>();
            CamToRotateCalibration = LoadParameter<RotateCalibrationData>("RotateCalibrationData.json") ?? new RotateCalibrationData() { CameraId = CameraId.Camera4 };
            CamToNineCalibration = LoadParameter<NineCalibrationData>("NineCalibrationData.json") ?? new NineCalibrationData() { CameraId = CameraId.Camera4 };
            CamToTableCalibration = LoadParameter<Dictionary<TableId, TableData>>("ExtrinsicCalibrationData.json") ?? new Dictionary<TableId, TableData>();
            TableBenchmarkTeachingData = LoadParameter<Dictionary<TableId, TableBenchmarkTeachingData>>("BenchmarkTeachingData.json") ?? new Dictionary<TableId, TableBenchmarkTeachingData>();
        }

        private void InitializeSystem()
        {
            // 初始化外参数据结构（所有台面）
            foreach (TableId table in Enum.GetValues<TableId>())
            {
                CamToTableCalibration[table] = new TableData(table);
                TableBenchmarkTeachingData[table] = new TableBenchmarkTeachingData(table);
            }
            foreach(var cam in Enum.GetValues<CameraId>())
            {
                if (!IntrinsicDatas.ContainsKey(cam))
                {
                    IntrinsicDatas[cam] = new IntrinsicData();
                }
            }
        }

        public T LoadParameter<T>(string file)
        {
            try
            {
                file = Path.Combine(CommonInfo.CalibrationFileDirectory, file);
                // 确保calibration文件夹存在
                if (!File.Exists(file))
                {
                    //MessageBox.Show("没有历史数据，请先保存数据。");
                    return default;
                }

                // 读取并反序列化数据
                var jsonData = File.ReadAllText(file);
                return JsonConvert.DeserializeObject<T>(jsonData);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载失败: {ex.Message}");
                LogManager.GetInstance().Log(ELogType.Error, $"加载失败: {ex.Message}");
                return default;
            }
        }
    }

    // 标定类型
    public enum CalibrationType
    {
        IntrinsicParam,      // 内参标定
        RotationCenter,      // 旋转中心标定
        NinePoints,          // 九点标定
        ExtrinsicParam       // 外参标定
    }

    /// <summary>
    /// 旋转中心数据
    /// </summary>
    public partial class RotateCalibrationData : CALDataBase
    {
        public CameraId CameraId { get; set; }

        /// <summary>
        /// 旋转方向
        /// </summary>
        [ObservableProperty]
        private int _rotateDirection;

        /// <summary>
        /// 旋转角度补偿的比值
        /// </summary>
        public double? AngleRate
        {
            get => hAngleRate?.D;

            set
            {
                hAngleRate?.Dispose();
                SetProperty(ref hAngleRate, value);
            }
        }

        /// <summary>
        /// 旋转角度补偿的比值(Halcon格式)
        /// </summary>
        [JsonIgnore]
        public HTuple? HAngleRate
        {
            get => hAngleRate;
            private set => AngleRate = value;
        }
        HTuple? hAngleRate;
        /// <summary>
        /// 标定出来的角度与Motion
        /// </summary>
        public double? Angle
        {
            get => hAngle?.D;
            set
            {
                hAngle?.Dispose();
                SetProperty(ref hAngle, value);
            }

        }
        /// <summary>
        /// 标定出来的角度与Motion(Halcon格式)
        /// </summary>
        [JsonIgnore]
        public HTuple? HAngle
        {
            get => hAngle;
            private set => Angle = value;
        }
        HTuple? hAngle;

        /// <summary>
        /// 中心点坐标
        /// </summary>
        public HPointRC? CenterPoint
        {
            get => centerPoint;

            set => SetProperty(ref centerPoint, value);
        }
        HPointRC? centerPoint;

        /// <summary>
        /// 中心点坐标在Motion中的坐标
        /// </summary>
        public HPointXY? CenterPointInMotion
        {
            get => centerPointInMotion;

            set => SetProperty(ref centerPointInMotion, value);
        }
        HPointXY? centerPointInMotion;

        // 旋转中心标定参数
        [ObservableProperty]
        private double _startAngle = 0;
        [ObservableProperty]
        private double _endAngle = 0;
        [ObservableProperty]
        private double _intervalAngle = 0;

        // 插值器
        public double[] RowFit { get; set; }
        public double[] ColumnFit { get; set; }
    }

    /// <summary>
    /// 九点标定数据
    /// </summary>
    public partial class NineCalibrationData : CALDataBase
    {
        public CameraId CameraId { get; set; }
        /// <summary>
        /// 标定结果
        /// </summary>

        // 九点标定参数
        [ObservableProperty]
        private double _startX = 0;
        [ObservableProperty]
        private double _startY = 0;
        [ObservableProperty]
        private double _endX = 0;
        [ObservableProperty]
        private double _endY = 0;
        [ObservableProperty]
        private double _intervalX = 0;
        [ObservableProperty]
        private double _intervalY = 0;

        /// <summary>
        /// 清除标定数据
        /// </summary>
        public override void ClearCalData()
        {
            base.ClearCalData();
        }
    }

    public partial class IntrinsicData : ObservableObject
    {
        /// <summary>
        /// 相机内参
        /// </summary>
        public object[]? CamParam
        {
            get => hCamParam?.RawData.ToOArr();

            set
            {
                if (value != null)
                {
                    SetProperty(ref hCamParam, new HCamPar(value));
                }
                else
                {
                    SetProperty(ref hCamParam, null);
                }
            }
        }
        /// <summary>
        /// 相机内参(Halcon格式)
        /// </summary>
        [JsonIgnore]
        public HCamPar? HCamParam
        {
            get => hCamParam;

            private set => CamParam = value?.RawData.ToOArr();
        }

        HCamPar? hCamParam = new();
    }

    /// <summary>
    /// 台盘外参
    /// </summary>
    public partial class TableData : ObservableObject
    {
        public TableId TableId { get; set; }
        [ObservableProperty]
        private ObservableCollection<ExtrinsicCalibrationData> _cameraExtrinsicDatas;

        public double[]? Result
        {
            get => hResult?.DArr;

            set
            {

                hResult?.Dispose();
                SetProperty(ref hResult, value);

            }
        }

        /// <summary>
        /// 标定结果(Halcon格式)
        /// </summary>
        [JsonIgnore]
        public HTuple? HResult
        {
            get => hResult;
            private set => Result = value;
        }
        HTuple? hResult;
        
        public TableData(TableId tableId)
        {
            TableId = tableId;
            CameraExtrinsicDatas = new ObservableCollection<ExtrinsicCalibrationData>();
            CameraExtrinsicDatas.Add(new ExtrinsicCalibrationData(CameraId.Camera1));
            CameraExtrinsicDatas.Add(new ExtrinsicCalibrationData(CameraId.Camera3));
            CameraExtrinsicDatas.Add(new ExtrinsicCalibrationData(CameraId.Camera4));
            CameraExtrinsicDatas.Add(new ExtrinsicCalibrationData(CameraId.Camera5));
            CameraExtrinsicDatas.Add(new ExtrinsicCalibrationData(CameraId.Camera7));
            CameraExtrinsicDatas.Add(new ExtrinsicCalibrationData(CameraId.Camera9));
        }
    }

    /// <summary>
    /// 相机外参标定数据
    /// </summary>
    public partial class ExtrinsicCalibrationData : CALDataBase
    {
        /// <summary>
        /// 清除标定数据
        /// </summary>
        public override void ClearCalData()
        {
            base.ClearCalData();
            Pose = new object[0];
            Error = 0;
        }
        public TableId TableId { get; set; }
        public TableSide TableSide { get; set; }
        public CameraId CameraId { get; set; }
        [ObservableProperty]
        private double _error;
        /// <summary>
        /// Pose
        /// </summary>
        public object[]? Pose
        {
            get => hPose?.ToOArr();
            set
            {
                hPose?.Dispose();
                if (value != null)
                {
                    SetProperty(ref hPose, value);
                }
                else
                {
                    SetProperty(ref hPose, null);
                }
            }

        }

        /// <summary>
        /// Pose(Halcon格式)
        /// </summary>
        [JsonIgnore]
        public HTuple? HPose
        {
            get => hPose;
            private set => Pose = value?.ToOArr();
        }
        HTuple? hPose = new();

        public ExtrinsicCalibrationData()
        {
        }
        public ExtrinsicCalibrationData(CameraId cameraId)
        {
            CameraId = cameraId;
        }
    }

    public partial class TableBenchmarkTeachingData : ObservableObject
    {
        public TableId TableId { get; set; }

        [ObservableProperty]
        private List<BenchmarkTeachingData> _benchmarkTeachingDatas;

        public TableBenchmarkTeachingData(TableId tableId)
        {
            TableId = tableId;
            BenchmarkTeachingDatas = new List<BenchmarkTeachingData>();
            BenchmarkTeachingDatas.Add(new BenchmarkTeachingData(CameraId.Camera1));
            BenchmarkTeachingDatas.Add(new BenchmarkTeachingData(CameraId.Camera3));
            BenchmarkTeachingDatas.Add(new BenchmarkTeachingData(CameraId.Camera7));
            BenchmarkTeachingDatas.Add(new BenchmarkTeachingData(CameraId.Camera9));
        }
    }

    public partial class BenchmarkTeachingData : ObservableObject
    {
        public CameraId CameraId { get; set; }
        [ObservableProperty]
        private HPointRC _basePosition;

        public BenchmarkTeachingData(CameraId cameraId)
        {
            CameraId = cameraId;
            BasePosition = new HPointRC();
        }
    }

    /// <summary>
    /// 标定基础数据
    /// </summary>
    public class CALDataBase : ObservableObject
    {
        /// <summary>
        /// 数据点坐标
        /// </summary>
        public ObservableCollection<CalibrationPoint> CalibrationPoints
        {
            get => _calibrationPoints;

            set => SetProperty(ref _calibrationPoints, value);
        }
        ObservableCollection<CalibrationPoint> _calibrationPoints = new();

        /// <summary>
        /// 清除标定数据
        /// </summary>
        public virtual void ClearCalData()
        {
            CalibrationPoints?.Clear();
            CalibrationPoints = new();
        }

        public CALDataBase()
        {
            CalibrationPoints = new ObservableCollection<CalibrationPoint>();
        }
    }
    /// <summary>
    /// 标定点数据
    /// </summary>
    public class CalibrationPoint : ObservableObject
    {
        private int _index;
        public int Index
        {
            get => _index;
            set => SetProperty(ref _index, value);
        }
        private DateTime _captureTime;
        public DateTime CaptureTime
        {
            get => _captureTime;
            set => SetProperty(ref _captureTime, value);
        }
        /// <summary>
        /// 像素点坐标
        /// </summary>
        public HPointRC PointRC
        {
            get => pointRC;

            set => SetProperty(ref pointRC, value);
        }
        HPointRC pointRC = new();
        /// <summary>
        /// 物理坐标
        /// </summary>
        public HPointXY PointXY
        {
            get => pointXY;

            set => SetProperty(ref pointXY, value);
        }
        HPointXY pointXY = new();
    }

    /// <summary>
    /// 像素点坐标
    /// </summary>
    public class HPointRC : ObservableObject
    {
        /// <summary>
        /// 序号
        /// </summary>
        public int Index
        {
            get { return index; }
            set { SetProperty(ref index, value); }
        }

        private int index = 0;
        /// <summary>
        /// 行坐标/X轴坐标
        /// </summary>
        public double? Row
        {
            get => hRow?.D;

            set
            {
                hRow?.Dispose();
                SetProperty(ref hRow, value);

            }
        }
        /// <summary>
        /// 行坐标/X轴坐标(Halcon格式)
        /// </summary>
        [JsonIgnore]
        public HTuple HRow
        {
            get => hRow;
            private set => Row = value;
        }
        HTuple hRow;

        /// <summary>
        /// 列坐标/Y轴坐标
        /// </summary>
        public double? Column
        {
            get => hColumn?.D;

            set
            {
                hColumn?.Dispose();
                SetProperty(ref hColumn, value);

            }
        }

        /// <summary>
        /// Y轴坐标(Halcon格式)
        /// </summary>
        [JsonIgnore]
        public HTuple HColumn
        {
            get => hColumn;
            private set => Column = value;
        }
        HTuple hColumn;
        /// <summary>
        /// 像素点坐标
        /// </summary>
        /// <param name="row"></param>
        /// <param name="column"></param>
        public HPointRC(double row = 0d, double column = 0d)
        {
            Row = row; Column = column;
        }
        public HPointRC()
        {

        }

    }
    /// <summary>
    /// 物理点坐标
    /// </summary>
    public class HPointXY : ObservableObject
    {
        /// <summary>
        /// 序号
        /// </summary>
        public int Index
        {
            get { return index; }
            set { SetProperty(ref index, value); }
        }

        private int index = 0;
        /// <summary>
        /// X轴坐标
        /// </summary>
        public double? X
        {
            get => hX?.D;

            set
            {
                hX?.Dispose();
                SetProperty(ref hX, value);
            }
        }
        /// <summary>
        /// X轴坐标(Halcon格式)
        /// </summary>
        [JsonIgnore]
        public HTuple HX
        {
            get => hX;
            private set => X = value;
        }
        HTuple hX;

        /// <summary>
        /// Y轴坐标
        /// </summary>
        public double? Y
        {
            get => hY?.D;

            set
            {
                hY?.Dispose();
                SetProperty(ref hY, value);

            }
        }



        /// <summary>
        /// Y轴坐标(Halcon格式)
        /// </summary>
        [JsonIgnore]
        public HTuple HY
        {
            get => hY;
            private set => Y = value;
        }
        HTuple hY;
        /// <summary>
        /// R轴坐标
        /// </summary>
        public double? R
        {
            get => hR?.D;

            set
            {
                hR?.Dispose();
                SetProperty(ref hR, value);

            }
        }



        /// <summary>
        /// R轴坐标(Halcon格式)
        /// </summary>
        [JsonIgnore]
        public HTuple HR
        {
            get => hR;
            private set => R = value;
        }
        HTuple hR;
        /// <summary>
        /// 物理点坐标
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public HPointXY(double x = 0d, double y = 0d)
        {
            X = x; Y = y;
        }
        public HPointXY()
        {

        }
    }
}
