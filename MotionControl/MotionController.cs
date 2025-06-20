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
        OPC _plc;
        GlobalService _service;
        public MotionController(OPC plc, GlobalService service)
        {
            _plc = plc;
            _service = service;
        }

        /// <summary>
        /// 上使能
        /// </summary>
        /// <param name="axisId">轴Id</param>
        /// <returns></returns>
        public OperateResult Enable(int axisId)
        {
            OperateResult op = new OperateResult();
            try
            {
                op.IsSuccess = true;
                EAxisName axis = (EAxisName)axisId;
                var tag = _plc.GetTagInfoByGroup("Axis").FirstOrDefault(o => o.Description == axis.GetDescription()).Members[0];
                return _plc.Write<bool>(tag.TT, true);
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
        public OperateResult Disable(int axisId)
        {
            OperateResult op = new OperateResult();
            try
            {
                op.IsSuccess = true;
                EAxisName axis = (EAxisName)axisId;
                var tag = _plc.GetTagInfoByGroup("Axis").FirstOrDefault(o => o.Description == axis.GetDescription()).Members[0];
                return _plc.Write<bool>(tag.TT, false);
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
        public OperateResult Home(int axisId)
        {
            OperateResult op = new OperateResult();
            try
            {
                op.IsSuccess = true;
                EAxisName axis = (EAxisName)axisId;
                var tag = _plc.GetTagInfoByGroup("Axis").FirstOrDefault(o => o.Description == axis.GetDescription()).Members[1];
                return _plc.Write<bool>(tag.TT, true);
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
        public OperateResult Reset(int axisId)
        {
            OperateResult op = new OperateResult();
            try
            {
                op.IsSuccess = true;
                EAxisName axis = (EAxisName)axisId;
                var tag = _plc.GetTagInfoByGroup("Axis").FirstOrDefault(o => o.Description == axis.GetDescription()).Members[2];
                return _plc.Write<bool>(tag.TT, true);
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
        public OperateResult Stop(int axisId)
        {
            OperateResult op = new OperateResult();
            try
            {
                op.IsSuccess = true;
                EAxisName axis = (EAxisName)axisId;
                var tag = _plc.GetTagInfoByGroup("Axis").FirstOrDefault(o => o.Description == axis.GetDescription()).Members[3];
                return _plc.Write<bool>(tag.TT, true);
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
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
        public async Task<OperateResult> RotateTableAsync()
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                var tag = _plc.GetTagInfoByGroup("Operation").FirstOrDefault();
                var ret = await _plc.WriteAsync<bool>(tag.Members[4].TT, true);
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
                    //Task.WaitAll(taskx, tasky, taskt);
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
        /// <returns></returns>
        public async Task<OperateResult> PrintAsync()
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                var tag = _plc.GetTagInfoByGroup("Calib").FirstOrDefault()!;
                return await _plc.WriteAsync(tag.Members[6].TT, 1);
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

        OperateResult IMotionController.EmergencyStopAsync(int axisId)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 设置Jog速度
        /// </summary>
        /// <param name="axisId">轴Id</param>
        /// <param name="speed">Jog速度</param>
        /// <returns></returns>
        public OperateResult SetJogSpeed(int axisId, double speed)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                var tag = _plc.GetTagInfoByGroup("Axis").FirstOrDefault(o => o.Description == ((EAxisName)axisId).GetDescription());
                var vel = tag.Members[8];
                var ret = _plc.Write<float>(vel.TT, (float)speed);
                ret.Check($"Jog速度{speed}写入");
                return ret;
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
                var tag = _plc.GetTagInfoByGroup("Axis").FirstOrDefault(o => o.Description == ((EAxisName)axisId).GetDescription());
                var cmd = tag.Members[6];
                var ret = await _plc.WriteAsync<bool>(cmd.TT, status);
                ret.Check($"Jog运动{status}写入");
                return ret;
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
                var tag = _plc.GetTagInfoByGroup("Axis").FirstOrDefault(o => o.Description == ((EAxisName)axisId).GetDescription());
                var cmd = tag.Members[7];
                var ret = await _plc.WriteAsync<bool>(cmd.TT, status);
                ret.Check($"Jog运动{status}写入");
                return ret;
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
        public async Task<OperateResult> AbsoluteMoveAsync(int axisId, double position, double speed, short posId = -1, bool wait = true, int timeOut = 1000 * 10)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                // 获取控制标签
                var ctlTag = _plc.GetTagInfoByGroup("Axis").FirstOrDefault(o => o.Description == ((EAxisName)axisId).GetDescription());
                // 获取参数标签
                var paramTag = _plc.GetTagInfoByGroup("AxisParam").FirstOrDefault(o => o.Description == ((EAxisName)axisId).GetDescription());

                if (ctlTag == null || paramTag == null)
                {
                    op.SetFailure("未找到对应标签");
                    return op;
                }
                // 写入位置和速度
                var positionTag = paramTag.Members[1].Members[posId + 1];   //因为第0位是绝对运动位置的数据，应该从1开始，所以加1
                var speedTag = paramTag.Members[2].Members[posId + 1];   //因为第0位是绝对运动速度的数据，应该从1开始，所以加1
                // 选择点位
                var posSelected = ctlTag.Members[14];

                var op_pos = _plc.WriteAsync(positionTag.TT, position);
                var op_speed = _plc.WriteAsync(speedTag.TT, speed);
                var op_posId = _plc.WriteAsync(posSelected.TT, (short)(posId + 2));  //因为第1位是绝对运动的选择，应该从2开始，所以加2
                await Task.WhenAll(op_pos, op_speed, op_posId);

                //触发绝对运动
                var absCmd = ctlTag.Members[4];
                await _plc.WriteAsync(absCmd.TT, true);

                if (wait)
                {
                    var reached = ctlTag.Members[15].Members[posId + 2];
                    var sw = Stopwatch.StartNew();

                    while (sw.ElapsedMilliseconds < timeOut)
                    {
                        var result = _plc.Read<bool>(reached.TT);
                        if (!result.IsSuccess)
                        {
                            op.SetFailure("读取到位信号失败");
                            return op;
                        }
                        if (result.GetValue())
                        {
                            await Task.Delay(100); // 添加小延迟，避免频繁读取
                        }
                        else
                        {
                            return op;
                        }
                    }
                    op.SetFailure("等待到位信号超时");
                    return op;
                }
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
        }

        public async Task<OperateResult> RelativeMoveAsync(int axisId, double distance, double speed, bool wait = true, int timeOut = 1000 * 10)
        {
            var pos = (await GetCurrentPositionAsync(axisId)).GetValue() + distance;
            return await AbsoluteMoveAsync(axisId, pos, speed, wait: wait, timeOut: timeOut);
        }

        public async Task<OperateResult> MoveToAxisPostion(string axisName, string posName)
        {
            OperateResult op = new OperateResult();
            try
            {
                var tag = _plc.GetTagInfoByGroup("AxisPosition").FirstOrDefault();
                foreach (var member in tag.Members)
                {
                    if (member.Description == $"{axisName}_{posName}")
                    {
                        return await _plc.WriteAsync(member.TT, true);
                    }
                }

                op.SetFailure("未找到该点位，请确认参数或PLC文件");
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure($"点位运动失败{ex.Message}");
                return op;
            }
        }

        OperateResult<double> IMotionController.GetActualPositionAsync(int axisId)
        {
            throw new NotImplementedException();
        }

        OperateResult<bool> IMotionController.IsInPosition(int axisId, double targetPos, double tolerance)
        {
            throw new NotImplementedException();
        }

        OperateResult IMotionController.WaitForMoveAsync(int axisId, int timeout)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAxisStatusAsync(Axis axis)
        {
            throw new NotImplementedException();
        }

        public async Task<OperateResult<bool>> GetIsHomedAsync(int axisId)
        {
            try
            {
                string desc;
                if (axisId > 7 && axisId < 16 || axisId == 25)
                {
                    desc = "CV共有";
                }
                else
                {
                    desc = ((EAxisName)axisId).GetDescription();
                }
                var tag = _plc.GetTagInfoByGroup("AxisParam").FirstOrDefault(o => o.Description == desc);
                var homed = tag.Members[0];

                return await _plc.ReadAsync<bool>(homed.TT);
            }
            catch (Exception ex)
            {
                OperateResult<bool> op = new OperateResult<bool>();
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
            try
            {
                var tag = _plc.GetTagInfoByGroup("Axis").FirstOrDefault(o => o.Description == ((EAxisName)axisId).GetDescription());
                var power = tag.Members[0];
                return await _plc.ReadAsync<bool>(power.TT);
            }
            catch (Exception ex)
            {
                OperateResult<bool> op = new OperateResult<bool>();
                op.SetFailure(ex.Message);
                return op;
            }
        }

        /// <summary>
        /// 获取限位状态
        /// </summary>
        /// <param name="axisId">轴Id</param>
        /// <returns></returns>
        public async Task<OperateResult<bool, bool>> GetLimitStatusAsync(int axisId)
        {
            OperateResult<bool, bool> op = new OperateResult<bool, bool>();
            op.IsSuccess = true;
            try
            {
                var tag = _plc.GetTagInfoByGroup("Axis").FirstOrDefault(o => o.Description == ((EAxisName)axisId).GetDescription());
                var power = tag.Members[13];
                var res = await _plc.ReadAsync<uint>(power.TT);
                if (!res.IsSuccess)
                {
                    op.SetFailure(res.Message);
                    return op;
                }
                var bits = new BitArray(BitConverter.GetBytes(res.Content));
                op.Content1 = bits[0]; // 负限
                op.Content2 = bits[1]; // 正限
                return op;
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
            try
            {
                var tag = _plc.GetTagInfoByGroup("Axis").FirstOrDefault(o => o.Description == ((EAxisName)axisId).GetDescription());
                var pos = tag.Members[11];
                return await _plc.ReadAsync<float>(pos.TT);
            }
            catch (Exception ex)
            {
                OperateResult<float> op = new OperateResult<float>();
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
            try
            {
                var tag = _plc.GetTagInfoByGroup("Axis").FirstOrDefault(o => o.Description == ((EAxisName)axisId).GetDescription());
                var speed = tag.Members[12];
                return await _plc.ReadAsync<float>(speed.TT);
            }
            catch (Exception ex)
            {
                OperateResult<float> op = new OperateResult<float>();
                op.SetFailure(ex.Message);
                return op;
            }
        }

        public async Task<OperateResult> MoveToPrintPosition(HPointXY offset, TableSide side = TableSide.Right)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                var axisX = _service.Axes.FirstOrDefault(o => o.AxisName == EAxisName.PrintX.GetDescription());
                var axisY = _service.Axes.FirstOrDefault(o => o.AxisName == EAxisName.PrintY.GetDescription());
                var axisT = _service.Axes.FirstOrDefault(o => o.AxisName == EAxisName.PrintT.GetDescription());

                var taskX = AbsoluteMoveAsync(axisX.AxisId, (double)(offset.X), axisX.MoveSpeed);
                var taskY = AbsoluteMoveAsync(axisY.AxisId, (double)(offset.Y), axisY.MoveSpeed);
                var taskT = AbsoluteMoveAsync(axisT.AxisId, (double)(offset.R), axisT.MoveSpeed);

                var ret = await Task.WhenAll(taskX, taskY, taskT);

                if (ret.Any(o=>!o.IsSuccess))
                {
                    var message = ret.Where(o => !o.IsSuccess).Select(o => o.Message);
                    op.SetFailure(message.ToJsonString());
                    return op;
                }
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure($"运动失败\n{ex.Message}");
                return op;
            }
        }

        /// <summary>
        /// 用工位获取台盘号
        /// </summary>
        /// <param name="workPos"></param>
        /// <returns></returns>
        public async Task<OperateResult<TableId>> GetTableIdByWorkPos(WorkPos workPos = WorkPos.Pos2)
        {
            OperateResult<TableId> op = new OperateResult<TableId>();
            op.IsSuccess = true;
            try
            {
                var tag = _plc.GetTagInfoByGroup("Display").FirstOrDefault();
                var ret = await _plc.ReadAsync<float>(tag.Members[16].TT);
                var firstPos = ret.GetValue();
                if (firstPos == 0)
                {
                    op.SetFailure("轴异常，请检查轴状态");
                    return op;
                }
                op.Content = (TableId)(((int)firstPos + (int)workPos) % 4 - 1);
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure($"获取台盘号失败\n{ex.Message}");
                return op;
            }
        }


        /// <summary>
        /// 打开光源
        /// </summary>
        /// <param name="id">1:上相机光源  2:下相机光源  3:上下相机光源 0:关闭光源</param>
        /// <returns></returns>
        public async Task<OperateResult> SwitchLight(int id)
        {
            OperateResult<TableId> op = new OperateResult<TableId>();
            op.IsSuccess = true;
            if(id <0 || id > 3)
            {
                op.SetFailure("参数输入有误");
                return op;
            }
            try
            {
                var tag = _plc.GetTagInfoByGroup("Calib").FirstOrDefault()!;
                var ret = await _plc.WriteAsync(tag.Members[10].TT, id);
                if (!ret.IsSuccess)
                {
                    op.SetFailure(ret.Message);
                    return op;
                }
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure($"开启光源失败\n{ex.Message}");
                return op;
            }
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
                var ret = await GetTableIdByWorkPos(workPos);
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
                int index = 14 + (int)side;
                var tag = _plc.GetTagInfoByGroup("Paper")[(int)id];
                var ret = await _plc.WriteAsync<float>(tag.Members[index].TT, status ? 1f : 2f);
                ret.Check($"切换{side}侧真空状态");
                //var check = CheckTableVacuumAysnc(id, status, side);
                //if (!check.IsSuccess)
                //{
                //    op.SetFailure(check.Message);
                //    return op;
                //}
                return ret;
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
                //刷新RollPaperIO状态
                var rollPaperIOTag = _plc.GetTagInfoByGroup("RollPaperIO").FirstOrDefault();
                List<BitArray> rollPaperIOBits = new List<BitArray>();
                var op1 = ((OPC)_plc).ReadArray<uint>(rollPaperIOTag.TT);
                if (op1.IsSuccess)
                {
                    op1.Content.ForEach(o =>
                    {
                        rollPaperIOBits.Add(new BitArray(BitConverter.GetBytes(o)));
                    });
                }

                op.IsSuccess = status == rollPaperIOBits[(int)id][(int)side];
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure("检查真空失败\n" + ex.Message);
                return op;
            }
        }
    }
}
