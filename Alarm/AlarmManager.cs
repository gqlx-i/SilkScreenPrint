using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using Master.Core;
using Master.Core.Module;
using Microsoft.Extensions.Logging;
using System.Collections;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;

namespace IModule.FDLPT.Alarm
{
    public class AlarmManager : IAlarm
    {
        IPLCOperation _plc;

        /// <summary>
        /// 报警变化事件
        /// </summary>
        public event EventHandler<AlarmInfo> AlarmOccur;
        public event EventHandler<AlarmInfo> AlarmHandled;

        /// <summary>
        /// 所有报警数据
        /// </summary>
        Dictionary<uint, LabelData<bool>> Alarms { get; set; }

        public static ObservableCollection<AlarmInfo> CurAlarms { get; set; } = new ObservableCollection<AlarmInfo>();

        public AlarmManager(IPLCOperation plc)
        {
            _plc = plc;
            //初始化Alarms,容量大小
            Alarms = [];
            int i = 0;
            foreach (var item in PLCLabel.AlarmLabels)
            {
                i++;
                for (int j = 0; j < item.Value.Item1; j++)
                {
                    var key = (uint)(i * 1000 + j);
                    Alarms[key] = new LabelData<bool>(false);
                }
            }
            //解析报警信息
            ReadAlarmInfo();

            if (!CommonInfo.Demo)
            {
                //监控所有报警信息
                RefreshAllAlarm(new CancellationTokenSource().Token);
                //监控当前存在的报警
                RefreshCurAlarm(new CancellationTokenSource().Token);
            }
        }

        /// <summary>
        /// 解析报警信息
        /// </summary>
        public void ReadAlarmInfo()
        {
            string[] allLines = File.ReadAllLines(CommonInfo.AlarmInfoFile, Encoding.GetEncoding("GB2312"));
            foreach (var info in allLines)
            {
                var strs = info.Split(',');
                if (uint.TryParse(strs[0], out var id))
                {
                    Alarms[id].Label = strs[1];
                }
            }
        }
        /// <summary>
        /// 监控当前存在的报警
        /// </summary>
        /// <param name="token"></param>
        public async void RefreshCurAlarm(CancellationToken token)
        {
            Task refresh = Task.Factory.StartNew(async () =>
            {
                while (true)
                {
                    try
                    {
                        foreach (var item in Alarms)
                        {
                            //是否已经存在
                            var exist = CurAlarms.Any(obj => obj.ErrorCode == item.Key);
                            //两种情况不处理：报警发生但存在，报警消除但不存在
                            if (!(Alarms[item.Key].Data.Equals(true) ^ exist))
                            {
                                continue;
                            }
                            //报警发生且不存在
                            if (Alarms[item.Key].Data.Equals(true))
                            {
                                AlarmInfo alarm = new AlarmInfo();
                                alarm.ErrorCode = item.Key;
                                alarm.Info = item.Value.Label;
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
                                var alarm = CurAlarms.FirstOrDefault(obj => obj.ErrorCode == item.Key);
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
            }, token, TaskCreationOptions.LongRunning, TaskScheduler.Default);
            await refresh;
        }

        /// <summary>
        /// 监控所有报警信息
        /// </summary>
        public async void RefreshAllAlarm(CancellationToken token)
        {
            Task refresh = Task.Factory.StartNew(async () =>
            {
                while (true)
                {
                    //Debug.WriteLine("start:" + DateTime.Now.ToString("mm_ss_ffff"));
                    try
                    {
                        Dictionary<string, bool[]> alarms = new Dictionary<string, bool[]>();
                        foreach (var item in PLCLabel.AlarmLabels)
                        {
                            var op = CommonData.GetValue<bool[]>(item.Value.Item2);
                            if (op.IsSuccess)
                            {
                                alarms.Add(item.Key, op.Content);
                            }
                            else
                            {
                                continue;
                            }
                        }
                        alarms.ForEach((o) =>
                        {
                            try
                            {
                                UpdateAlarms(o.Key, o.Value);
                            }
                            catch (Exception ex)
                            {
                                LogManager.GetInstance().LogError($"更新报警失败{ex.Message}");
                            }
                        });
                    }
                    catch (Exception ex)
                    {
                        LogManager.GetInstance().LogError($"读取报警信息失败{ex.Message}");
                    }
                    //Debug.WriteLine("end:" + DateTime.Now.ToString("mm_ss_ffff"));
                    //刷新间隔
                    await Task.Delay(CommonInfo.RefreshInterval);
                }
            }, token, TaskCreationOptions.LongRunning, TaskScheduler.Default);
            await refresh;
         }

        public void UpdateAlarms(string part, bool[] bits)
        {
            if (bits == null)
            {
                return;
            }
            uint index = (uint)(PLCLabel.AlarmLabels.Keys.ToList().FindIndex(o => o == part) + 1);
            if (index > 0)
            {
                for (uint i = 0; i < bits.Length; i++)
                {
                    Alarms[index * 1000 + i].Data = bits[i];
                }
            }
        }

        public void ClearAlarm()
        {
            CurAlarms.Clear();
        }
    }
}
