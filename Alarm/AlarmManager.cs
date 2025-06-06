using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using Master.Core.Module;
using Microsoft.Extensions.Logging;
using System.Collections;
using System.Collections.ObjectModel;
using System.Windows;

namespace IModule.FDLPT.Alarm
{
    public class AlarmManager : IAlarm
    {
        public AlarmManager()
        {
            AlarmLabel = IPlatformService.Default.GetSingleton<IPLC>().GetTagInfoByGroup("Alarm").FirstOrDefault();

            //初始化Alarms,大小=报警标签数量 * 报警数据长度（位）
            Alarms = new List<bool>();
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
        public PlcTag AlarmLabel;
        /// <summary>
        /// 报警变化事件
        /// </summary>
        public event EventHandler<AlarmInfo> AlarmOccur;
        public event EventHandler<AlarmInfo> AlarmHandled;

        /// <summary>
        /// 所有报警数据
        /// </summary>
        List<bool> Alarms { get; set; }
        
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
                                Application.Current.Dispatcher.Invoke(new Action(() =>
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
                                    Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        CurAlarms.Remove(alarm);
                                    }));
                                    //历史报警   记录到文本、数据库中
                                    await SqlSugarHelper.DB.Insertable(alarm).ExecuteCommandAsync();
                                    LogManager.GetInstance().Log(ELogType.Info, "报警{0}清除,清除时间{1}", alarm.ErrorCode, alarm.EndTime);
                                    AlarmHandled?.Invoke(this, alarm);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        LogManager.GetInstance().Log(ELogType.Error, ex.ToString());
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
                        //读取报警信息
                        var op = ((OPC)IPlatformService.Default.GetSingleton<IPLC>()).ReadArray<bool>(AlarmLabel?.TT);
                        //ushort[]转化位每一位报警
                        if (op.IsSuccess)
                        {
                            Alarms = op.Content.ToList();
                        }
                    }
                    catch (Exception ex)
                    {
                        LogManager.GetInstance().Log(ELogType.Error, ex.ToString());
                    }
                    //刷新间隔
                    await Task.Delay(CommonInfo.RefreshInterval);
                }
            });
            await refresh;
         }

        public void ClearAlarm()
        {
            var _plc = IPlatformService.Default.GetSingleton<IPLC>();
            var tag = _plc.GetTagInfoByGroup("Operation").FirstOrDefault();
            _plc.Write<double>(tag.Members[0].TT, 1);
        }

        /// <summary>
        /// 获取报警描述
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public string GetAlarmInfo(int index)
        {
            return AlarmLabel.Members[index].Description;
        }
    }
}
