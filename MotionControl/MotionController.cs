using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using LiveChartsCore.Kernel.Sketches;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace IModule.FDLPT.MotionControl
{
    public class MotionController : IMotionController
    {
        IPLC _plc;
        public MotionController(IPLC plc)
        {
            _plc = plc;
        }
        /// <summary>
        /// 绝对运动
        /// </summary>
        /// <param name="axisId">轴Id</param>
        /// <param name="position">目标位置</param>
        /// <param name="speed">运动速度</param>
        /// <returns></returns>
        public Task<bool> AbsoluteMoveAsync(int axisId, double position, double speed)
        {
            return Task.Run(() =>
            {
                //计算地址
                //绝对运动直接写到目标位置
                //写入速度
                //发送开始运动信号
                //判断是否到位
                return true;
            });
        }

        /// <summary>
        /// 下使能
        /// </summary>
        /// <param name="axisId">轴Id</param>
        /// <returns></returns>
        public Task<bool> DisableAsync(int axisId)
        {
            return null;
        }

        public Task<bool> EmergencyStopAsync(int axisId)
        {
            return null;
        }

        /// <summary>
        /// 轴Id
        /// </summary>
        /// <param name="axisId"></param>
        /// <returns></returns>
        public Task<bool> EnableAsync(int axisId)
        {
            return null;
        }

        public Task<double> GetActualPositionAsync(int axisId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> HomeAsync(int axisId)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 判断轴是否到位
        /// </summary>
        /// <param name="axisId">轴id</param>
        /// <param name="targetPos">目标位置</param>
        /// <param name="tolerance">误差值</param>
        /// <returns></returns>
        public bool IsInPosition(int axisId, double targetPos, double tolerance = 0.01)
        {
            try
            {
                //读取PLC该轴当前位置
                var op = _plc.Read<double>("");
                if (op.IsSuccess)
                {
                    var val = op.Content;
                    if (Math.Abs(val - targetPos) > tolerance)
                    {
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().Log(ELogType.Error, ex.Message);
                return false;
            }
        }

        public Task<bool> JogNegativeAsync(int axisId, double speed)
        {
            throw new NotImplementedException();
        }

        public Task<bool> JogPositiveAsync(int axisId, double speed)
        {
            throw new NotImplementedException();
        }

        public Task<bool> RelativeMoveAsync(int axisId, double distance, double speed)
        {
            throw new NotImplementedException();
        }

        public Task<bool> StopAsync(int axisId)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAxisStatusAsync(Axis axis)
        {
            throw new NotImplementedException();
        }


        /// <summary>
        /// 检查轴是否在运动
        /// </summary>
        private bool IsAxisMoving(int axisId)
        {
            // 这里根据你的运动控制卡接口实现
            // 示例：
            try
            {
                // 返回轴的运动状态
                var op = _plc.Read<bool>("");
                if (op.IsSuccess)
                {
                    return op.Content;       
                }
                else
                {
                    LogManager.GetInstance().Log(ELogType.Error, $"检查轴 {axisId} 运动状态时出错");
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().Log(ELogType.Error, $"检查轴 {axisId} 运动状态时出错");
                return false; // 出错时假设轴已停止
            }
        }

        /// <summary>
        /// 等待运动完成
        /// </summary>
        /// <param name="axisId">轴ID</param>
        /// <param name="timeout">超时时间(毫秒)，默认2秒</param>
        /// <returns>等待结果，true表示移动完成，false表示超时</returns>
        public Task<bool> WaitForMoveAsync(int axisId, int timeout = 2000)
        {
            return Task.Run(async() =>
            {
                // 记录开始时间
                var startTime = DateTime.Now;

                try
                {
                    // 等待直到轴停止或超时
                    while ((DateTime.Now - startTime).TotalMilliseconds < timeout)
                    {
                        // 检查轴是否还在运动
                        if (!IsAxisMoving(axisId))
                        {
                            return true; // 轴已停止，移动完成
                        }

                        // 等待一段时间再检查
                        await Task.Delay(200);
                    }

                    // 如果超时，可以选择停止轴
                    LogManager.GetInstance().Log(ELogType.Error, $"轴 {axisId} 移动等待超时");
                    return false; // 超时
                }
                catch (Exception ex)
                {
                    LogManager.GetInstance().Log(ELogType.Error, $"等待轴 {axisId} 移动时出错");
                    return false;
                }
            });
        }

        /// <summary>
        /// 转台旋转
        /// </summary>
        /// <param name="angle">旋转角度</param>
        /// <returns></returns>
        public async Task RotateTableAsync(double angle = 60)
        {
            
        }
        /// <summary>
        /// 移动到印刷位置（加补偿）
        /// </summary>
        /// <param name="side">台面</param>
        /// <param name="offset">偏移</param>
        /// <returns></returns>
        public async Task MoveToPositionWithOffset(TableSide side, HPointXY offset)
        {
            switch (side)
            {
                case TableSide.Left:
                    Axis x = new Axis();
                    Axis y = new Axis();
                    Axis t = new Axis();
                    //基准位置加上偏移
                    x.AbsolutePosition = 0 + (double)offset.X; 
                    y.AbsolutePosition = 0 + (double)offset.Y;
                    t.AbsolutePosition = 0 + (double)offset.R;
                    
                    var taskx = AbsoluteMoveAsync(x.AxisId, x.AbsolutePosition, x.MoveSpeed);
                    var tasky = AbsoluteMoveAsync(y.AxisId, y.AbsolutePosition, y.MoveSpeed);
                    var taskt = AbsoluteMoveAsync(t.AxisId, t.AbsolutePosition, t.MoveSpeed);
                    Task.WaitAll(taskx, tasky, taskt);
                    break;
                case TableSide.Right:
                    break;
                default:
                    break;
            }
        }
        /// <summary>
        /// 开始打印
        /// </summary>
        /// <param name="side">台面</param>
        /// <returns></returns>
        public async Task PrintAsync(TableSide side)
        {
            switch (side)
            {
                case TableSide.Left:
                    break;
                case TableSide.Right:
                    break;
                default:
                    break;
            }
        }
    }
}
