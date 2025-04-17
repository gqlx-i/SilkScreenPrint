using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using MasterSolutionWPF;
using Microsoft.Extensions.Logging;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;

namespace IModule.FDLPT.Alarm
{
    public class AlarmManager : IAlarm
    {
        private static readonly Lazy<AlarmManager> _instance = new Lazy<AlarmManager>(() => new AlarmManager());

        public static AlarmManager GetInstance() => _instance.Value;
        private AlarmManager()
        {
            //初始化Alarms,大小=报警标签数量 * 报警数据长度（位）
            Alarms = new BitArray(AlarmLabels.Count * CommonInfo.AlarmDataLength);
            if (!CommonInfo.Demo)
            {
                //监控所有报警信息
                RefreshAllAlarm(new CancellationTokenSource().Token);
                //监控当前存在的报警
                RefreshCurAlarm(new CancellationTokenSource().Token);
            }
        }
        /// <summary>
        /// 报警地址标签
        /// </summary>
        public List<string> AlarmLabels = GlobalService.PLC.GetPLCLabelByKey("ERROR_PLC");
        /// <summary>
        /// 报警变化事件
        /// </summary>
        public event EventHandler<AlarmInfo> AlarmOccur;
        public event EventHandler<AlarmInfo> AlarmHandled;

        /// <summary>
        /// 所有报警数据
        /// </summary>
        BitArray Alarms { get; set; }
        
        public static ObservableCollection<AlarmInfo> CurAlarms { get; set; } = new ObservableCollection<AlarmInfo>();
        /// <summary>
        /// 监控当前存在的报警
        /// </summary>
        /// <param name="token"></param>
        public async void RefreshCurAlarm(CancellationToken token)
        {
            Task refresh = Task.Run(async () =>
            {
                while (true)
                {
                    try
                    {
                        for (int i = 0; i < Alarms.Count; i++)
                        {
                            //是否已经存在
                            var exist = CurAlarms.Any(obj => obj.ErrorCode == i);
                            //两种情况不处理：报警发生但存在，报警消除但不存在
                            if (!(Alarms[i].Equals(true) ^ exist))
                            {
                                continue;
                            }
                            //报警发生且不存在
                            if (Alarms[i].Equals(true))
                            {
                                AlarmInfo alarm = new AlarmInfo();
                                alarm.ErrorCode = i;
                                alarm.Info = GetAlarmInfo(i);
                                alarm.StartTime = DateTime.Now;
                                App.Current.Dispatcher.Invoke(new Action(() =>
                                {
                                    CurAlarms.Add(alarm);
                                }));
                                AlarmOccur?.Invoke(this, alarm);
                            }
                            //报警消除
                            else
                            {
                                var alarm = CurAlarms.FirstOrDefault(obj => obj.ErrorCode == i);
                                if (alarm != null)
                                {
                                    alarm.EndTime = DateTime.Now;
                                    App.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        CurAlarms.Remove(alarm);
                                    }));
                                    //历史报警   记录到文本、数据库中
                                    await SqlSugarHelper.DB.Insertable(alarm).ExecuteCommandAsync();
                                    MasterUtils.Log.StandardizedLog.Logger.LogInformation("报警{0}清除,清除时间{1}", alarm.ErrorCode, alarm.EndTime);
                                    AlarmHandled?.Invoke(this, alarm);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MasterUtils.Log.StandardizedLog.Logger.LogError(ex.ToString());
                    }
                    await Task.Delay(CommonInfo.RefreshInterval);
                }
            });
            await refresh;
        }

        /// <summary>
        /// 监控所有报警信息
        /// </summary>
        public async void RefreshAllAlarm(CancellationToken token)
        {
            Task refresh = Task.Run(async () =>
            {
                while (true)
                {
                    try
                    {
                        for (int i = 0; i < AlarmLabels.Count * CommonInfo.AlarmDataLength;)
                        {
                            //读取报警信息
                            //var value = ((ModbusTcp)GlobalService.PLC).Read<ushort>(GetAlarmAddr(i), CommonInfo.AlarmDataLength).Content;
                            ////ushort[]转化位每一位报警
                            //for (int j = 0; j < CommonInfo.AlarmDataLength; j++)
                            //{
                            //    Alarms[i] = value == null ? false : value[j] != 0;
                            //    i++;
                            //}
                        }
                    }
                    catch (Exception ex)
                    {
                        MasterUtils.Log.StandardizedLog.Logger.LogError(ex.ToString());
                    }
                    //刷新间隔
                    await Task.Delay(CommonInfo.RefreshInterval);
                }
            });
            await refresh;
         }

        public void ClearAlarm()
        {
            //GlobalService.PLC.Write("100", true);
        }

        /// <summary>
        /// 获取报警描述
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public string GetAlarmInfo(int index)
        {
            //index / 数据长度 = 标签索引
            string alarmLabel = AlarmLabels[index/ CommonInfo.AlarmDataLength];
            //获取地址、描述、长度等信息
            PLCDataInfo dataInfo = GlobalService.PLC.PLCHashTable[alarmLabel];
            return dataInfo.Description;
        }

        /// <summary>
        /// 获取报警地址
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public string GetAlarmAddr(int index)
        {
            string alarmLabel = AlarmLabels[index / CommonInfo.AlarmDataLength];
            PLCDataInfo dataInfo = GlobalService.PLC.PLCHashTable[alarmLabel];
            return $"{dataInfo.ByteAddr}{dataInfo.BitAddr}";
        }
    }
}
