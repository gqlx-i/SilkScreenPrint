using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using Master.Core.Module;
using OpenTK.Platform.Windows;
using System;
using System.Collections.Generic;
using System.Timers;
using Timer = System.Timers.Timer;

namespace IModule.FDLPT.PLC
{
    /// <summary>
    /// PLC数据监控
    /// </summary>
    /// <typeparam name="T">读取的数据类型</typeparam>
    public class PLCMonitor<T> : IDisposable
    {
        private readonly Timer _pollTimer;
        private readonly int _pollInterval;
        private T _plcValue;
        private string _addr;
        private int _id;
        private IPLCOperation _plc;

        public event EventHandler<T> ValueChanged;

        public PLCMonitor(string addr, int id, int pollInterval = 100)
        {
            _pollInterval = pollInterval;
            _pollTimer = new Timer(_pollInterval);
            _pollTimer.Elapsed += PollPLCValue;
            _addr = addr;
            _id = id;
            _plc = IPlatformService.Default.GetSingleton<IPLCOperation>();
        }

        public void Start()
        {
            _pollTimer.Start();
        }

        public void Stop()
        {
            _pollTimer.Stop();
        }

        private async void PollPLCValue(object sender, ElapsedEventArgs e)
        {
            try
            {
                var op = await _plc.ReadAsync<T>(_addr);
                if (op != null && op.IsSuccess)
                {
                    var newValue = op.Content;
                    if (newValue != null && !newValue.Equals(_plcValue))
                    {
                        _plcValue = newValue;
                        ValueChanged?.Invoke(this, _plcValue);
                    }
                }
                else
                {
                    LogManager.GetInstance().Log(ELogType.Error, "PLC值读取失败。地址{0}", _addr);
                }
            }
            catch (Exception ex)
            {
                // 记录错误日志
                Stop(); // 发生错误时停止轮询
            }
        }

        public void Dispose()
        {
            _pollTimer?.Dispose();
        }
    }

    public class PLCArrayMonitor<T> : IDisposable
    {
        private readonly Timer _pollTimer;
        private List<PLCDataInfo> _dataInfos;
        private int _id;
        private IPLCOperation _plc;

        public event EventHandler<Tuple<string, T>> ValueChanged;

        public PLCArrayMonitor(List<PLCDataInfo> infos, int id, int pollInterval = 100)
        {
            _pollTimer = new Timer(pollInterval);
            _pollTimer.Elapsed += PollPLCValue;
            _dataInfos = infos;
            _id = id;
            _plc = IPlatformService.Default.GetSingleton<IPLCOperation>();
        }

        public void Start()
        {
            _pollTimer.Start();
        }

        public void Stop()
        {
            _pollTimer.Stop();
        }

        private async void PollPLCValue(object sender, ElapsedEventArgs e)
        {
            try
            {
                foreach (var item in _dataInfos)
                {
                    var op = await _plc.ReadAsync<T>(item.ByteAddr);
                    if (op != null && op.IsSuccess)
                    {
                        var newValue = op.Content;
                        if (newValue != null)
                        {
                            ValueChanged?.Invoke(this, new Tuple<string, T>(item.Description, newValue));
                        }
                    }
                    else
                    {
                        LogManager.GetInstance().Log(ELogType.Error, "PLC值读取{0}失败。地址{1},长度{2}", item.Description, item.ByteAddr, item.Length);
                    }
                }
            }
            catch (Exception ex)
            {
                // 记录错误日志
                Stop(); // 发生错误时停止轮询
            }
        }

        public void Dispose()
        {
            _pollTimer?.Dispose();
        }
    }
}
