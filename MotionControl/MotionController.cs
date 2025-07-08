using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using LiveChartsCore.Kernel.Sketches;
using Master.Core;
using Master.Core.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Logging;
using NPOI.SS.Formula.Functions;
using NPOI.XSSF.Streaming.Values;
using OpenTK.Audio.OpenAL;
using Org.BouncyCastle.Asn1.Pkcs;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace IModule.FDLPT.MotionControl
{
    public class MotionController : IMotionController
    {
        IPLCOperation _plc;
        GlobalService _service;
        public MotionController(IPLCOperation plc, GlobalService service)
        {
            _plc = plc;
            _service = service;
        }

        /// <summary>
        /// 上使能
        /// </summary>
        /// <param name="axisId">轴Id</param>
        /// <returns></returns>
        public async Task<OperateResult> EnableAsync(int axisId)
        {
            OperateResult op = new OperateResult();
            try
            {
                op.IsSuccess = true;
                string label = PLCLabel.BuildLabel("Axis", "[", axisId.ToString(), "]", ".下发", ".PowerOff");
                await _plc.WriteAsync(label, false);
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
        }

        /// <summary>
        /// 下使能
        /// </summary>
        /// <param name="axisId">轴Id</param>
        /// <returns></returns>
        public async Task<OperateResult> DisableAsync(int axisId)
        {
            OperateResult op = new OperateResult();
            try
            {
                op.IsSuccess = true;
                string label = PLCLabel.BuildLabel("Axis", "[", axisId.ToString(), "]", ".下发", ".PowerOff");
                await _plc.WriteAsync(label, true);
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
        }

        /// <summary>
        /// 回零
        /// </summary>
        /// <param name="axisId">轴Id</param>
        /// <returns></returns>
        public async Task<OperateResult> HomeAsync(int axisId)
        {
            OperateResult op = new OperateResult();
            try
            {
                op.IsSuccess = true;
                string label = PLCLabel.BuildLabel("Axis", "[", axisId.ToString(), "]", ".下发", ".Home");
                await _plc.WriteAsync(label, true);
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
        }

        /// <summary>
        /// 复位
        /// </summary>
        /// <param name="axisId">轴Id</param>
        /// <returns></returns>
        public async Task<OperateResult> ResetAsync(int axisId)
        {
            OperateResult op = new OperateResult();
            try
            {
                op.IsSuccess = true;
                string label = PLCLabel.BuildLabel("Axis", "[", axisId.ToString(), "]", ".下发", ".Reset");
                await _plc.WriteAsync(label, true);
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
        }

        /// <summary>
        /// 停止
        /// </summary>
        /// <param name="axisId">轴Id</param>
        /// <returns></returns>
        public async Task<OperateResult> StopAsync(int axisId)
        {
            OperateResult op = new OperateResult();
            try
            {
                op.IsSuccess = true;
                EAxisName axis = (EAxisName)axisId;
                MessageBox.Show("未实现");
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
        }

        /// <summary>
        /// 获取使能状态
        /// </summary>
        /// <param name="axisId">轴Id</param>
        /// <returns></returns>
        public async Task<OperateResult<bool>> GetIsEnabledAsync(int axisId)
        {
            OperateResult<bool> op = new OperateResult<bool>();
            try
            {
                string label = PLCLabel.BuildLabel("Axis", "[", axisId.ToString(), "]", ".状态", ".ServoOn");
                return await _plc.ReadAsync<bool>(label);
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
        }

        /// <summary>
        /// 获取回零状态
        /// </summary>
        /// <param name="axisId">轴Id</param>
        /// <returns></returns>
        public async Task<OperateResult<bool>> GetIsHomedAsync(int axisId)
        {
            OperateResult<bool> op = new OperateResult<bool>();
            try
            {
                string label = PLCLabel.BuildLabel("Axis", "[", axisId.ToString(), "]", ".状态", ".Homed");
                return await _plc.ReadAsync<bool>(label);
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
        }

        /// <summary>
        /// 获取正极限状态
        /// </summary>
        /// <param name="axisId">轴Id</param>
        /// <returns></returns>
        public async Task<OperateResult<bool>> GetPosLimitStatusAsync(int axisId)
        {
            OperateResult<bool> op = new OperateResult<bool>();
            op.IsSuccess = true;
            try
            {
                string label = PLCLabel.BuildLabel("Axis", "[", axisId.ToString(), "]", ".状态", ".PositiveLimitInput");
                return await _plc.ReadAsync<bool>(label);
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
        }

        /// <summary>
        /// 获取负极限状态
        /// </summary>
        /// <param name="axisId">轴Id</param>
        /// <returns></returns>
        public async Task<OperateResult<bool>> GetNegLimitStatusAsync(int axisId)
        {
            OperateResult<bool> op = new OperateResult<bool>();
            op.IsSuccess = true;
            try
            {
                string label = PLCLabel.BuildLabel("Axis", "[", axisId.ToString(), "]", ".状态", ".NegativeLimitInput");
                return await _plc.ReadAsync<bool>(label);
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
        }

        /// <summary>
        /// 获取当前位置
        /// </summary>
        /// <param name="axisId">轴Id</param>
        /// <returns></returns>
        public async Task<OperateResult<float>> GetCurrentPositionAsync(int axisId)
        {
            OperateResult<float> op = new OperateResult<float>();
            try
            {
                string label = PLCLabel.BuildLabel("Axis", "[", axisId.ToString(), "]", ".状态", ".ActPos");
                return await _plc.ReadAsync<float>(label);
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
        }

        /// <summary>
        /// 获取当前速度
        /// </summary>
        /// <param name="axisId">轴Id</param>
        /// <returns></returns>
        public async Task<OperateResult<float>> GetCururentSpeedAsync(int axisId)
        {
            OperateResult<float> op = new OperateResult<float>();
            try
            {
                string label = PLCLabel.BuildLabel("Axis", "[", axisId.ToString(), "]", ".状态", ".ActVel");
                return await _plc.ReadAsync<float>(label);
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
        }

        /// <summary>
        /// 设置速度
        /// </summary>
        /// <param name="axisId">轴Id</param>
        /// <param name="speed">速度</param>
        /// <returns></returns>
        public async Task<OperateResult> SetSpeedAsync(int axisId, float speed)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                string label = PLCLabel.BuildLabel("Axis", "[", axisId.ToString(), "]", ".参数", ".Vel");
                return await _plc.WriteAsync(label, speed);
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
        }

        /// <summary>
        /// 设置位置
        /// </summary>
        /// <param name="axisId">轴Id</param>
        /// <param name="speed">位置</param>
        /// <returns></returns>
        public async Task<OperateResult> SetPositionAsync(int axisId, float position)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                string label = PLCLabel.BuildLabel("Axis", "[", axisId.ToString(), "]", ".参数", ".Pos");
                return await _plc.WriteAsync(label, position);
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
        }

        /// <summary>
        /// Jog+
        /// </summary>
        /// <param name="axisId">轴Id</param>
        /// <param name="status">开始/停止</param>
        public async Task<OperateResult> JogPositiveAsync(int axisId, bool status)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                string label = PLCLabel.BuildLabel("Axis", "[", axisId.ToString(), "]", ".下发", ".JogPos");
                return await _plc.WriteAsync(label, status);
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
        }

        /// <summary>
        /// Jog-
        /// </summary>
        /// <param name="axisId">轴Id</param>
        /// <param name="status">开始/停止</param>
        /// <returns></returns>
        public async Task<OperateResult> JogNegativeAsync(int axisId, bool status)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                string label = PLCLabel.BuildLabel("Axis", "[", axisId.ToString(), "]", ".下发", ".JogNeg");
                return await _plc.WriteAsync(label, status);
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
        }

        /// <summary>
        /// 绝对运动
        /// </summary>
        /// <param name="axisId">轴Id</param>
        /// <param name="position">目标位置</param>
        /// <param name="speed">运动速度</param>
        /// <param name="posId">点位选择</param>
        /// <param name="wait">是否等待</param>
        /// <param name="timeOut">超时阈值</param>
        /// <returns></returns>
        public async Task<OperateResult> AbsoluteMoveAsync(int axisId, float position, float speed, bool wait = true, int timeOut = 1000 * 10)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                string cmdLabel = PLCLabel.BuildLabel("Axis", "[", axisId.ToString(), "]", ".下发", ".Abs");

                //// 写入位置和速度
                var velTask = SetSpeedAsync(axisId, speed);
                var posTask = SetPositionAsync(axisId, position);
                await Task.WhenAll(velTask, posTask);

                ////触发绝对运动
                return await _plc.WriteAsync(cmdLabel, true);

                //if (wait)
                //{
                //    var reached = ctlTag.Members[15].Members[posId + 2];
                //    var sw = Stopwatch.StartNew();

                //    while (sw.ElapsedMilliseconds < timeOut)
                //    {
                //        var result = _plc.Read<bool>(reached.TT);
                //        if (!result.IsSuccess)
                //        {
                //            op.SetFailure("读取到位信号失败");
                //            return op;
                //        }
                //        if (result.GetValue())
                //        {
                //            await Task.Delay(100); // 添加小延迟，避免频繁读取
                //        }
                //        else
                //        {
                //            return op;
                //        }
                //    }
                //    op.SetFailure("等待到位信号超时");
                //    return op;
                //}
                //return op;
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
        }
        
        /// <summary>
        /// 相对运动
        /// </summary>
        /// <param name="axisId">轴Id</param>
        /// <param name="position">目标位置</param>
        /// <param name="speed">运动速度</param>
        /// <param name="posId">点位选择</param>
        /// <param name="wait">是否等待</param>
        /// <param name="timeOut">超时阈值</param>
        public async Task<OperateResult> RelativeMoveAsync(int axisId, float position, float speed, bool wait = true, int timeOut = 1000 * 10)
        {
            string cmdLabel = PLCLabel.BuildLabel("Axis", "[", axisId.ToString(), "]", ".下发", ".Rel");

            //// 写入位置和速度
            var velTask = SetSpeedAsync(axisId, speed);
            var posTask = SetPositionAsync(axisId, position);
            await Task.WhenAll(velTask, posTask);

            ////触发对运动
            return await _plc.WriteAsync(cmdLabel, true);
        }
        
        /// <summary>
        /// 判断轴是否到位
        /// </summary>
        /// <param name="axisId">轴id</param>
        /// <param name="targetPos">目标位置</param>
        /// <param name="tolerance">误差值</param>
        /// <returns></returns>
        public async Task<OperateResult<bool>> IsInPositionAsync(int axisId, float targetPos, float tolerance = 0.01f)
        {
            try
            {
                //读取PLC该轴当前位置
                var op = await _plc.ReadAsync<bool>("");
                if (op.IsSuccess)
                {
                    var val = 0;
                    if (Math.Abs(val - targetPos) > tolerance)
                    {
                        return op;
                    }
                }
                return op;
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().Log(ELogType.Error, ex.Message);
                return new OperateResult<bool>();
            }
        }

        /// <summary>
        /// 更新轴状态
        /// </summary>
        /// <param name="axis"></param>
        /// <returns></returns>
        public async Task<OperateResult> UpdateAxisStatusAsync(Axis axis)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                string label = PLCLabel.BuildLabel("Axis", "[", axis.AxisId.ToString(), "]", ".状态");
                return await ((CIP)_plc).ReadStructAsync<Axis>(label, axis);
            }
            catch (Exception ex)
            {
                op.SetFailure($"更新轴状态失败\n{ex.Message}");
                return op;
            }
            
        }

        /// <summary>
        /// 等待运动完成
        /// </summary>
        /// <param name="axisId">轴ID</param>
        /// <param name="timeout">超时时间(毫秒)，默认2秒</param>
        /// <returns>等待结果，true表示移动完成，false表示超时</returns>
        public async Task<OperateResult<bool>> WaitForMoveAsync(int axisId, float position, int timeout = 2000)
        {
            OperateResult<bool> op = new OperateResult<bool>();
            // 记录开始时间
            Stopwatch sw = Stopwatch.StartNew();

            try
            {
                // 等待直到轴停止或超时
                while (sw.ElapsedMilliseconds < timeout)
                {
                    // 检查轴是否还在运动
                    if (!IsAxisMoving(axisId))
                    {
                        return await IsInPositionAsync(axisId, position); // 轴已停止，移动完成
                    }

                    // 等待一段时间再检查
                    await Task.Delay(200);
                }

                // 如果超时，可以选择停止轴
                string info = $"轴 {axisId} 移动等待超时";
                LogManager.GetInstance().Log(ELogType.Error, info);
                op.SetFailure(info);
                return op; // 超时
            }
            catch (Exception ex)
            {
                string info = $"轴 {axisId} 移动时出错";
                LogManager.GetInstance().Log(ELogType.Error, info);
                op.SetFailure(info);
                return op;
            }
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
        
        #region 快捷操作
        /// <summary>
        /// 用工位获取台盘号
        /// </summary>
        /// <param name="workPos"></param>
        /// <returns></returns>
        public async Task<OperateResult<TableId>> GetTableIdByWorkPosAsync(WorkPos workPos = WorkPos.Pos2)
        {
            OperateResult<TableId> op = new OperateResult<TableId>();
            op.IsSuccess = true;
            try
            {
                int id = 0;
                foreach (var item in PLCLabel.TableLabels[workPos.GetDescription()])
                {
                    var isInSheetPos_op = await _plc.ReadAsync<bool>(item);
                    if (isInSheetPos_op.IsSuccess && isInSheetPos_op.Content)
                    {
                        op.Content = (TableId)id;
                        return op;
                    }
                    id++;
                }
                op.SetFailure("未找到该工位台盘号");
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure($"获取台盘号失败\n{ex.Message}");
                return op;
            }
        }

        /// <summary>
        /// 转台旋转
        /// </summary>
        /// <param name="angle">旋转角度</param>
        /// <returns></returns>
        public async Task<OperateResult> RotateTableAsync()
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                var ret = await _plc.WriteAsync<bool>(PLCLabel.Turntable_Issue_Start, true);
                ret.Check("转台转动");
                return ret;
            }
            catch (Exception ex)
            {
                op.SetFailure("转台运动失败" + ex.Message);
                return op;
            }
        }

        /// <summary>
        /// 开始打印
        /// </summary>
        /// <returns></returns>
        public async Task<OperateResult> PrintAsync()
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                return await _plc.WriteAsync(PLCLabel.Print_Issue_SinglePrint, true);
            }
            catch (Exception ex)
            {
                op.SetFailure($"开始印刷失败{ex.Message}");
                return op;
            }
            //switch (side)
            //{
            //    case TableSide.Left:
            //        break;
            //    case TableSide.Right:

            //        break;
            //    default:
            //        break;
            //}
        }

        /// <summary>
        /// 设置真空状态
        /// </summary>
        /// <param name="workPos">工位</param>
        /// <param name="status">状态</param>
        /// <param name="side">台面</param>
        /// <returns></returns>
        public async Task<OperateResult> SetTableVacuumAsync(WorkPos workPos, bool status, TableSide side = TableSide.Right)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                var ret = await GetTableIdByWorkPosAsync(workPos);
                if (!ret.IsSuccess)
                {
                    op.SetFailure(ret.Message);
                    return op;
                }
                return await SetTableVacuumAsync(ret.Content, status, side);
            }
            catch (Exception ex)
            {
                op.SetFailure($"切换{side}侧真空状态\n" + ex.Message);
                return op;
            }
        }

        /// <summary>
        /// 设置真空状态
        /// </summary>
        /// <param name="id">台盘号</param>
        /// <param name="status">状态</param>
        /// <param name="side">台面</param>
        /// <returns></returns>
        public async Task<OperateResult> SetTableVacuumAsync(TableId id, bool status, TableSide side = TableSide.Right)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                string label = PLCLabel.GetVacuumLabel(id, side, status);
                return await _plc.WriteAsync(label, status);
            }
            catch (Exception ex)
            {
                op.SetFailure($"切换{side}侧真空状态\n" + ex.Message);
                return op;
            }
        }

        /// <summary>
        /// 检查真空状态
        /// </summary>
        /// <param name="id">台盘号</param>
        /// <param name="status">状态</param>
        /// <param name="side">台面</param>
        /// <returns></returns>
        public OperateResult CheckTableVacuumAysnc(TableId id, bool status, TableSide side = TableSide.Right)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                MessageBox.Show("未实现");
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure("检查真空失败\n" + ex.Message);
                return op;
            }
        }

        /// <summary>
        /// 打开光源
        /// </summary>
        /// <param name="id">1:上相机光源  2:下相机光源  3:上下相机光源 0:关闭光源</param>
        /// <returns></returns>
        public async Task<OperateResult> SwitchLightAsync(int id)
        {
            OperateResult<TableId> op = new OperateResult<TableId>();
            op.IsSuccess = true;
            if (id < 0 || id > 3)
            {
                op.SetFailure("参数输入有误");
                return op;
            }
            try
            {
                MessageBox.Show("未实现");
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure($"开启光源失败\n{ex.Message}");
                return op;
            }
        }

        /// <summary>
        /// 写入纠偏偏移，运动印刷轴XYT
        /// </summary>
        /// <param name="tableId">台面Id</param>
        /// <param name="offset">偏移</param>
        /// <param name="isCalib">是否标定模式</param>
        /// <returns></returns>
        public async Task<OperateResult> MoveXYTWithOffset(TableId tableId, HPointXY offset, bool isCalib = false)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                string preLabel = PLCLabel.BuildLabel("纠偏", ".下发", "[", tableId.GetDescription(), "]");
                string xLabel = PLCLabel.BuildLabel(preLabel, "X轴偏移量");
                string yLabel = PLCLabel.BuildLabel(preLabel, "X轴偏移量");
                string tLabel = PLCLabel.BuildLabel(preLabel, "X轴偏移量");
                string cmdLabel = PLCLabel.BuildLabel(preLabel, isCalib ? "校正触发" : "相机触发");

                Task taskX = _plc.WriteAsync(xLabel, offset.X);
                Task taskY = _plc.WriteAsync(xLabel, offset.Y);
                Task taskT = _plc.WriteAsync(xLabel, offset.R);
                await Task.WhenAll(taskX, taskY, taskT);

                await _plc.WriteAsync(cmdLabel, true);
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure($"写入偏移失败,IsCalib:{isCalib}\n{ex.Message}");
                return op;
            }
        }

        /// <summary>
        /// 写入纠偏偏移，运动印刷轴XYT
        /// </summary>
        /// <param name="workPos">工位号</param>
        /// <param name="offset">偏移</param>
        /// <param name="isCalib">是否标定模式</param>
        /// <returns></returns>
        public async Task<OperateResult> MoveXYTWithOffset(WorkPos workPos, HPointXY offset, bool isCalib = false)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                var getTableId = await GetTableIdByWorkPosAsync(workPos);
                TableId tableId = TableId.A;
                if (getTableId.IsSuccess)
                {
                    tableId = getTableId.Content;
                }
                else
                {
                    op.SetFailure(getTableId.Message);
                    return op;
                }

                return await MoveXYTWithOffset(tableId, offset, isCalib);
            }
            catch (Exception ex)
            {
                op.SetFailure($"写入偏移失败,IsCalib:{isCalib}\n{ex.Message}");
                return op;
            }
        }
        #endregion
    }
}
