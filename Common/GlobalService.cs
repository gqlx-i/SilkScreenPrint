using HalconDotNet;
using IModule.FDLPT.Camera;
using IModule.FDLPT.CustomAttribute;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Model;
using IModule.FDLPT.MotionControl;
using IModule.FDLPT.PLC;
using IModule.FDLPT.ViewModel;
using IModule.FDLPT.Vision;
using MasterConnect.Core;
using MasterConnect.Core.Net;
using MasterConnect.Robot.FANUC;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
    public static class GlobalService
    {
        /// <summary>
        /// 系统配置
        /// </summary>
        public static SystemConfig SystemConfig { get; set; } = SqlSugarHelper.DB.Queryable<SystemConfig>().Single();
        /// <summary>
        /// 实现IPLC接口的对象
        /// </summary>
        public static IPLC PLC { get; set; } = new OPC();

        /// <summary>
        /// 相机
        /// </summary>
        public static List<DaHuaCamera> Cameras;
        /// <summary>
        /// 相机参数列表<br/>
        /// 保存相机参数
        /// </summary>
        public static List<CameraParam> CameraParamList { get; set; } = SqlSugarHelper.DB.Queryable<CameraParam>().OrderBy(it => it.ParamID).ToList();

        /// <summary>
        /// 标定数据
        /// </summary>
        public static CameraCalibrationData CameraCalibrationData { get; set; } = new CameraCalibrationData();
        /// <summary>
        /// 印刷参数
        /// </summary>
        public static List<PrintParamSet> PrintParamSetList { get; set; } = SqlSugarHelper.DB.Queryable<PrintParamSet>().Includes(o => o.PrintOffsetList.OrderBy(t1 => t1.Side).ThenBy(t2 => t2.Mode).ToList()).OrderBy(o => o.Side).ToList();
        
        /// <summary>
        /// 运动控制
        /// </summary>
        public static IMotionController MotionController { get; set; } = new MotionController();
        /// <summary>
        /// 视觉处理
        /// </summary>
        public static VisionHelper VisionHelper { get; set; } = new VisionHelper();

        /// <summary>
        /// 当前产品
        /// </summary>
        public static ProductPrimaryParam? CurrentProduct { get; set; } = SqlSugarHelper.DB.Queryable<ProductPrimaryParam>()

                .Includes(x => x.VisionParams.OrderBy(y => y.ParamID).ToList())
                .Includes(x => x.ProductParams.OrderBy(y => y.ParamID).ToList())
                .Where(z => z.Id == SystemConfig.ProductId)
                .Single();
        /// <summary>
        /// 当前产品(Halcon形式)
        /// <para>
        ///严重注意:GlobalVar.CurrentProduct!.ToHProduct()方法会进行图标参数反序列化，在反序列化之前,
        ///一定要保证控件HSmartWindowControlWPF的事件HInitWindow初始化完成,
        ///否则反序列化会丢失信息
        /// </para>
        /// </summary>
        [AllowNull]
        public static HProductPrimaryParam CurrentHProduct { get; set; } = CurrentProduct.ToHProductPrimaryParam();

        /// <summary>
        /// 设备是否暂停
        /// </summary>
        public static RunStatus MainTaskRunStatus { get; set; } = default;
    }
}
