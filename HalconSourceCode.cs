using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using HalconDotNet;

namespace IModule.FDLPT
{
    public class HalconSourceCode
    {
        public static void ImgOPT(out HObject ho_Img, out HObject ho_GrayImg, out HObject ho_Threshold,
      HTuple hv_path, out HTuple hv_height, out HTuple hv_width)
        {


            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Img);
            HOperatorSet.GenEmptyObj(out ho_GrayImg);
            HOperatorSet.GenEmptyObj(out ho_Threshold);
            hv_height = new HTuple();
            hv_width = new HTuple();
            ho_Img.Dispose();
            HOperatorSet.ReadImage(out ho_Img, hv_path);
            hv_width.Dispose(); hv_height.Dispose();
            HOperatorSet.GetImageSize(ho_Img, out hv_width, out hv_height);
            ho_GrayImg.Dispose();
            HOperatorSet.Rgb1ToGray(ho_Img, out ho_GrayImg);
            ho_Threshold.Dispose();
            HOperatorSet.Threshold(ho_GrayImg, out ho_Threshold, (new HTuple(0)).TupleConcat(
                107), (new HTuple(222)).TupleConcat(255));


            return;
        }


        public static void find_target_object(HObject ho_Img, HTuple hv_ModelPath, HTuple hv_WinHandle,
            out HTuple hv_Rows, out HTuple hv_Columns, out HTuple hv_Angles, out HTuple hv_Scores)
        {




            // Local iconic variables 

            HObject ho_Gray_Img = null, ho_Circle = null, ho_Reduced_Img = null;
            HObject ho_EdgeAmplitude = null, ho_Edges = null;

            // Local control variables 

            HTuple hv_FileExists = new HTuple(), hv_Row = new HTuple();
            HTuple hv_Column = new HTuple(), hv_Radius = new HTuple();
            HTuple hv_Min = new HTuple(), hv_Max = new HTuple(), hv_Range = new HTuple();
            HTuple hv_Low = new HTuple(), hv_High = new HTuple(), hv_ModelID = new HTuple();
            HTuple hv_Angle = new HTuple(), hv_Score = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Gray_Img);
            HOperatorSet.GenEmptyObj(out ho_Circle);
            HOperatorSet.GenEmptyObj(out ho_Reduced_Img);
            HOperatorSet.GenEmptyObj(out ho_EdgeAmplitude);
            HOperatorSet.GenEmptyObj(out ho_Edges);
            hv_Rows = new HTuple();
            hv_Columns = new HTuple();
            hv_Angles = new HTuple();
            hv_Scores = new HTuple();
            hv_FileExists.Dispose();
            HOperatorSet.FileExists(hv_ModelPath, out hv_FileExists);
            if ((int)(new HTuple(hv_FileExists.TupleEqual(0))) != 0)
            {
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.DispObj(ho_Img, HDevWindowStack.GetActive());
                }
                ho_Gray_Img.Dispose();
                HOperatorSet.Rgb1ToGray(ho_Img, out ho_Gray_Img);
                hv_Row.Dispose(); hv_Column.Dispose(); hv_Radius.Dispose();
                HOperatorSet.DrawCircle(hv_WinHandle, out hv_Row, out hv_Column, out hv_Radius);
                ho_Circle.Dispose();
                HOperatorSet.GenCircle(out ho_Circle, hv_Row, hv_Column, hv_Radius);
                ho_Reduced_Img.Dispose();
                HOperatorSet.ReduceDomain(ho_Gray_Img, ho_Circle, out ho_Reduced_Img);
                ho_EdgeAmplitude.Dispose();
                HOperatorSet.SobelAmp(ho_Reduced_Img, out ho_EdgeAmplitude, "sum_abs", 3);
                hv_Min.Dispose(); hv_Max.Dispose(); hv_Range.Dispose();
                HOperatorSet.MinMaxGray(ho_EdgeAmplitude, ho_EdgeAmplitude, 0, out hv_Min,
                    out hv_Max, out hv_Range);
                hv_Low.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Low = ((hv_Max * 0.1)).TupleCeil()
                        ;
                }
                hv_High.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_High = hv_Low * 2;
                }
                ho_Edges.Dispose();
                HOperatorSet.EdgesSubPix(ho_Reduced_Img, out ho_Edges, "canny", 1, hv_Low,
                    hv_High);
                hv_ModelID.Dispose();
                HOperatorSet.CreateShapeModelXld(ho_Edges, "auto", -0.39, 0.39, "auto", "auto",
                    "ignore_local_polarity", 5, out hv_ModelID);
                HOperatorSet.WriteShapeModel(hv_ModelID, hv_ModelPath);
            }
            hv_ModelID.Dispose();
            HOperatorSet.ReadShapeModel(hv_ModelPath, out hv_ModelID);
            hv_Row.Dispose(); hv_Column.Dispose(); hv_Angle.Dispose(); hv_Score.Dispose();
            HOperatorSet.FindShapeModel(ho_Img, hv_ModelID, -0.39, 0.39, 0.9, 10, 0.5, "least_squares",
                0, 0.9, out hv_Row, out hv_Column, out hv_Angle, out hv_Score);
            
            //赋值
            hv_Rows = hv_Row;
            hv_Columns = hv_Column;
            hv_Angles = hv_Angle;
            hv_Scores = hv_Score;

            ho_Gray_Img.Dispose();
            ho_Circle.Dispose();
            ho_Reduced_Img.Dispose();
            ho_EdgeAmplitude.Dispose();
            ho_Edges.Dispose();

            hv_FileExists.Dispose();
            hv_Row.Dispose();
            hv_Column.Dispose();
            hv_Radius.Dispose();
            hv_Min.Dispose();
            hv_Max.Dispose();
            hv_Range.Dispose();
            hv_Low.Dispose();
            hv_High.Dispose();
            hv_ModelID.Dispose();
            hv_Angle.Dispose();
            hv_Score.Dispose();

            return;
        }
    }
}
