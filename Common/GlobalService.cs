using IModule.FDLPT.DBModel;
using IModule.FDLPT.Model;
using IModule.FDLPT.MotionControl;
using IModule.FDLPT.PLC;
using IModule.FDLPT.Vision;
using Master.Core.Camera;
using Master.Core.Extensions;
using Master.Core.Module;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace IModule.FDLPT.Common
{
    /// <summary>
    /// 程序主流程运行状态
    /// </summary>
    public enum RunStatus
    {
        /// <summary>
        /// 停止状态
        /// </summary>
        [Description("停止")]
        Stop,

        /// <summary>
        /// 暂停状态
        /// </summary>
        [Description("暂停")]
        Pause,

        /// <summary>
        /// 运行状态
        /// </summary>
        [Description("启动")]
        Run,
    }
    public class GlobalService
    {
        /// <summary>
        /// 系统配置
        /// </summary>
        public SystemConfig SystemConfig { get; set; }
        /// <summary>
        /// 相机
        /// </summary>
        public List<ICamera<HImage>> Cameras { get; set; }

        public List<Axis> Axes { get; set; }
        /// <summary>
        /// 相机参数列表<br/>
        /// 保存相机参数
        /// </summary>
        public List<CameraParam> CameraParamList { get; set; }

        /// <summary>
        /// 标定数据
        /// </summary>
        public CameraCalibrationData CameraCalibrationData { get; set; } = new CameraCalibrationData();
        /// <summary>
        /// 印刷参数
        /// </summary>
        public PrintParamSet PrintParamSet { get; set; }

        /// <summary>
        /// 当前产品
        /// </summary>
        public ProductPrimaryParam? CurrentProduct { get; set; }
        /// <summary>
        /// 当前产品(Halcon形式)
        /// <para>
        ///严重注意:GlobalVar.CurrentProduct!.ToHProduct()方法会进行图标参数反序列化，在反序列化之前,
        ///一定要保证控件HSmartWindowControlWPF的事件HInitWindow初始化完成,
        ///否则反序列化会丢失信息
        /// </para>
        /// </summary>
        [AllowNull]
        public HProductPrimaryParam CurrentHProduct { get; set; }

        /// <summary>
        /// 设备是否暂停
        /// </summary>
        public RunStatus _mainTaskRunStatus = RunStatus.Run;
        public RunStatus MainTaskRunStatus
        {
            get => _mainTaskRunStatus;
            set
            {
                if (_mainTaskRunStatus != value)
                {
                     _mainTaskRunStatus = value;
                    MachineStatusChengd?.Invoke(this, value);
                }
            }
        }

        public event EventHandler<RunStatus> MachineStatusChengd;

        public GlobalService()
        {
            SystemConfig = SqlSugarHelper.DB.Queryable<SystemConfig>().Single();
            CameraParamList = SqlSugarHelper.DB.Queryable<CameraParam>().OrderBy(it => it.ParamID).ToList();
            PrintParamSet = SqlSugarHelper.DB.Queryable<PrintParamSet>().Includes(o => o.PrintOffsetList.OrderBy(o => o.Mode).ToList()).First(o => o.Side == CommonInfo.ProcessSide);
            CurrentProduct = SqlSugarHelper.DB.Queryable<ProductPrimaryParam>()
               .Includes(x => x.VisionParams.OrderBy(y => y.ParamID).ToList())
               .Includes(x => x.ProductParams.OrderBy(y => y.ParamID).ToList())
               .Where(z => z.Id == SystemConfig.ProductId)
               .Single();
            CurrentHProduct = CurrentProduct.ToHProductPrimaryParam();

            #region 轴
            Axes = SqlSugarHelper.DB.Queryable<Axis>().ToList();
            if (Axes.Count != Enum.GetValues<EAxisName>().Length)
            {
                Axes = new List<Axis>();
                //清空表
                SqlSugarHelper.DB.DbMaintenance.TruncateTable(nameof(Axis));
                foreach (var item in Enum.GetValues<EAxisName>())
                {
                    Axis axis = new Axis();
                    axis.AxisId = (int)item;
                    axis.AxisName = item.GetDescription();
                    Axes.Add(axis);
                }
                SqlSugarHelper.DB.Storageable<Axis>(Axes).ExecuteCommand();
            }
            #endregion
        }
    }
}
