namespace IModule.FDLPT.Model
{
    /// <summary>
    /// ROI数据对象
    /// </summary>
    public class ROIData
    {
        /// <summary>
        /// ROI类型
        /// </summary>
        public HDrawingObject.HDrawingObjectType ROIType { get; set; }

        /// <summary>
        /// 颜色
        /// </summary>
        public string Color { get; set; } = "green";

        /// <summary>
        /// ROI数据
        /// </summary>
        public double[]? Data { get; set; } = default;
    }

    /// <summary>
    /// 模板数据
    /// </summary>
    public sealed class ShapeModelData : ROIData
    {
        /// <summary>
        /// 模板图像
        /// </summary>
        public byte[]? ReduceImage { get; set; }

        /// <summary>
        /// 模板匹配的最小分数
        /// </summary>
        public double MinScore { get; set; } = 0.5;
    }
}