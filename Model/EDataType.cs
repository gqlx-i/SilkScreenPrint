using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Model
{
    public enum EDataType
    {
        /// <summary>
        /// String类型
        /// </summary>
        [Description("String类型")]
        String = 0,

        /// <summary>
        /// Int类型
        /// </summary>
        [Description("Int类型")]
        Int = 1,

        /// <summary>
        /// Long类型
        /// </summary>
        [Description("Long类型")]
        Long = 2,
        /// <summary>
        /// Float类型
        /// </summary>
        [Description("Float类型")]
        Float = 3,
        /// <summary>
        /// Double类型
        /// </summary>
        [Description("Double类型")]
        Double = 4,

        /// <summary>
        /// Double数组类型
        /// </summary>
        [Description("Double数组类型")]
        DoubleArry = 5,

        /// <summary>
        /// 形状模板
        /// </summary>
        [Description("形状模板")]
        HShapeModel = 6,

        /// <summary>
        /// 相机内参
        /// </summary>
        [Description("相机内参类型")]
        HCamPar = 7,
        /// <summary>
        /// 相机内参
        /// </summary>
        [Description("控制参数类型")]
        HTuple = 8,
        /// <summary>
        /// 相机内参
        /// </summary>
        [Description("深度学习模型类型")]
        HDlModel = 9,
        /// <summary>
        /// 基于相关性的模板
        /// </summary>
        [Description("基于相关性的模板")]
        HNCCModel = 10,

        /// <summary>
        /// 区域类型
        /// </summary>
        [Description("区域类型")]
        HRegion = 20,

        /// <summary>
        /// 图像类型
        /// </summary>
        [Description("图像类型")]
        HImage = 21,

        /// <summary>
        /// 轮廓类型
        /// </summary>
        [Description("轮廓类型")]
        HXLD = 22,
    }
}
