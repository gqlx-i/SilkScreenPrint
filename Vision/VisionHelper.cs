using HandyControl.Controls;
using HandyControl.Tools.Extension;
using IModule.FDLPT.Common;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using Master.Core;
using MathNet.Numerics;
using MathNet.Numerics.Interpolation;
using Microsoft.IdentityModel.Logging;
using NPOI.SS.Formula.Functions;
using System.Data.Common;
using System.Drawing;
using System.IO;
using WindowsFormsApp3;

namespace IModule.FDLPT.Vision
{
    public class VisionHelper
    {
        public async Task<OperateResult<bool>> CheckProductIsSplitAsync(HImage image, HWindow window)
        {
            var op = new OperateResult<bool>();
            op.IsSuccess = true;
            return op;
        }
        public HPointXY CalculateOffset(HPointXY pos)
        {
            var p = new HPointXY()
            {
                X = 0,
                Y = 0,
                R = 0
            };
            return p;
        }
        public void Init()
        {
            try
            {
                HDevEngineHelpers.Load(typeof(HalconSourceCode));
                HDevEngineHelpers.SetDebugMode(false);

                //插值初始化
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().LogError(ex.Message);
            }
        }

        /// <summary>
        /// 计算旋转中心
        /// </summary>
        /// <param name="rows">像素行集合</param>
        /// <param name="columns">像素列集合</param>
        /// <param name="angles">角度集合</param>
        /// <param name="radius">半径</param>
        /// <param name="distances">像素点到圆心距离</param>
        /// <param name="intervalAngles">相邻两个像素点到圆心连线的夹角</param>
        /// <returns>旋转中心</returns>
        public OperateResult<HPointRC> CalRotateCenter(double[] rows, double[] columns, double[] angles, out HTuple radius, out HTuple distances, out HTuple intervalAngles)
        {
            OperateResult<HPointRC> op = new OperateResult<HPointRC>();
            op.IsSuccess = true;
            radius = null;
            distances = null;
            intervalAngles = null;
            try
            {
                // 构建插值器
                IInterpolation rowInterp = Interpolate.CubicSpline(angles, rows);
                IInterpolation columnInterp = Interpolate.CubicSpline(angles, columns);
                WriteInterpolationToFile(rowInterp, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "res_HalconSourceCode", "Row-Interpolation.hdict"));
                WriteInterpolationToFile(columnInterp, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "res_HalconSourceCode", "Column-Interpolation.hdict"));

                var rowFit = angles.Select(angle => rowInterp.Interpolate(angle)).ToArray();
                var columnFit = angles.Select(angle => columnInterp.Interpolate(angle)).ToArray();
                var rowMax = Enumerable.Range(0, rowFit.Length).Select(i => Math.Abs(rowFit[i] - rows[i])).Max();
                var columnMax = Enumerable.Range(0, columnFit.Length).Select(i => Math.Abs(columnFit[i] - columns[i])).Max();
                LogManager.GetInstance().LogInfo("行列拟合误差最大值------rowMax:{0}\tcolumnMax{1}", rowMax, columnMax);

                HalconSourceCode.cal_rotate_center(new HTuple(rows), new HTuple(columns), out HTuple centerRow, out HTuple centerColumn, out radius, out distances, out intervalAngles);
                if (centerRow.Length == 0)
                {
                    op.SetFailure("计算旋转中心失败");
                    return op;
                }
                op.Content = new HPointRC(centerRow.D, centerColumn.D);
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
            return op;
        }

        /// <summary>
        /// 计算位姿
        /// </summary>
        /// <param name="camParam">内参</param>
        /// <param name="worldXs">标定板坐标X</param>
        /// <param name="worldYs">标定板坐标Y</param>
        /// <param name="rows">像素坐标Row</param>
        /// <param name="columns">像素坐标Column</param>
        /// <param name="error">误差</param>
        /// <returns>位姿</returns>
        public OperateResult<object[]> CalculatePose(HTuple camParam, double[] worldXs, double[] worldYs, double[] rows, double[] columns, bool isTop, out HTuple error)
        {
            OperateResult<object[]> op = new OperateResult<object[]>();
            op.IsSuccess = true;
            error = null;
            try
            {
                HalconSourceCode.cal_camera_pose(camParam, new HTuple(worldXs), new HTuple(worldYs), new HTuple(rows), new HTuple(columns), out HTuple pose, out error);
                if (pose.Length == 0)
                {
                    op.SetFailure("计算Pose失败");
                    return op;
                }
                if (isTop)
                {
                    HOperatorSet.SetOriginPose(pose, 0, 0, -0.95 / 1000, out var newPose);
                    op.Content = newPose.ToOArr();
                }
                else
                {
                    op.Content = pose.ToOArr();
                }
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
            return op;
        }

        /// <summary>
        /// 计算HomMat2D
        /// </summary>
        /// <param name="xs">机械坐标x集合</param>
        /// <param name="ys">机械坐标y集合</param>
        /// <param name="rows">像素行集合</param>
        /// <param name="columns">像素列集合</param>
        /// <param name="camParam">内参</param>
        /// <param name="pose">位姿</param>
        /// <returns>HomMat2D</returns>
        public OperateResult<double[]> CalculateHomMat2D(double[] xs, double[] ys, double[] rows, double[] columns, HTuple camParam, HTuple pose)
        {
            OperateResult<double[]> op = new OperateResult<double[]>();
            op.IsSuccess = true;
            try
            {
                HalconSourceCode.cal_calib_axis_homMat2d(new HTuple(xs), new HTuple(ys), new HTuple(rows), new HTuple(columns), camParam, pose, out HTuple homMat2D, out HTuple message);
                if (homMat2D.Length == 0)
                {
                    op.SetFailure("计算HomMat2D失败");
                    return op;
                }
                op.Content = homMat2D.ToDArr();
                op.Message = message;
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
            return op;
        }

        /// <summary>
        /// 计算偏移与角度
        /// </summary>
        /// <param name="baseRCs">基准像素点(Mark相机*4)</param>
        /// <param name="curRCs">当前像素点(Mark相机*4)</param>
        /// <param name="camParams">相机内参(Mark相机*4、下相机)</param>
        /// <param name="poses">位姿(Mark相机*4、下相机)</param>
        /// <param name="rotateCenter">旋转中心</param>
        /// <param name="homMat2D">转换矩阵</param>
        /// <returns></returns>
        public OperateResult<HPointXY> CalOffsetAngle(HPointRC[] baseRCs, HPointRC[] curRCs,
            HTupleVector camParams, HTupleVector poses, HPointRC rotateCenter, HTuple homMat2D)
        {
            OperateResult<HPointXY> op = new OperateResult<HPointXY>();
            op.IsSuccess = true;
            try
            {
                var baseRows = baseRCs.Select(o => (double)(o.Row)).ToArray();
                var baseColumns = baseRCs.Select(o => (double)(o.Column)).ToArray();
                var curRows = curRCs.Select(o => (double)(o.Row)).ToArray();
                var curColumns = curRCs.Select(o => (double)(o.Column)).ToArray();
                HalconSourceCode.cal_offset_angle(new HTuple(baseRows), new HTuple(baseColumns), new HTuple(curRows), new HTuple(curColumns), camParams, poses,
                rotateCenter.HRow, rotateCenter.HColumn, homMat2D, out HTuple x, out HTuple y, out HTuple angle, out HTuple info);

                if (x.Length == 0)
                {
                    op.SetFailure("计算偏移失败");
                    return op;
                }
                op.Content = new HPointXY(x, y) { R = angle };
                //成功时取出Message信息
                op.Message = info.SArr.ToJsonString();
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
            return op;
        }

        /// <summary>
        /// 获取Mark像素点(基准)
        /// </summary>
        /// <param name="image"></param>
        /// <param name="window"></param>
        /// <returns></returns>
        public OperateResult<HPointRC> GetPrintMark(HImage image, HWindow window)
        {
            OperateResult<HPointRC> op = new OperateResult<HPointRC>();
            op.IsSuccess = true;
            try
            {
                HalconSourceCode.get_print_mark(image, window, out HTuple row, out HTuple column);
                if (row.Length == 0)
                {
                    op.SetFailure("未识别到Mark点");
                    return op;
                }
                window.SetPart(0, 0, -2, -2);
                op.Content = new HPointRC(row, column);
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
            return op;
        }

        /// <summary>
        /// 获取Mark像素点(产品)
        /// </summary>
        /// <param name="image"></param>
        /// <param name="window"></param>
        /// <returns></returns>
        public OperateResult<HPointRC> GetProductMark(HImage image, HWindow window)
        {
            OperateResult<HPointRC> op = new OperateResult<HPointRC>();
            op.IsSuccess = true;
            try
            {
                HalconSourceCode.get_product_mark(image, window, out HTuple row, out HTuple column);
                if (row.Length == 0)
                {
                    op.SetFailure("未识别到Mark点");
                    return op;
                }
                window.SetPart(0, 0, -2, -2);
                op.Content = new HPointRC(row, column);
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
            return op;
        }

        /// <summary>
        /// 获取Mark像素点（九点标定与旋转标定）
        /// </summary>
        /// <param name="image">图像</param>
        /// <param name="window">窗口句柄</param>
        /// <returns>Mark像素点</returns>
        public OperateResult<HPointRC> GetNineRotateMark(HImage image, HWindow window)
        {
            OperateResult<HPointRC> op = new OperateResult<HPointRC>();
            op.IsSuccess = true;
            try
            {
                HalconSourceCode.get_nine_rotate_mark(image, window, out HTuple row, out HTuple column);
                if (row.Length == 0)
                {
                    op.SetFailure("识别Mark失败");
                    return op;
                }
                window.SetPart(0, 0, -2, -2);
                op.Content = new HPointRC(row.D, column.D);
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
            return op;
        }

        /// <summary>
        /// 获取Mark像素点（标定板标定）
        /// </summary>
        /// <param name="image">图像</param>
        /// <param name="window">窗口句柄</param>
        /// <returns>Mark像素点</returns>
        public OperateResult<List<HPointRC>> GetBorderMark(HImage image, HWindow window)
        {
            OperateResult<List<HPointRC>> op = new OperateResult<List<HPointRC>>();
            op.IsSuccess = true;
            try
            {
                HalconSourceCode.get_calib_mark(image, window, out HTuple rows, out HTuple columns);
                if (rows.Length == 0)
                {
                    op.SetFailure("识别Mark失败");
                    return op;
                }
                window.SetPart(0, 0, -2, -2);
                List<HPointRC> pixs = new List<HPointRC>();
                for (int i = 0; i < rows.Length; i++)
                {
                    pixs.Add(new HPointRC(rows.DArr[i], columns.DArr[i]));
                }
                op.Content = pixs;
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
            return op;
        }

        private void WriteInterpolationToFile(IInterpolation xInterp, string filename)
        {
            var _x = (double[])xInterp.GetType().GetField("_x", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(xInterp);
            var _c0 = (double[])xInterp.GetType().GetField("_c0", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(xInterp);
            var _c1 = (double[])xInterp.GetType().GetField("_c1", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(xInterp);
            var _c2 = (double[])xInterp.GetType().GetField("_c2", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(xInterp);
            var _c3 = (double[])xInterp.GetType().GetField("_c3", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(xInterp);

            HOperatorSet.CreateDict(out var dictHandle);
            HOperatorSet.SetDictTuple(dictHandle, "x", new HTuple(_x));
            HOperatorSet.SetDictTuple(dictHandle, "c0", new HTuple(_c0));
            HOperatorSet.SetDictTuple(dictHandle, "c1", new HTuple(_c1));
            HOperatorSet.SetDictTuple(dictHandle, "c2", new HTuple(_c2));
            HOperatorSet.SetDictTuple(dictHandle, "c3", new HTuple(_c3));
            HOperatorSet.WriteDict(dictHandle, filename, null, null);
        }
    }
}
