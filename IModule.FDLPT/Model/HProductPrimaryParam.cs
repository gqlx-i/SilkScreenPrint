using IModule.FDLPT.Animaton;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Vision;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Model
{
    public class HProductPrimaryParam
    {
        public HProductPrimaryParam() { }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="product"></param>
        public HProductPrimaryParam(ProductPrimaryParam product)
        {
            ArgumentNullException.ThrowIfNull(product);
            ArgumentNullException.ThrowIfNull(product.Name);
            ProductName = product.Name;
            ProductID = product.Id;
            ProductDesc = product.Description;
            if (product.ProductParams.Count > 0)
            {
                product.ProductParams.ForEach(i =>
                {
                    if (i.ParamType >= EDataType.HRegion)
                    {
                        if (!HProductDataParm.IconicParameters.TryAdd(i.ParamName, HalconHelper.TransHobject(i.ParamName, i.ParamValue, i.ParamType)))
                        {
                            LogManager.GetInstance().Log(ELogType.Error, $"产品参数:[{i.ParamName}]添加失败,参数已存在");
                        }
                    }
                    else
                    {


                        if (!HProductDataParm.ControlParameters.TryAdd(i.ParamName, HalconHelper.TransHtuple(i.ParamName, i.ParamValue, i.ParamType)))
                        {
                            LogManager.GetInstance().Log(ELogType.Error, $"产品参数:[{i.ParamName}]添加失败,参数已存在");
                        }

                    }

                });
            }

            if (product.VisionParams.Count > 0)
            {
                HCamerasDataParm.AddRange(Enumerable.Range(0, product.VisionParams.Max(i => i.CameraID) + 1).Select(i => new HalconDataParm()).ToArray());
                product.VisionParams.ForEach(i =>
                {


                    if (i.ParamType >= EDataType.HRegion)
                    {
                        //Hobject

                        if (!HCamerasDataParm[i.CameraID].IconicParameters.TryAdd(i.ParamName, HalconHelper.TransHobject(i.ParamName, i.ParamValue, i.ParamType)))
                        {
                            LogManager.GetInstance().Log(ELogType.Error, $"相机ID:[{i.CameraID}]参数:[{i.ParamName}]添加失败,参数已存在");
                        }

                    }
                    else
                    {
                        //HTuple
                        if (!HCamerasDataParm[i.CameraID].ControlParameters.TryAdd(i.ParamName, HalconHelper.TransHtuple(i.ParamName, i.ParamValue, i.ParamType)))
                        {
                            LogManager.GetInstance().Log(ELogType.Error, $"相机ID:[{i.CameraID}]参数:[{i.ParamName}]添加失败,参数已存在");
                        }

                    }

                });
            }


        }

        /// <summary>
        /// 产品ID
        /// 默认值:
        ///</summary>
        public int ProductID { get; set; }

        /// <summary>
        /// 产品名称
        /// 默认值:
        ///</summary>
        public string ProductName { get; set; } = string.Empty;
        /// <summary>
        /// 产品描述
        /// 默认值:
        ///</summary>
        public string ProductDesc { get; set; } = string.Empty;

        /// <summary>
        /// 产品参数集合
        /// </summary>
        public HalconDataParm HProductDataParm { get; set; } = new();

        /// <summary>
        /// 相机参数集合<br/>
        /// 集合索引代表相机索引/<seealso cref="CameraParm.ParmID"/>
        /// </summary>
        public List<HalconDataParm> HCamerasDataParm { get; set; } = new();
    }
    /// <summary>
    /// Halcon参数集合(包含控制参数集合和图标参数集合)
    /// </summary>
    public class HalconDataParm
    {
        /// <summary>
        /// 控制参数集合
        /// </summary>
        public Dictionary<string, HTuple> ControlParameters { get; set; } = new();

        /// <summary>
        /// 图标参数集合
        /// </summary>
        public Dictionary<string, HObject> IconicParameters { get; set; } = new();
    }
}
