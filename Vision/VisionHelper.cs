using HalconDotNet;
using HandyControl.Controls;
using HandyControl.Tools.Extension;
using IModule.FDLPT.Common;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using Master.Core;
using MathNet.Numerics;
using MathNet.Numerics.Interpolation;
using Microsoft.IdentityModel.Logging;
using System.Data.Common;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;

namespace IModule.FDLPT.Vision
{
    public class VisionHelper
    {
        public OperateResult<bool> CheckProductIsSplit(HImage image, HWindow window)
        {
            var op = new OperateResult<bool>();
            op.IsSuccess = true;
            try
            {
                HalconSourceCode.BrokenPieceCheck(image, window, out var result);
                op.Content = result.I == 1 ? true : false;
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure("碎片检失败\n" + ex.Message);
                return op;
            }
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

        public OperateResult<IInterpolation, IInterpolation> CreateInterpolate(double[] rows, double[] columns, double[] angles)
        {
            OperateResult<IInterpolation, IInterpolation> op = new OperateResult<IInterpolation, IInterpolation>();
            op.IsSuccess = true;
            try
            {
                // 构建插值器
                IInterpolation rowInterp = Interpolate.CubicSpline(angles, rows);
                IInterpolation columnInterp = Interpolate.CubicSpline(angles, columns);
                op.Content1 = rowInterp;
                op.Content2 = columnInterp;
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure($"构建插值器失败\n{ex.Message}");
                return op;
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
        public OperateResult<HPointRC> CalRotateCenter(double[] rows, double[] columns, out HTuple radius, out HTuple distances, out HTuple intervalAngles)
        {
            OperateResult<HPointRC> op = new OperateResult<HPointRC>();
            op.IsSuccess = true;
            radius = null;
            distances = null;
            intervalAngles = null;
            try
            {
                HalconSourceCode.CalRotateCenter(rows, columns, out HTuple centerRow, out HTuple centerColumn, out radius, out distances, out intervalAngles);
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
        /// <param name="isTop">是否上相机</param>
        /// <param name="method">方法("telecentric_planar","planar_analytic")</param>
        /// <param name="error">误差</param>
        /// <returns>位姿</returns>
        public OperateResult<object[]> CalculatePose(HTuple camParam, double[] worldXs, double[] worldYs, double[] rows, double[] columns, bool isTop, string method, out HTuple error)
        {
            OperateResult<object[]> op = new OperateResult<object[]>();
            op.IsSuccess = true;
            error = null;
            try
            {
                HOperatorSet.VectorToPose(worldXs.Select(p => p / 1000).ToArray(), worldYs.Select(p => p / 1000).ToArray(), null, rows, columns, camParam, method, "error", out HTuple pose, out error);
                //HalconSourceCode.cal_camera_pose(checkCamParam, worldXs, worldYs, rows, columns, out HTuple checkPose, out error);
                if (pose.Length == 0)
                {
                    op.SetFailure("计算Pose失败");
                    return op;
                }

                //HOperatorSet.ImagePointsToWorldPlane(camParam, pose, rows, columns, "mm", out var xCheck, out var yCheck);               


                //if (isTop)
                //{
                //    //图案在标定板下面，上相机需要添加偏移0.95/1000，因为方向相反，所以为负
                //    HOperatorSet.SetOriginPose(pose, 0, 0, -0.95 / 1000, out var newPose);
                //    op.Content = newPose.ToOArr();
                //}
                //else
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
                HOperatorSet.ImagePointsToWorldPlane(camParam, pose, rows, columns, "mm", out var calibXs, out var calibYs);   
                
                HOperatorSet.VectorToHomMat2d(calibXs, calibYs, xs, ys, out HTuple homMat2D);
                //验证变化
                HOperatorSet.AffineTransPoint2d(homMat2D, calibXs, calibYs, out var qx, out var qy);
                var sumX = Enumerable.Range(0, xs.Length).Select(i => Math.Abs(qx.DArr[i] - xs[i])).Average();
                var sumY = Enumerable.Range(0, ys.Length).Select(i => Math.Abs(qy.DArr[i] - ys[i])).Average();
                var message = "位置差异值(轴坐标系),X:".Build(sumX.ToString(), "  Y:", sumY.ToString());
                //HalconSourceCode.cal_calib_axis_homMat2d(xs, ys, rows, columns, checkCamParam, checkPose, out HTuple homMat2DCalib2Axis, out HTuple message);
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
        /// <param name="baseXs">基准标定板点(Mark相机*4)</param>
        /// <param name="baseYs">当前标定板点(Mark相机*4)</param>
        /// <param name="curRows">基准像素点(Mark相机*4)</param>
        /// <param name="curColumns">当前像素点(Mark相机*4)</param>
        /// <param name="camParam">相机内参</param>
        /// <param name="pose">位姿</param>
        /// <param name="rotateMarkCalib">旋转标定Mark点</param>
        /// <param name="homMat2DCalib2Axis">转换矩阵（像素到轴）</param>
        /// <param name="rad2AxisTScale">齿轮比</param>
        /// <param name="rowInterpolation">行插值器</param>
        /// <param name="columnInterpolation">列插值器</param>
        /// <param name="bottomCamParam">下相机内参</param>
        /// <param name="bottomPose">下相机pose</param>
        /// <param name="baseOffset"></param>
        /// <returns></returns>
        public OperateResult<HPointXY> CalOffsetAngle(double[] baseXs, double[] baseYs, double[] curRows, double[] curColumns,
                        HTuple[] camParam, HTuple[] pose, HPointXY rotateMarkCalib, HTuple homMat2DCalib2Axis, double rad2AxisTScale, IInterpolation rowInterpolation, IInterpolation columnInterpolation,
                        HTuple bottomCamParam, HTuple bottomPose)
        {
            OperateResult<HPointXY> op = new OperateResult<HPointXY>();
            op.IsSuccess = true;
            try
            {
                HTuple wx = new HTuple();
                HTuple wy = new HTuple();
                //计算像素到标定板上坐标
                Enumerable.Range(0, camParam.Length).ForEach(i =>
                {
                    HOperatorSet.ImagePointsToWorldPlane(camParam[i], pose[i], curRows[i], curColumns[i], "mm", out var worldX, out var worldY);
                    wx.Append(worldX);
                    wy.Append(worldY);
                });

                HOperatorSet.DistancePp(wx[0], wy[0], wx[1], wy[1], out HTuple distance12);
                HOperatorSet.DistancePp(wx[0], wy[0], wx[2], wy[2], out HTuple distance13);
                HOperatorSet.DistancePp(wx[2], wy[2], wx[3], wy[3], out HTuple distance34);
                HOperatorSet.DistancePp(wx[1], wy[1], wx[3], wy[3], out HTuple distance24);

                HOperatorSet.DistancePp(baseXs[0], baseYs[0], baseXs[1], baseYs[1], out HTuple baseDistance12);
                HOperatorSet.DistancePp(baseXs[0], baseYs[0], baseXs[2], baseYs[2], out HTuple baseDistance13);
                HOperatorSet.DistancePp(baseXs[2], baseYs[2], baseXs[3], baseYs[3], out HTuple baseDistance34);
                HOperatorSet.DistancePp(baseXs[1], baseYs[1], baseXs[3], baseYs[3], out HTuple baseDistance24);

                //LogManager.GetInstance().LogInfo("Mark1-Mark2:distance={0},基准distance={1}", distance12, baseDistance12);
                //LogManager.GetInstance().LogInfo("Mark3-Mark4:distance={0},基准distance={1}", distance34, baseDistance34);
                //LogManager.GetInstance().LogInfo("Mark1-Mark3:distance={0},基准distance={1}", distance13, baseDistance13);
                //LogManager.GetInstance().LogInfo("Mark2-Mark4:distance={0},基准distance={1}", distance24, baseDistance24);

                ShowDistance(baseXs, baseYs, out _);
                ShowDistance(wx, wy, out _);

                HTupleVector indexVector = new HTupleVector(1);
                //indexVector[0].T = new HTuple(0, 1);
                //indexVector[1].T = new HTuple(1, 2);
                //indexVector[2].T = new HTuple(2, 3);
                //indexVector[3].T = new HTuple(0, 3);
                //indexVector[4].T = new HTuple(0, 2);
                //indexVector[5].T = new HTuple(1, 3);
                //indexVector[6].T = new HTuple(1, 2, 3);
                //indexVector[7].T = new HTuple(0, 2, 3);
                //indexVector[8].T = new HTuple(0, 1, 3);
                //indexVector[9].T = new HTuple(0, 1, 2);
                //indexVector[10].T = new HTuple(0, 1, 2, 3);
                indexVector[0].T = new HTuple(0, 1, 2, 3);
                HTuple baseDist = new HTuple();
                HTuple currDist = new HTuple();
                HTuple hBaseXs = baseXs;
                HTuple hBaseYs = baseYs;
                HTuple error = new HTuple();
                for (int i = 0; i < indexVector.Length; i++)
                {
                    HOperatorSet.VectorToRigid(
                        hBaseXs.TupleSelect(indexVector[i].T), hBaseYs.TupleSelect(indexVector[i].T),
                        wx.TupleSelect(indexVector[i].T), wy.TupleSelect(indexVector[i].T), out var homMat2D1);
                    HOperatorSet.AffineTransPoint2d(homMat2D1, hBaseXs, hBaseYs, out var qx, out var qy);
                    error[i] = ((qx - wx) * (qx - wx) + (qy - wy) * (qy - wy)).TupleSqrt().TupleMean().D;
                }
                var sortIndex = error.TupleSortIndex();
                var selectedIndex = indexVector[sortIndex[0]].T;
                HOperatorSet.VectorToRigid(
                        hBaseXs.TupleSelect(selectedIndex), hBaseYs.TupleSelect(selectedIndex),
                        wx.TupleSelect(selectedIndex), wy.TupleSelect(selectedIndex), out var homMat2DBase2Cur);


                //HOperatorSet.VectorToRigid(baseXs, baseYs, worldX, worldY, out var homMat2DBase2Cur);

                HOperatorSet.AffineTransPoint2d(homMat2DBase2Cur, rotateMarkCalib.X, rotateMarkCalib.Y, out var rotateMarkTargetXCalib, out var rotateMarkTargetYCalib);
                HOperatorSet.HomMat2dToAffinePar(homMat2DBase2Cur, out var _, out var _, out var phi, out var _, out var _, out var _);

                //phi 弧度
               var axisTPos = phi * rad2AxisTScale;
                var markRow = rowInterpolation.Interpolate(axisTPos);
                var markColumn = columnInterpolation.Interpolate(axisTPos);

                HOperatorSet.ImagePointsToWorldPlane(bottomCamParam, bottomPose, markRow, markColumn, "mm", out var tempRotateMarkXCalib, out var tempRotateMarkYCalib);

                HOperatorSet.AffineTransPoint2d(homMat2DCalib2Axis, rotateMarkTargetXCalib, rotateMarkTargetYCalib, out var rotateMarkTargetXAxis, out var rotateMarkTargetYAxis);
                HOperatorSet.AffineTransPoint2d(homMat2DCalib2Axis, tempRotateMarkXCalib, tempRotateMarkYCalib, out var rotateMarkXAxis, out var rotateMarkYAxis);


                op.Content = new HPointXY((rotateMarkTargetXAxis - rotateMarkXAxis), (rotateMarkTargetYAxis - rotateMarkYAxis)) { R = axisTPos };

                /*验证转换后的位置差*/
                //HOperatorSet.VectorAngleToRigid(rotateMarkCalib.X, rotateMarkCalib.Y, 0, rotateMarkTargetXCalib, rotateMarkTargetYCalib, phi, out var homMat2D);
                //HOperatorSet.AffineTransPoint2d(homMat2D, baseXs, baseYs, out var targetXCheck, out var targetYCheck);
                //var diffX = targetXCheck - wx;
                //var diffY = targetYCheck - wy;
                //var diffXY = (diffX * diffX + diffY * diffY).TupleSqrt();
                //LogManager.GetInstance().LogProcess($"转换后的位置差:\nX:{diffX},\nY:{diffY},\nDistance:{diffXY}");

                //using StreamWriter sw = new StreamWriter("distance.txt", true);
                //sw.WriteLine($"*{DateTime.Now:yyyy-MM-dd HH:mm:ss:fffff}");
                //sw.WriteLine($"*转换后的位置差:\nX:={diffX}\nY:={diffY}\nDistance:={diffXY}\n");
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
        }

        /// <summary>
        /// 打印xy坐标，并且计算6条距离
        /// </summary>
        /// <param name="hx"></param>
        /// <param name="hy"></param>
        /// <param name="distance"></param>
        /// <exception cref="ArgumentException"></exception>
        public void ShowDistance(HTuple hx, HTuple hy, out HTuple distance, [CallerArgumentExpression(nameof(hx))] string? xExp=null, [CallerArgumentExpression(nameof(hy))] string? yExp = null)
        {
            if (hx.Length != 4 || hx.Length != 4)
            {
                throw new ArgumentException("x,y must have 4 elements.");
            }
            List<List<int>> pairs = [[0, 2], [1, 3], [0, 1], [2, 3], [0, 3], [1, 2]];
            distance = new HTuple();
            for (int i = 0; i < pairs.Count; i++)
            {
                int a = pairs[i][0];
                int b = pairs[i][1];
                double dx = hx[a] - hx[b];
                double dy = hy[a] - hy[b];
                distance[i] = Math.Sqrt(dx * dx + dy * dy);
            }
            using StreamWriter sw = new StreamWriter("distance.txt", true);
            sw.WriteLine($"*{DateTime.Now:yyyy-MM-dd HH:mm:ss:fffff}");
            sw.WriteLine($"{xExp}:= {hx}");
            sw.WriteLine($"{yExp}:= {hy}");
            sw.WriteLine($"distance_{xExp}{yExp}:= {distance}\r\n");
        }

        /// <summary>
        /// 获取Mark像素点(基准)
        /// </summary>
        /// <param name="image">图像</param>
        /// <param name="window"></param>
        /// <param name="typeMark"></param>
        /// <returns></returns>
        public OperateResult<List<HPointRC>> GetPrintMark(HImage image, HWindow window, HTuple typeMark)
        {
            OperateResult<List<HPointRC>> op = new OperateResult<List<HPointRC>>();
            op.IsSuccess = true;
            try
            {
                HalconSourceCode.GetPrintMark(image, window, typeMark, out HTuple row, out HTuple column);
                if (row.Length == 0)
                {
                    op.SetFailure("未识别到Mark点");
                    return op;
                }
                op.Content = new List<HPointRC>();
                for (int i = 0; i < row.Length; i++)
                {
                    op.Content.Add(new HPointRC(row[i], column[i]));
                }
                return op;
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
        public OperateResult<List<HPointRC>> GetProductMark(HImage image, HWindow window, HTuple typeMark)
        {
            OperateResult<List<HPointRC>> op = new OperateResult<List<HPointRC>>();
            op.IsSuccess = true;
            try
            {
                HOperatorSet.SetWindowParam(window, "flush", "false");
                HalconSourceCode.GetProductMark(image, window, typeMark, out HTuple row, out HTuple column);
                if (row.Length == 0)
                {
                    op.SetFailure("未识别到Mark点");
                    return op;
                }
                op.Content = Enumerable.Range(0, row.Length).Select(i => new HPointRC(row[i].D, column[i].D)).ToList();
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
            finally
            {
                HOperatorSet.SetWindowParam(window, "flush", "true");
                window.FlushBuffer();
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
                HalconSourceCode.GetNineRotateMark(image, window, out HTuple row, out HTuple column);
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
        public OperateResult<List<HPointRC>> GetBorderMark(HImage image, HWindow window, string type)
        {
            OperateResult<List<HPointRC>> op = new OperateResult<List<HPointRC>>();
            op.IsSuccess = true;
            try
            {
                HalconSourceCode.GetCalibMark(image, window, type, out HTuple rows, out HTuple columns);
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
    }
}
