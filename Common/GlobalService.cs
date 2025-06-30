using IModule.FDLPT.DBModel;
using IModule.FDLPT.Model;
using IModule.FDLPT.MotionControl;
using IModule.FDLPT.PLC;
using IModule.FDLPT.Vision;
using Master.Core.Camera;
using Master.Core.Extensions;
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
        public RunStatus MainTaskRunStatus { get; set; } = default;

        public GlobalService()
        {
            SystemConfig = SqlSugarHelper.DB.Queryable<SystemConfig>().Single();
            CameraParamList = SqlSugarHelper.DB.Queryable<CameraParam>().OrderBy(it => it.ParamID).ToList();
            PrintParamSet = SqlSugarHelper.DB.Queryable<PrintParamSet>().First();//.Includes(o => o.PrintOffsetList.OrderBy(o => o.Mode).ToList()).First(o => o.Side == CommonInfo.ProcessSide);
            CurrentProduct = SqlSugarHelper.DB.Queryable<ProductPrimaryParam>()
               .Includes(x => x.VisionParams.OrderBy(y => y.ParamID).ToList())
               .Includes(x => x.ProductParams.OrderBy(y => y.ParamID).ToList())
               .Where(z => z.Id == SystemConfig.ProductId)
               .Single();
            CurrentHProduct = CurrentProduct.ToHProductPrimaryParam();

            #region 轴
            //禁止在构造函数中初始化AxisPositions（子集合）,否则导航查询拿不到子集合。
            //为了使用ObservableCollection,必须加ToList();
            Axes = SqlSugarHelper.DB.Queryable<Axis>().Includes(t => t.AxisPositions.ToList()).ToList();
            //Axes = SqlSugarHelper.DB.Queryable<Axis>().ToList();
            //foreach (Axis axis in Axes)
            //{
            //    var positions = SqlSugarHelper.DB.Queryable<AxisPosition>().Where(o => o.AxisId == axis.AxisId).ToList();
            //    axis.AxisPositions = new ObservableCollection<AxisPosition>(positions);
            //}
            //当查询到的集合与现有轴数量不符时重新添加轴
            if (Axes.Count != Enum.GetValues<EAxisName>().Length)
            {
                Axes = new List<Axis>();
                //清空表
                SqlSugarHelper.DB.DbMaintenance.TruncateTable("Axis");
                SqlSugarHelper.DB.DbMaintenance.TruncateTable("AxisPosition");
                foreach (var item in Enum.GetValues<EAxisName>())
                {
                    Axis axis = new Axis();
                    axis.AxisPositions = new ObservableCollection<AxisPosition>();
                    axis.AxisId = (int)item;
                    axis.AxisName = item.GetDescription();
                    AxisPosition position = new AxisPosition();
                    position.AxisId = (int)item;
                    position.Id = (int)item * 10000;
                    position.Name = "原点偏移";
                    position.IsInPosition = true;
                    axis.AxisPositions.Add(position);
                    Axes.Add(axis);
                }
                //为了使用ObservableCollection所以不使用导航查询，因为ObservableCollection会找不到主键(更新到5.1.4.188-preview11后可用)
                SqlSugarHelper.DB.InsertNav<Axis>(Axes).Include(z => z.AxisPositions.ToList()).ExecuteCommand();
                //SqlSugarHelper.DB.Insertable(Axes).ExecuteCommand();
                //foreach (var item in Axes)
                //{
                //    SqlSugarHelper.DB.Insertable<AxisPosition>(item.AxisPositions).ExecuteCommand();
                //}
            }
            #endregion
        }
    }
}
