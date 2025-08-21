using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using IModule.FDLPT.Log;
using System.Windows.Controls;
using System.ComponentModel;
using Master.Core.Extensions;
using Master.Core.Module;
using IModule.FDLPT.Common;
using Master.Core;
using System.Reactive.Linq;
using Opc.Ua;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Asn1.X509.Qualified;
using System.Runtime.CompilerServices;
using Master.ProtocolHub.Profinet.Siemens.S7PlusHelper;
using IModule.FDLPT.Model;
using Org.BouncyCastle.Utilities;

namespace IModule.FDLPT.PLC
{
    public class EIP : PLCBase
    {
        Task ReConnect = null;
        public int OperationId { get; private set; } = 0;
        public int VisionId { get; private set; } = 0;

        private int _priority = 1;
        /// <summary>
        /// 心跳检测订阅对象
        /// </summary>
        private IDisposable? HeartbeatSubscribe;
        Lazy<string> localIP { get; set; } = new Lazy<string>(() =>
        {
            return IPlatformService.Default.GetSingleton<GlobalService>().SystemConfig.LocalIP;
        });
        public override OperateResult ConnectClose()
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                HeartbeatSubscribe?.Dispose();
                CancellationTokenSource?.Dispose();
                EipCloseConnection(OperationId);
                EipCloseConnection(VisionId);
                EipStop();
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
            return op;
        }

        public OperateResult CreateProtocolStack()
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            if (!EipStartExt(localIP.Value, (uint)Port.Value))
            {
                op.SetFailure("EIP协议栈开启失败");
                return op;
            }
            LogManager.GetInstance().LogInfo("EIP协议栈开启成功");
            return op;
        }
        public OperateResult Connect()
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            ERROR_NO errorNo;
            int instanceId = 0;
            unsafe
            {
                errorNo = (ERROR_NO)EipOpenConnection(RemoteIPAddr.Value, (IntPtr)(&instanceId));
            }
            if (errorNo != ERROR_NO.SUCCESS)
            {
                op.SetFailure("失败!" + errorNo.GetDescription());
                return op;
            }
            if (OperationId != 0)
            {
                EipCloseConnection(OperationId);
            }
            OperationId = instanceId;
            LogManager.GetInstance().LogInfo("连接成功，分配界面操作id" + OperationId);
            instanceId = 0;
            unsafe
            {
                errorNo = (ERROR_NO)EipOpenConnection(RemoteIPAddr.Value, (IntPtr)(&instanceId));
            }
            if (errorNo != ERROR_NO.SUCCESS)
            {
                op.SetFailure("失败!" + errorNo.GetDescription());
                return op;
            }
            if (VisionId != 0)
            {
                EipCloseConnection(VisionId);
            }
            VisionId = instanceId;
            LogManager.GetInstance().LogInfo("连接成功，分配视觉操作id" + VisionId);
            IsConnected = true;
            ReConnect = null;
            IPlatformService.Default.SetMachineStatus(PLCName, MachineConnectStatus.Connecting);
            return op;
        }

        public override OperateResult ConnectServer()
        {
            return Task.Run(() =>
            {
                OperateResult op = new OperateResult();
                op.IsSuccess = true;
                var create = CreateProtocolStack();
                if (!create.IsSuccess)
                {
                    op.SetFailure(create.Message);
                    IPlatformService.Default.SetMachineStatus(PLCName, MachineConnectStatus.Disconnect);
                    return op;
                }
                var connect = Connect();
                if (!connect.IsSuccess)
                {
                    op.SetFailure(connect.Message);
                    IPlatformService.Default.SetMachineStatus(PLCName, MachineConnectStatus.Disconnect);
                    return op;
                }

                HeartbeatSubscribe = Observable.Interval(TimeSpan.FromSeconds(3)).Do(_ => CheckConnection()).Subscribe();
                return op;
            }).GetAwaiter().GetResult();
        }

        private void CheckConnection()
        {
            EtIPConnectionState state = (EtIPConnectionState)EipGetConnectionState(OperationId);
            if (state != EtIPConnectionState.ConnectionEstablished)
            {
                IsConnected = false;
                IPlatformService.Default.SetMachineStatus(PLCName, MachineConnectStatus.Disconnect);
                if (ReConnect == null)
                {
                    // 创建新的取消令牌源
                    CancellationTokenSource?.Dispose();
                    CancellationTokenSource = new CancellationTokenSource();
                    ReConnect = Task.Run(async () =>
                    {
                        while (!CancellationTokenSource.Token.IsCancellationRequested)
                        {
                            HeartbeatSubscribe?.Dispose();
                            var op = ConnectServer();
                            if (!op.IsSuccess)
                            {
                                LogManager.GetInstance().LogError(op.Message);
                                await Task.Delay(1000);
                                continue;
                            }
                            break;
                        }
                    });
                }
            }
            else
            {
                IsConnected = true;
                IPlatformService.Default.SetMachineStatus(PLCName, MachineConnectStatus.Connecting);
            }

        }
        /// <summary>
        /// 读取数据
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="tagName">标签名</param>
        /// <param name="_priority">优先级(0:优先,1次之。默认为1)</param>
        /// <returns></returns>
        public override OperateResult<T> Read<T>(string tagName)
        {

            OperateResult<T> op = new OperateResult<T>();
            op.IsSuccess = true;
            int id = _priority == 0 ? VisionId : OperationId;
            try
            {
                // 获取数据类型
                TAG_TYPE tagType = GetType<T>();
                bool isString = tagType == TAG_TYPE.TAG_TYPE_STRING;
                // 分配内存
                int dataSize = isString ? 20 : Unsafe.SizeOf<T>();
                byte[] dest = new byte[dataSize];
                int result;

                unsafe
                {
                    // 读取标签
                    result = EipReadTag(id, tagName, (IntPtr)(&tagType), dest, dataSize);
                }

                if (result >= 0)
                {
                    if (isString)
                    {
                        op.Content = (T)(object)Encoding.ASCII.GetString(dest);
                    }
                    else
                    {
                        // 转换数据
                        GCHandle handle = GCHandle.Alloc(dest, GCHandleType.Pinned);
                        try
                        {
                            op.Content = (T)Marshal.PtrToStructure(handle.AddrOfPinnedObject(), typeof(T));
                        }
                        catch (Exception ex)
                        {
                            op.SetFailure(ex.Message);
                        }
                        finally
                        {
                            handle.Free();
                        }
                    }
                    return op;
                }
                else
                {
                    op.SetFailure("读取标签失败\n" + ((ERROR_NO)result).GetDescription());
                    return op;
                }
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
        }
        /// <summary>
        /// 读取数组数据
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="tagName">标签名</param>
        /// <param name="elementCount">数组长度</param>
        /// <param name="_priority">优先级(0:优先,1次之。默认为1)</param>
        /// <returns>数组数据T[elementCount]</returns>
        public OperateResult<T[]> ReadArray<T>(string tagName, ushort elementCount) where T : struct
        {
            OperateResult<T[]> op = new OperateResult<T[]>();
            op.IsSuccess = true;
            int id = _priority == 0 ? VisionId : OperationId;
            try
            {
                // 获取数据类型
                TAG_TYPE tagType = GetType<T>();
                // 分配内存
                int dataSize = Unsafe.SizeOf<T>() * elementCount;
                byte[] dest = new byte[dataSize];
                int result;
                op.Content = new T[elementCount];

                unsafe
                {
                    // 读取标签
                    result = EipReadTag(id, tagName, (IntPtr)(&tagType), dest, dataSize, elementCount, 0);
                }

                if (result >= 0)
                {
                    // 转换数据
                    T[] array = new T[elementCount];
                    MemoryMarshal.Cast<byte, T>(dest).CopyTo(array);
                    op.Content = array;
                    return op;
                }
                else
                {
                    op.SetFailure("读取标签失败\n" + ((ERROR_NO)result).GetDescription());
                    return op;
                }
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
        }
        /// <summary>
        /// 读取字符串数据
        /// </summary>
        /// <param name="tagName">标签名</param>
        /// <param name="maxLength">字符串长度</param>
        /// <param name="codingName">编码方式</param>
        /// <param name="_priority">优先级(0:优先,1次之。默认为1)</param>
        /// <returns></returns>
        public OperateResult<string> ReadString(string tagName, int maxLength = 20)
        {
            OperateResult<string> op = new OperateResult<string>();
            op.IsSuccess = true;
            int id = _priority == 0 ? VisionId : OperationId;
            try
            {
                // 获取数据类型
                TAG_TYPE tagType = GetType<string>();
                // 分配内存
                int dataSize = maxLength;
                byte[] dest = new byte[dataSize];
                int result;

                unsafe
                {
                    // 读取标签
                    result = EipReadTag(id, tagName, (IntPtr)(&tagType), dest, dataSize);
                }

                if (result >= 0)
                {
                    // 转换数据
                    op.Content = Encoding.GetEncoding(Encoding.ASCII.ToString()).GetString(dest);
                    return op;
                }
                else
                {
                    op.SetFailure("读取标签失败\n" + ((ERROR_NO)result).GetDescription());
                    return op;
                }
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
        }
        /// <summary>
        /// 读取字符串数据
        /// </summary>
        /// <param name="tagName">标签名</param>
        /// <param name="elementCount">数组长度</param>
        /// <param name="maxLength">单个字符串长度</param>
        /// <param name="codingName">编码方式</param>
        /// <param name="_priority">优先级(0:优先,1次之。默认为1)</param>
        /// <returns>数组数据string[elementCount]</returns>
        public OperateResult<string[]> ReadStringArray(string tagName, ushort elementCount, int maxLength = 20)
        {
            OperateResult<string[]> op = new OperateResult<string[]>();
            op.IsSuccess = true;
            int id = _priority == 0 ? VisionId : OperationId;
            try
            {
                // 获取数据类型
                TAG_TYPE tagType = GetType<string>();
                // 分配内存
                int dataSize = maxLength;
                op.Content = new string[elementCount];
                for (uint i = 0; i < elementCount; i++)
                {
                    byte[] dest = new byte[dataSize];
                    int result;
                    unsafe
                    {
                        // 读取标签
                        result = EipReadTag(id, tagName, (IntPtr)(&tagType), dest, dataSize, nPos:i);
                    }
                    if (result >= 0)
                    {
                        // 转换数据
                        op.Content[i] = Encoding.GetEncoding(Encoding.ASCII.ToString()).GetString(dest);
                    }
                    else
                    {
                        op.SetFailure("读取标签失败\n" + ((ERROR_NO)result).GetDescription());
                        return op;
                    }
                }
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
        }

        /// <summary>
        /// 读取数据
        /// </summary>
        /// <param name="tagName">标签名</param>
        /// <param name="_priority">优先级(0:优先,1次之。默认为1)</param>
        /// <returns></returns>
        public OperateResult<List<LabelDataBase>> ReadStruct(string tagName, int _priority = 1)
        {
            OperateResult<List<LabelDataBase>> op = new OperateResult<List<LabelDataBase>>();
            op.IsSuccess = true;
            int id = _priority == 0 ? VisionId : OperationId;
            try
            {
                tagTagReadDataBase[] dataBases = new tagTagReadDataBase[1];
                dataBases[0].pName = tagName;
                dataBases[0].nElementCount = 1;
                tagTagRetValue[] retVal = new tagTagRetValue[1];

                ERROR_NO result;

                unsafe
                {
                    // 读取标签
                    result = EipReadTagExt2(id, dataBases, ref retVal[0]);
                }
                //op.Content = new List<LabelDataBase>();
                //op.Content.Add(new LabelData<int>(1));
                //op.Content.Add(new LabelData<bool>(true));
                //op.Content.Add(new LabelData<float>(1f));
                //op.Content.Add(new LabelData<double[]>(new double[] { 1,2,3,4,5 }));
                //return op;

                if (result == ERROR_NO.SUCCESS)
                {
                    op.Content = new List<LabelDataBase>();
                    int length = retVal[0].nDataLength;
                    byte[] bytes = new byte[length];
                    Marshal.Copy(retVal[0].pData, bytes, 0, length);
                    foreach(var item in PLCHashTable)
                    {
                        foreach (var tag in item.Value)
                        {
                            if (tag.Tag == tagName)
                            {
                                SplitStructData(ref op, tag.Members, bytes);
                            }
                        }
                    }
                    return op;
                }
                else
                {
                    op.SetFailure("读取标签失败\n" + ((ERROR_NO)result).GetDescription());
                    return op;
                }
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
        }

        public void SplitStructData(ref OperateResult<List<LabelDataBase>> op, List<PlcTag> members, byte[] bytes)
        {
            int i = -1;
            foreach (var item in members)
            {
                i += 1;

                if (item.ElemenCount > 1)
                {
                    if (item.DataType == PlcDataType.Bool)
                    {
                        List<bool> list = new List<bool>();
                        for (int j = 0; j < item.ElemenCount; j++)
                        {
                            list.Add(BitConverter.ToBoolean(bytes, item.Offset + j * item.BitLength));
                        }
                        op.Content.Add(new LabelData<bool[]>(item.Tag, list.ToArray()));
                    }
                    else if (item.DataType == PlcDataType.Short)
                    {
                        List<short> list = new List<short>();
                        for (int j = 0; j < item.ElemenCount; j++)
                        {
                            list.Add(BitConverter.ToInt16(bytes, item.Offset + j * item.BitLength));
                        }
                        op.Content.Add(new LabelData<short[]>(item.Tag, list.ToArray()));
                    }
                    else if (item.DataType == PlcDataType.Int)
                    {
                        List<int> list = new List<int>();
                        for (int j = 0; j < item.ElemenCount; j++)
                        {
                            list.Add(BitConverter.ToInt32(bytes, item.Offset + j * item.BitLength));
                        }
                        op.Content.Add(new LabelData<int[]>(item.Tag, list.ToArray()));
                    }
                    else if (item.DataType == PlcDataType.Float)
                    {
                        List<float> list = new List<float>();
                        for (int j = 0; j < item.ElemenCount; j++)
                        {
                            list.Add(BitConverter.ToSingle(bytes, item.Offset + j * item.BitLength));
                        }
                        op.Content.Add(new LabelData<float[]>(item.Tag, list.ToArray()));
                    }
                    else if (item.DataType == PlcDataType.Double)
                    {
                        List<double> list = new List<double>();
                        for (int j = 0; j < item.ElemenCount; j++)
                        {
                            list.Add(BitConverter.ToDouble(bytes, item.Offset + j * item.BitLength));
                        }
                        op.Content.Add(new LabelData<double[]>(item.Tag, list.ToArray()));
                    }
                    else if (item.DataType == PlcDataType.Long)
                    {
                        List<long> list = new List<long>();
                        for (int j = 0; j < item.ElemenCount; j++)
                        {
                            list.Add(BitConverter.ToInt64(bytes, item.Offset + j * item.BitLength));
                        }
                        op.Content.Add(new LabelData<long[]>(item.Tag, list.ToArray()));
                    }
                    else if (item.DataType == PlcDataType.String)
                    {
                        throw new ArgumentException("Unsupported type");
                    }
                    else if (item.DataType == PlcDataType.Struct)
                    {
                        throw new ArgumentException("Unsupported type");
                    }
                }
                else
                {
                    if (item.DataType == PlcDataType.Bool)
                    {
                        op.Content.Add(new LabelData<bool>(item.Tag, BitConverter.ToBoolean(bytes, item.Offset)));
                    }
                    else if (item.DataType == PlcDataType.Short)
                    {
                        op.Content.Add(new LabelData<short>(item.Tag, BitConverter.ToInt16(bytes, item.Offset)));
                    }
                    else if (item.DataType == PlcDataType.Int)
                    {
                        op.Content.Add(new LabelData<int>(item.Tag, BitConverter.ToInt32(bytes, item.Offset)));
                    }
                    else if (item.DataType == PlcDataType.Float)
                    {
                        op.Content.Add(new LabelData<float>(item.Tag, BitConverter.ToSingle(bytes, item.Offset)));
                    }
                    else if (item.DataType == PlcDataType.Double)
                    {
                        op.Content.Add(new LabelData<double>(item.Tag, BitConverter.ToDouble(bytes, item.Offset)));
                    }
                    else if (item.DataType == PlcDataType.Long)
                    {
                        op.Content.Add(new LabelData<long>(item.Tag, BitConverter.ToInt64(bytes, item.Offset)));
                    }
                    else if (item.DataType == PlcDataType.String)
                    {
                        throw new ArgumentException("Unsupported type");
                    }
                    else if (item.DataType == PlcDataType.Struct)
                    {
                        throw new ArgumentException("Unsupported type");
                    }
                }
            }
        }

        /// <summary>
        /// 写数据到PLC
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="tagName">标签名</param>
        /// <param name="value">数据</param>
        /// <param name="_priority">优先级(0:优先,1次之。默认为1)</param>
        /// <returns>返回写入结果</returns>
        public override OperateResult Write<T>(string tagName, T value)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            int id = _priority == 0 ? VisionId : OperationId;
            try
            {
                // 获取数据类型
                TAG_TYPE tagType = GetType<T>();
                bool isString = tagType == TAG_TYPE.TAG_TYPE_STRING;
                var d = GetBytes(value);
                byte[] source = d;
                int dataLength = d.Length;
                ERROR_NO errorNo = (ERROR_NO)EipWriteTag(id, tagName, (int)tagType, source, dataLength);
               // ResetTagInfo();
                op.IsSuccess = errorNo == ERROR_NO.SUCCESS;
                op.Message = errorNo.GetDescription();
                return op;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"写入标签失败: {ex.Message}");
                op.SetFailure(ex.Message);
                return op;
            }
        }

        /// <summary>
        /// 写数组类型
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="tagName">标签名</param>
        /// <param name="arr">数组</param>
        /// <param name="_priority">优先级(0:优先,1次之。默认为1)</param>
        /// <returns>返回写入结果</returns>
        public OperateResult WriteArray<T>(string tagName, T[] arr) where T : struct
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            int id = _priority == 0 ? VisionId : OperationId;
            try
            {
                ushort elementCount = (ushort)arr.Length;
                // 获取数据类型
                TAG_TYPE tagType = GetType<T>();
                var d = MemoryMarshal.Cast<T, byte>(arr).ToArray();
                byte[] source = d;
                //获取元素字节大小
                int dataLength = Unsafe.SizeOf<T>() * elementCount;
                ERROR_NO errorNo = (ERROR_NO)EipWriteTag(id, tagName, (int)tagType, source, dataLength, elementCount, 0);
                op.IsSuccess = errorNo == ERROR_NO.SUCCESS;
                op.Message = errorNo.GetDescription();
                return op;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"写入标签失败: {ex.Message}");
                op.SetFailure(ex.Message);
                return op;
            }
        }
        /// <summary>
        /// 写字符串数据
        /// </summary>
        /// <param name="tagName">标签名</param>
        /// <param name="value">数据</param>
        /// <param name="valueLength">字符串长度</param>
        /// <param name="codingName">编码方式</param>
        /// <param name="_priority">优先级(0:优先,1次之。默认为1)</param>
        /// <returns>返回写入结果</returns>
        public OperateResult WriteString(string tagName, string value, int? valueLength = null)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            int id = _priority == 0 ? VisionId : OperationId;
            if (!CheckLength(value, valueLength))
            {
                op.SetFailure("字符串长度超出");
                return op;
            }
            try
            {
                // 获取数据类型
                TAG_TYPE tagType = GetType<string>();
                var d = Encoding.GetEncoding(Encoding.ASCII.ToString()).GetBytes(value);
                byte[] source = d;
                int dataLength = d.Length;
                ERROR_NO errorNo = (ERROR_NO)EipWriteTag(id, tagName, (int)tagType, source, dataLength);
                op.IsSuccess = errorNo == ERROR_NO.SUCCESS;
                op.Message = errorNo.GetDescription();
                return op;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"写入标签失败: {ex.Message}");
                op.SetFailure(ex.Message);
                return op;
            }
        }
        /// <summary>
        /// 写字符串数组数据
        /// </summary>
        /// <param name="tagName">标签名</param>
        /// <param name="value">数组</param>
        /// <param name="valueLength"></param>
        /// <param name="codingName"></param>
        /// <param name="_priority">优先级(0:优先,1次之。默认为1)</param>
        /// <returns>返回写入结果</returns>
        public OperateResult WriteStringArray(string tagName, string[] value, int? valueLength = null)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            int id = _priority == 0 ? VisionId : OperationId;
            try
            {
                ushort elementCount = (ushort)value.Length;
                // 获取数据类型
                TAG_TYPE tagType = GetType<string>();
                for (uint i = 0; i < elementCount; i++)
                {
                    if (!CheckLength(value[i], valueLength))
                    {
                        op.SetFailure("字符串长度超出");
                        return op;
                    }
                    var d = Encoding.GetEncoding(Encoding.ASCII.ToString()).GetBytes(value[i]);
                    byte[] source = d;
                    int dataLength = value[i].Length;
                    ERROR_NO errorNo = (ERROR_NO)EipWriteTag(id, tagName, (int)tagType, source, dataLength, nPos:i);
                    if (errorNo != ERROR_NO.SUCCESS)
                    {
                        op.SetFailure(errorNo.GetDescription());
                    }
                }
                return op;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"写入标签失败: {ex.Message}");
                op.SetFailure(ex.Message);
                return op;
            }
        }

        /// <summary>
        /// 检查字符串长度是否符合要求
        /// </summary>
        /// <param name="value">字符串数据</param>
        /// <param name="length">规定长度</param>
        /// <returns>是否符合</returns>
        private bool CheckLength(string value, int? length)
        {
            //为空时表示非固定长度字符串
            if (length == null)
            {
                return true;
            }
            return value.Length <= length;
        }

        /// <summary>
        /// 获取PLC数据类型
        /// </summary>
        /// <typeparam name="T">C#数据类型</typeparam>
        /// <returns>PLC数据类型</returns>
        /// <exception cref="ArgumentException">不支持该类型</exception>
        private TAG_TYPE GetType<T>()
        {
            if (typeof(T) == typeof(bool)) return TAG_TYPE.TAG_TYPE_BOOL;
            if (typeof(T) == typeof(sbyte)) return TAG_TYPE.TAG_TYPE_SINT;
            if (typeof(T) == typeof(short)) return TAG_TYPE.TAG_TYPE_INT;
            if (typeof(T) == typeof(int)) return TAG_TYPE.TAG_TYPE_DINT;
            if (typeof(T) == typeof(long)) return TAG_TYPE.TAG_TYPE_LINT;
            if (typeof(T) == typeof(byte)) return TAG_TYPE.TAG_TYPE_USINT;
            if (typeof(T) == typeof(ushort)) return TAG_TYPE.TAG_TYPE_UINT;
            if (typeof(T) == typeof(uint)) return TAG_TYPE.TAG_TYPE_UDINT;
            if (typeof(T) == typeof(ulong)) return TAG_TYPE.TAG_TYPE_ULINT;
            if (typeof(T) == typeof(float)) return TAG_TYPE.TAG_TYPE_REAL;
            if (typeof(T) == typeof(double)) return TAG_TYPE.TAG_TYPE_LREAL;
            if (typeof(T) == typeof(string)) return TAG_TYPE.TAG_TYPE_STRING;

            throw new ArgumentException("Unsupported type");
        }

        /// <summary>
        /// 获取PLC数据类型
        /// </summary>
        /// <typeparam name="T">C#数据类型</typeparam>
        /// <returns>PLC数据类型</returns>
        /// <exception cref="ArgumentException">不支持该类型</exception>
        private TAG_TYPE GetType(PlcDataType type)
        {
            if (type == PlcDataType.Bool) return TAG_TYPE.TAG_TYPE_BOOL;
            if (type == PlcDataType.Short) return TAG_TYPE.TAG_TYPE_INT;
            if (type == PlcDataType.Int) return TAG_TYPE.TAG_TYPE_DINT;
            if (type == PlcDataType.Long) return TAG_TYPE.TAG_TYPE_LINT;
            if (type == PlcDataType.Float) return TAG_TYPE.TAG_TYPE_REAL;
            if (type == PlcDataType.Double) return TAG_TYPE.TAG_TYPE_LREAL;
            if (type == PlcDataType.String) return TAG_TYPE.TAG_TYPE_STRING;
            if (type == PlcDataType.Struct) return TAG_TYPE.TAG_TYPE_STRUCT;

            throw new ArgumentException("Unsupported type");
        }

        /// <summary>
        /// 获取数据字节
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="value">数据</param>
        /// <returns>数据字节数组</returns>
        /// <exception cref="ArgumentException">不支持该类型</exception>
        public byte[] GetBytes<T>(T value)
        {
            if (typeof(T) == typeof(bool)) return BitConverter.GetBytes((bool)(object)value);
            if (typeof(T) == typeof(short)) return BitConverter.GetBytes((short)(object)value);
            if (typeof(T) == typeof(int)) return BitConverter.GetBytes((int)(object)value);
            if (typeof(T) == typeof(long)) return BitConverter.GetBytes((long)(object)value);
            //if (typeof(T) == typeof(ushort)) return BitConverter.GetBytes((ushort)(object)value);
            //if (typeof(T) == typeof(uint)) return BitConverter.GetBytes((uint)(object)value);
            //if (typeof(T) == typeof(ulong)) return BitConverter.GetBytes((ulong)(object)value);
            if (typeof(T) == typeof(float)) return BitConverter.GetBytes((float)(object)value);
            if (typeof(T) == typeof(double)) return BitConverter.GetBytes((double)(object)value);
            if (typeof(T) == typeof(string)) return Encoding.ASCII.GetBytes((string)(object)value); ;

            throw new ArgumentException("Unsupported type");
        }

        public override Task<OperateResult<T>> ReadAsync<T>(string address)
        {
            return Task.Run(() => Read<T>(address));
        }

        public override Task<OperateResult> WriteAsync<T>(string address, T value)
        {
            return Task.Run(() => Write<T>(address, value));
        }

        //多个标签一块读取测试
        public void readtest()
        {
            List<tagTagReadData> data = new List<tagTagReadData>();
            data.Add(new tagTagReadData()
            {
                pName = "application__GVL10__a",
                nElementCount= 1,
            });
            data.Add(new tagTagReadData()
            {
                pName = "application__GVL10__b",
                nElementCount = 1,
            });
            data.Add(new tagTagReadData()
            {
                pName = "application__GVL10__c",
                nElementCount = 1,
            });
            tagTagRetValue[] retValue = new tagTagRetValue[data.Count];
            EipReadTagList(OperationId, data.Count, data.ToArray(), ref retValue[0]);
            foreach (var item in retValue)
            {
                GCHandle handle = GCHandle.Alloc(item.pData, GCHandleType.Pinned);
                try
                {
                    var x = Marshal.PtrToStructure(handle.AddrOfPinnedObject(), typeof(float));
                }
                catch (Exception ex)
                {
                }
                finally
                {
                    handle.Free();
                }
            }
            DeleteTagListStru(ref retValue[0], data.Count);
        }

        public enum ERROR_NO : int
        {
            [Description("协议栈未开启")]
            ERR_EIP_STOPED = -2,
            [Description("其他错误")]
            OTHER_ERROR = -1,
            SUCCESS = 0,
            [Description("连接的实例ID与已有的ID重复或超过最大值")]
            ERRI_INVALID_CONNECTION_INSTANCE_SPECIFIED = 1,
            [Description("连接的网络路径格式错误，无法检测出来目标IP离线等错误")]
            ERRI_CONN_CONFIG_FAILED_INVALID_NETWORK_PATH,
            [Description("达到最大连接数量")]
            ERRI_CONNECTION_COUNT_LIMIT_REACHED,
            [Description("内存溢出，缓冲区已满")]
            ERRI_OUT_OF_MEMORY,
            [Description("连接的网络地址无效")]
            ERRR_CONN_CONFIG_FAILED_INVALID_NETWORK_PATH, 
            [Description("连接无响应")]
            ERRR_CONN_CONFIG_FAILED_NO_RESPONSE, 
            [Description("连接响应错误")]
            ERRR_CONN_CONFIG_FAILED_ERROR_RESPONSE,

            [Description("目标标签不存在")]
            ERRR_INVALID_DESTINATION,  
            [Description("标签名超过255字节")]
            ERRR_TAGNAME_TOO_LONG,  
            [Description("请求数据超限")]
            ERRR_REQUEST_DATA_TOO_LARGE,  
            [Description("活动连接响应超时，请检查目标IP是否离线")]
            ERRR_CONN_CONNECTION_TIMED_OUT, 
            [Description("标签名解析错误")]
            ERRR_TAGNAME_CONVERT_FAILED, 
            [Description("数据长度与标签实际长度不一致")]
            ERRR_WRITE_DATASIZE_UNCONSISTENT, 
            [Description("扫描标签信息失败")]
            ERRR_SCAN_ERROR, 
        };
        public enum TAG_TYPE : int
        {
            TAG_TYPE_UNDEFINE = -1,
            TAG_TYPE_BOOL = 0xC1, //新增
            TAG_TYPE_SINT = 0xC2,
            TAG_TYPE_INT = 0xC3,
            TAG_TYPE_DINT = 0xC4,
            TAG_TYPE_LINT = 0xC5,
            TAG_TYPE_USINT = 0xC6,
            TAG_TYPE_UINT = 0xC7,
            TAG_TYPE_UDINT = 0xC8,
            TAG_TYPE_ULINT = 0xC9,
            TAG_TYPE_REAL = 0xCA,
            TAG_TYPE_LREAL = 0xCB,
            TAG_TYPE_STRING = 0xD0, //新增
            TAG_TYPE_BYTE = 0xD1,
            TAG_TYPE_WORD = 0xD2,
            TAG_TYPE_DWORD = 0xD3,
            TAG_TYPE_LWORD = 0xD4,
            TAG_TYPE_STRUCT = 0xA2,  //新增
            TAG_TYPE_ARRAY = 0xA3
        };

        enum EtIPConnectionState : int
        {
            ConnectionNonExistent = 0x0,    //该实例未有连接
            ConnectionConfiguring = 0x1,    //连接正在打开过程中
            ConnectionEstablished = 0x3,    //连接已成功建立并在活动中
            ConnectionTimedOut = 0x4,       //连接超时
            ConnectionClosing = 0x6         //连接正在关闭中
        };

        public const uint INVALID_MEMBER = 0xffffffff; //Member is not valid flag should be used when no member should be specified in the UCMM

        public struct tagTagReadData
        {
            public string pName;
            public int nElementCount;
            public int nArrayPos;
        };
        public struct tagTagReadDataBase
        {
            public string pName;
            public int nElementCount;
        };

        public struct tagTagRetValue
        {
            public IntPtr pData;
            public TAG_TYPE pType;
            public int nDataLength;

            //tagTagRetValue()
            //{
            //    pData = NULL;
            //    pType = TAG_TYPE_UNDEFINE;
            //    nDataLength = 0;
            //}

            //~tagTagRetValue()
            //{
            //    if (pData)
            //    {
            //        delete pData;
            //        pData = NULL;
            //    }
            //}
        };

        [StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
        public struct tagTagWriteData
        {
            public string pName;
            public IntPtr pData;
            public TAG_TYPE pType;
            public int nArrayPos;
            public int nDataLength;
            public int nElementCount;
        };
        public struct tagTagWriteDataBase
        {
            public string pName;
            public IntPtr pData;
            public TAG_TYPE pType;
            public int nDataLength;
            public int nElementCount;
        };

        [DllImport("EipTagSimple.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern void EipStart();
        [DllImport("EipTagSimple.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern void EipStop();
        [DllImport("EipTagSimple.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern int EipOpenConnection(string ipAddress, IntPtr instanceID);
        [DllImport("EipTagSimple.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern int EipCloseConnection(int nID);
        [DllImport("EipTagSimple.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern int EipReadTag(int instanceID, string tagName, IntPtr type, byte[] dest, int dataLength, ushort elementCount = 1, uint nPos = INVALID_MEMBER);
        [DllImport("EipTagSimple.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern int EipWriteTag(int instanceID, string tagName, int type, byte[] source, int dataLength, ushort elementCount = 1, uint nPos = INVALID_MEMBER/*, uint strLen = 0*/);
        [DllImport("EipTagSimple.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern int EipGetConnectionState(int nID);
        [DllImport("EipTagSimple.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool EipStartExt(string ipAddress, uint nPort = 0);
        [DllImport("EipTagSimple.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern int EipReadTagList(int instanceID, int nNumOfTags, tagTagReadData[] pTagList, ref tagTagRetValue pdest);
        [DllImport("EipTagSimple.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern ERROR_NO EipWriteTagList(int instanceID, int nNumOfTags, tagTagWriteData[] pTagWritenData);
        [DllImport("EipTagSimple.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool DeleteTagListStru(ref tagTagRetValue pRetValue, int nNumOfTags);




        [DllImport("EipTagSimple.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern int EipReadTagExt(int instanceID, string tagName, IntPtr type, byte[] dest, int dataLength, ushort elementCount = 1);
        [DllImport("EipTagSimple.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern int EipWriteTagExt(int instanceID, string tagName, int type, byte[] source, int dataLength, ushort elementCount = 1);
        [DllImport("EipTagSimple.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern int EipReadTagListExt(int instanceID, int nNumOfTags, tagTagReadDataBase[] pTagList, ref tagTagRetValue pdest, bool bScan = false);
        [DllImport("EipTagSimple.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern ERROR_NO EipWriteTagListExt(int instanceID, int nNumOfTags, tagTagWriteDataBase[] pTagWritenData, bool bScan = false);

        [DllImport("EipTagSimple.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern ERROR_NO EipReadTagExt2(int iInstanceID, tagTagReadDataBase[] pTagList, ref tagTagRetValue pDest);
        [DllImport("EipTagSimple.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern ERROR_NO EipWriteTagExt2(int iInstanceID, tagTagWriteDataBase[] pTagWritenData);
        [DllImport("EipTagSimple.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern void ResetTagInfo();

        [DllImport("EipTagSimple.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern ERROR_NO EipReadTagRaw(int iInstanceID, tagTagReadDataBase[] pTagList, ref tagTagRetValue pDest);
        [DllImport("EipTagSimple.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern ERROR_NO EipWriteTagRaw(int iInstanceID, tagTagWriteDataBase[] pTagWritenData);
        [DllImport("EipTagSimple.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern int EipReadTagListRaw(int instanceID, int nNumOfTags, tagTagReadDataBase[] pTagList, ref tagTagRetValue pdest);
        [DllImport("EipTagSimple.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern ERROR_NO EipWriteTagListRaw(int instanceID, int nNumOfTags, tagTagWriteDataBase[] pTagWritenData);

        public override OperateResult<T[]> ReadArray<T>(string address, ushort length)
        {
            throw new NotImplementedException();
        }

        public override Task<OperateResult<T[]>> ReadArrayAsync<T>(string address, ushort length)
        {
            throw new NotImplementedException();
        }

        public override OperateResult WriteArray<T>(string address, T[] value)
        {
            throw new NotImplementedException();
        }

        public override Task<OperateResult> WriteArrayAsync<T>(string address, T[] value)
        {
            throw new NotImplementedException();
        }
    }
}
