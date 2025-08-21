using IModule.FDLPT.Common;
using Master.Core;
using Master.ProtocolHub;
using Master.ProtocolHub.Reflection;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.PLC
{
    public class CommonData
    {
        private static readonly ConcurrentDictionary<string, object> comDataDic = new ConcurrentDictionary<string, object>();


        CIP _plc;
        public CommonData(IPLCOperation plc)
        {
            _plc = plc as CIP;
        }

        public static OperateResult<T> GetValue<T>(string address)
        {
            OperateResult<T> op = new OperateResult<T>();
            op.IsSuccess = true;
            try
            {
                if (comDataDic.TryGetValue(address, out var data))
                {
                    op.Content = (T)data;
                }
                else
                {
                    var flag = comDataDic.TryAdd(address, default);
                    if (!flag)
                    {
                        op.SetFailure($"未找到标签,标签添加失败{address}\n");
                        return op;
                    }
                    op.SetFailure("未找到标签,已加入到刷新队列中");
                    return op;
                }
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure($"获取参数失败{address}\n{ex.Message}");
                return op;
            }
        }

        public Task StartRefresh()
        {
            return Task.Run(async () =>
            {
                try
                {
                    string[] labels = comDataDic.Keys.ToArray();
                    if (labels.Length == 0)
                    {
                        return;
                    }
                    var op = await _plc.ReadMultiAsync(labels);
                    if (op.IsSuccess && op.Content != null)
                    {
                        foreach (DictionaryEntry item in op.Content)
                        {
                            string key = item.Key.ToString();
                            var value = item.Value;
                            if (value is JArray jarr)
                            {
                                // 如果你知道它是布尔数组
                                comDataDic[key] = jarr.ToObject<bool[]>();

                                // 如果可能是其它类型的数组，可以写成泛型方法
                                // comDataDic[key] = jarr.ToObject<object[]>();
                            }
                            else
                            {
                                comDataDic[key] = value;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {

                }
            });
        }

        //[Display(Description = "转台.转台状态")]
        //public static TurntableStatus TurntableStatus { get; private set; } = new TurntableStatus();

        //[Display(Description = "印刷.状态.印刷头")]
        //public static PositionStatus PositionStatus { get; private set; } = new PositionStatus();

        //public static ProcessData ProcessData { get; private set; }
        //public static ViewData ViewData { get; private set; }
        //public static AlarmData AlarmData { get; private set; }

        //public async Task<OperateResult> ReadCustomData(PropertyInfo property)
        //{
        //    OperateResult op = new OperateResult();
        //    op.IsSuccess = true;
        //    try
        //    {
        //        if (property.PropertyType == typeof(ProcessData))
        //        {
        //            var data = await _plc.ReadCustomDataAsync<ProcessData>();
        //            property.SetValue(this, data.Content);
        //        }
        //        else if (property.PropertyType == typeof(ViewData))
        //        {
        //            var data = await _plc.ReadCustomDataAsync<ViewData>();
        //            property.SetValue(this, data.Content);
        //        }
        //        else if (property.PropertyType == typeof(AlarmData))
        //        {
        //            var data = await _plc.ReadCustomDataAsync<AlarmData>();
        //            property.SetValue(this, data.Content);
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //    return op;
        //}

        //public async Task<OperateResult> ReadStructAsync(PropertyInfo property, string address)
        //{
        //    OperateResult op = new OperateResult();
        //    op.IsSuccess = true;
        //    try
        //    {
        //        string command = $"read {address}";

        //        using var client = new TcpClient("127.0.0.1", 9000);
        //        using var stream = client.GetStream();

        //        byte[] send = Encoding.UTF8.GetBytes(command);
        //        await stream.WriteAsync(send);

        //        byte[] buffer = new byte[1024];
        //        int len = await stream.ReadAsync(buffer, 0, buffer.Length);
        //        string result = Encoding.UTF8.GetString(buffer, 0, len);
        //        if (result.StartsWith("ERR"))
        //        {
        //            op.SetFailure(result);
        //            return op;
        //        }
        //        var bytes = result.FromJSON<byte[]>();
        //        var obj = property.GetValue(this);
        //        ((IDataTransfer)obj).ParseSource(bytes);
        //        return op;
        //    }
        //    catch (Exception ex)
        //    {
        //        op.SetFailure($"读取标签{address}失败\n{ex.Message}");
        //        return op;
        //    }
        //}
    }

    public class ProcessData : ICustomData
    {
        [HslDeviceAddress("纠偏.下发.预校异常", 4)]
        public bool[] flags { get; set; }


    }
    public class ViewData : ICustomData
    {
        [HslDeviceAddress("转台.台面状态[1].进片位置", 4)]
        public bool[] flags { get; set; }
    }
    public class AlarmData : ICustomData
    {
        [HslDeviceAddress("出片.报警.xBit", 64)]
        public bool[] flags1 { get; set; }
        [HslDeviceAddress("进片.报警.xBit", 64)]
        public bool[] flags2 { get; set; }
        [HslDeviceAddress("纠偏.报警.xBit", 32)]
        public bool[] flags3 { get; set; }
        [HslDeviceAddress("系统.报警.xBit", 64)]
        public bool[] flags4 { get; set; }
        [HslDeviceAddress("印刷.报警.xBit", 64)]
        public bool[] flags5 { get; set; }
        [HslDeviceAddress("转台.报警.xBit", 64)]
        public bool[] flags6 { get; set; }
    }

    public interface ICustomData
    {
        public string Note => "属性须实现HslDeviceAddress特性";
    }
}
