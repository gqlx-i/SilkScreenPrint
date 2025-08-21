using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.MotionControl;
using Master.Core;
using Master.Core.Module;
using Opc.Ua;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Model
{
    public class ProcessDataHelper
    {
        private static MotionController _motion = IPlatformService.Default.GetSingleton<IMotionController, MotionController>();
        /// <summary>
        /// 相机-像素点字典
        /// </summary>
        private Dictionary<CameraId, HPointRC> _curRCs;
        /// <summary>
        /// 相机-像素点字典
        /// </summary>
        public Dictionary<CameraId, HPointRC> CurRCs
        {
            get
            {
                if (_curRCs == null)
                {
                    _curRCs = new Dictionary<CameraId, HPointRC>();
                    foreach (var item in CommonInfo.MarkCamIdGroup)
                    {
                        if (TaskDic.TryGetValue(item, out var task) && task.Result.IsSuccess)
                        {
                            var op = task.Result;
                            if (op.IsSuccess)
                            {
                                var obj = op.Content.FirstOrDefault();
                                if (obj != null)
                                {
                                    _curRCs.Add(item, obj);
                                }
                            }
                        }
                    }
                }
                return _curRCs;
            }
            set
            {
                _curRCs = value;
            }
        }
        
        /// <summary>
        /// 产品Id
        /// </summary>
        public string Id { get; set; }                 
        /// <summary>
        /// 是否裂片
        /// </summary>
        public bool IsProductNG { get; set; }

        /// <summary>
        /// 偏移量
        /// </summary>
        public HPointXY Offset { get; set; }         
        /// <summary>
        /// 偏移量范围上限
        /// </summary>
        public static HPointXY OffsetTopLimit { get; set; } = new HPointXY(); 
        /// <summary>
        /// 偏移量范围下限
        /// </summary>
        public static HPointXY OffsetBottomLimit { get; set; } = new HPointXY();

        /// <summary>
        /// 相机触发台面Id
        /// </summary>
        public TableId? TriggerTable { get; set; }

        /// <summary>
        /// 流程处理字典
        /// </summary>
        public ConcurrentDictionary<CameraId, Task<OperateResult<List<HPointRC>>>> TaskDic { get; private set; }

        /// <summary>
        /// 任务数量（触发偏移计算）
        /// </summary>
        public int TaskCount { get; private set; } = 0;

        public ProcessDataHelper(int taskCount, string id)
        {
            Id = id;
            TriggerTable = null;
            TaskCount = taskCount;
            TaskDic = new ConcurrentDictionary<CameraId, Task<OperateResult<List<HPointRC>>>>();
            var moveParam = SqlSugarHelper.DB.Queryable<MoveParameter>().Single();
            if (moveParam != null)
            {
                OffsetBottomLimit.X = moveParam.PrintOffsetXBottomLimited;
                OffsetBottomLimit.Y = moveParam.PrintOffsetYBottomLimited;
                OffsetBottomLimit.R = moveParam.PrintOffsetTBottomLimited;
                OffsetTopLimit.X = moveParam.PrintOffsetXTopLimited;
                OffsetTopLimit.Y = moveParam.PrintOffsetYTopLimited;
                OffsetTopLimit.R = moveParam.PrintOffsetTTopLimited;
            }
        }

        public void Reset()
        {
            TaskDic.Clear();
            CurRCs = null;
            TriggerTable = null;
            IsProductNG = false;
        }

        public async Task SetNGAsync()
        {
            await _motion.SetLayoutNGAsync(TriggerTable.Value);
            await _motion.ResetCamTriggerAsync(TriggerTable.Value);
        }

        public async Task<bool> SetOffsetWithCheckAsync()
        {
            try
            {
                if (Offset.X > OffsetBottomLimit.X && Offset.X < OffsetTopLimit.X &&
                Offset.Y > OffsetBottomLimit.Y && Offset.Y < OffsetTopLimit.Y &&
                Offset.R > OffsetBottomLimit.R && Offset.R < OffsetTopLimit.R)
                {
                    //偏移写入PLC
                    await _motion.SetXYTWithOffset(TriggerTable.Value, Offset);
                    await _motion.ResetCamTriggerAsync(TriggerTable.Value);
                    return true;
                }
                else
                {
                    await SetNGAsync();
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
