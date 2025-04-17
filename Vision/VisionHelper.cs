using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;
using HalconDotNet;
using IModule.FDLPT.Common;
using MasterConnect;
using MasterServices.Reflection;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using IModule.FDLPT.CustomAttribute;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;
using System.Windows;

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
