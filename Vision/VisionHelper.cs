using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using Master.Core;

namespace IModule.FDLPT.Vision
{
    public class VisionHelper
    {
        public VisionHelper()
        {
           
        }

        public static async Task<OperateResult<HPointXY>> DetectMarkAsync(HImage start_image, HImage end_image, TableSide side)
        {
            var op = new OperateResult<HPointXY>();
            op.IsSuccess = true;
            op.Content = new HPointXY()
            {
                X = 0,
                Y = 0,
                R = 0
            };
            return op;
        }
        public static async Task<OperateResult<bool,bool>> DetectProductAsync(HImage image)
        {
            var op = new OperateResult<bool, bool>();
            op.IsSuccess = true;
            return op;
        }
        public static HPointXY CalculateOffset(HPointXY pos)
        {
            var p = new HPointXY()
            {
                X = 0,
                Y = 0,
                R = 0
            };
            return p;
        }
    }
}
