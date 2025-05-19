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
        public static void get_nine_rotate_mark(HObject ho_image, HTuple ho_window, out HTuple hv_row, out HTuple hv_column)
        {
            hv_column = new HTuple();
            hv_row = new HTuple();
        }

        public static void cal_rotate_center(HTuple rows, HTuple columns, out HTuple centerRow, out HTuple centerColumn, out HTuple radius, out HTuple distances, out HTuple angles)
        {
            centerRow = new HTuple();
            centerColumn = new HTuple();
            radius = new HTuple();
            distances = new HTuple();
            angles = new HTuple();
        }

        public static void get_calib_mark(HObject ho_image, HTuple ho_window, out HTuple hv_rows, out HTuple hv_columns)
        {
            hv_columns = new HTuple();
            hv_rows = new HTuple();
        }

        public static void cal_camera_pose(HTuple camParam, HTuple worldXs, HTuple worldYs, HTuple rows, HTuple columns, out HTuple pose, out HTuple error)
        {
            pose = new HTuple();
            error = new HTuple();
        }
        public static void cal_calib_axis_homMat2D(HTuple xs, HTuple ys, HTuple rows, HTuple columns, HTuple camParam, HTuple pose, out HTuple homMat2D)
        {
            homMat2D = new HTuple();
        }

        public static void get_print_mark(HObject ho_image, HTuple ho_window, out HTuple row, out HTuple column)
        {
            row = new HTuple();
            column = new HTuple();
        }

        public static void get_product_mark(HObject ho_image, HTuple ho_window, out HTuple row, out HTuple column)
        {
            row = new HTuple();
            column = new HTuple();
        }

        public static void cal_offset_angle(HTuple baseRow, HTuple baseColumn, HTuple curRow, HTuple curColumn, HTuple curCamParam, HTuple curPose,
            HTuple rotateRow, HTuple rotateColumn, HTuple botCamParam, HTuple botPose, HTuple homMat2D, out HTuple x, out HTuple y, out HTuple angle, out HTuple message)
        {
            x = new HTuple();
            y = new HTuple();
            angle = new HTuple();
            message = new HTuple();
        }
    }
}
