using IModule.FDLPT.Alarm;
using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using MasterConnect;
using MasterConnect.ModBus;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net;
using System.Reactive.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace IModule.FDLPT.PLC
{
    /// <summary>
    /// Modbus_TCP PLC通信实现类
    /// </summary>
    public class ModbusTcp : PLCBase
    {
        /// <summary>
        /// Modbus TCP通信对象
        /// </summary>
        private ModbusTcpNet modbusTcpNet = new ModbusTcpNet();

        /// <summary>
        /// 心跳检测订阅对象
        /// </summary>
        private IDisposable? HeartbeatSubscribe;

        /// <summary>
        /// 设备状态
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// 心跳地址
        /// </summary>
        public string HeartBeat { get; set; } = "101";

        /// <summary>
        /// 初始化ModbusTcp实例
        /// </summary>
        public ModbusTcp()
        {
            // 配置Modbus通信参数
            modbusTcpNet.IpAddress = IPAddr;
            modbusTcpNet.Port = Port;
            modbusTcpNet.Station = 1;
            modbusTcpNet.AddressStartWithZero = true;
            modbusTcpNet.IsCheckMessageId = true;
            modbusTcpNet.IsStringReverse = false;
            modbusTcpNet.DataFormat = MasterConnect.Core.DataFormat.CDAB;
        }

        /// <summary>
        /// 连接到Modbus TCP服务器
        /// </summary>
        /// <returns>连接结果</returns>
        public async override Task<OperateResult> ConnectServer()
        {
            OperateResult op = modbusTcpNet.ConnectServer();
            if (op.IsSuccess)
            {
                modbusTcpNet.MachineStatus = true;
                OnConnectStatusChanged(MachineConnectStatus.Connecting);
            }
            else
            {
                modbusTcpNet.MachineStatus = false;
                OnConnectStatusChanged( MachineConnectStatus.Disconnect);
            }

            if (HeartBeat != "")
            {
                HeartbeatSubscribe = Observable.Interval(TimeSpan.FromSeconds(3)).Do(_ => CheckConnectionHealth()).Subscribe();
            }

            return op;
        }

        /// <summary>
        /// 执行心跳检测，验证连接状态
        /// </summary>
        public void CheckConnectionHealth()
        {
            var op = modbusTcpNet.Write(HeartBeat, (short)DateTime.Now.Second);
            if (op.IsSuccess)
            {
                //判断当前PLC状态
                if (modbusTcpNet.MachineStatus == false)
                {
                    modbusTcpNet.MachineStatus = true;
                    OnConnectStatusChanged(MachineConnectStatus.Connecting);
                }
            }
            else
            {
                //判断当前PLC状态
                if (modbusTcpNet.MachineStatus == true)
                {
                    modbusTcpNet.MachineStatus = false;
                    OnConnectStatusChanged(MachineConnectStatus.Disconnect);
                }
            }
        }

        /// <summary>
        /// 关闭连接
        /// </summary>
        /// <returns></returns>
        public override OperateResult ConnectClose()
        {
            OperateResult op = OperateResult.CreateSuccessResult();
            try
            {
                HeartbeatSubscribe?.Dispose();
                op = modbusTcpNet.ConnectClose();

            }
            catch (Exception err)
            {
                op.IsSuccess = false;
                op.Message = err.Message;
            }

            return op;
        }

        /// <summary>
        /// 读取指定地址的数据
        /// </summary>
        /// <typeparam name="T">要读取的数据类型，支持bool、short、ushort、int、uint、long、ulong、float、double</typeparam>
        /// <param name="address">Modbus地址</param>
        /// <returns>读取结果，包含实际值和操作状态</returns>
        public override OperateResult<T> Read<T>(string address)
        {
            OperateResult<T> value = null;
            if (typeof(T) == typeof(bool))
            {
                value = (OperateResult<T>)(object)modbusTcpNet.ReadBool(address);
            }
            else if (typeof(T) == typeof(short))
            {
                value = (OperateResult<T>)(object)modbusTcpNet.ReadInt16(address);
            }
            else if (typeof(T) == typeof(ushort))
            {
                value = (OperateResult<T>)(object)modbusTcpNet.ReadUInt16(address);
            }
            else if (typeof(T) == typeof(int))
            {
                value = (OperateResult<T>)(object)modbusTcpNet.ReadInt32(address);
            }
            else if (typeof(T) == typeof(uint))
            {
                value = (OperateResult<T>)(object)modbusTcpNet.ReadUInt32(address);
            }
            else if (typeof(T) == typeof(long))
            {
                value = (OperateResult<T>)(object)modbusTcpNet.ReadInt64(address);
            }
            else if (typeof(T) == typeof(ulong))
            {
                value = (OperateResult<T>)(object)modbusTcpNet.ReadUInt64(address);
            }
            else if (typeof(T) == typeof(float))
            {
                value = (OperateResult<T>)(object)modbusTcpNet.ReadFloat(address);
            }
            else if (typeof(T) == typeof(double))
            {
                value = (OperateResult<T>)(object)modbusTcpNet.ReadDouble(address);
            }
            return value;
        }
        /// <summary>
        /// 读取指定地址的数组数据
        /// </summary>
        /// <typeparam name="T">要读取的数据类型</typeparam>
        /// <param name="address">起始地址</param>
        /// <param name="length">读取长度</param>
        /// <returns>读取结果，包含数组数据和操作状态</returns>
        public OperateResult<T[]> Read<T>(string address, ushort length)
        {
            OperateResult<T[]> value = null;
            if (typeof(T) == typeof(bool))
            {
                value = (OperateResult<T[]>)(object)modbusTcpNet.ReadBool(address, length);
            }
            else if (typeof(T) == typeof(short))
            {
                value = (OperateResult<T[]>)(object)modbusTcpNet.ReadInt16(address, length);
            }
            else if (typeof(T) == typeof(ushort))
            {
                value = (OperateResult<T[]>)(object)modbusTcpNet.ReadUInt16(address, length);
            }
            else if (typeof(T) == typeof(ushort))
            {
                value = (OperateResult<T[]>)(object)modbusTcpNet.ReadUInt16(address, length);
            }
            else if (typeof(T) == typeof(int))
            {
                value = (OperateResult<T[]>)(object)modbusTcpNet.ReadInt32(address, length);
            }
            else if (typeof(T) == typeof(uint))
            {
                value = (OperateResult<T[]>)(object)modbusTcpNet.ReadUInt32(address, length);
            }
            else if (typeof(T) == typeof(long))
            {
                value = (OperateResult<T[]>)(object)modbusTcpNet.ReadInt64(address, length);
            }
            else if (typeof(T) == typeof(ulong))
            {
                value = (OperateResult<T[]>)(object)modbusTcpNet.ReadUInt64(address, length);
            }
            else if (typeof(T) == typeof(float))
            {
                value = (OperateResult<T[]>)(object)modbusTcpNet.ReadFloat(address, length);
            }
            else if (typeof(T) == typeof(double))
            {
                value = (OperateResult<T[]>)(object)modbusTcpNet.ReadDouble(address, length);
            }
            return value;
        }
        /// <summary>
        /// 读取指定地址的字符串数据
        /// </summary>
        /// <param name="address">起始地址</param>
        /// <param name="length">读取长度</param>
        /// <returns></returns>
        public OperateResult<string> ReadString(string address, ushort length)
        {
            OperateResult<string> value = modbusTcpNet.ReadString(address, length);
            return value;
        }
        /// <summary>
        /// 异步读取指定地址的数据
        /// </summary>
        /// <typeparam name="T">要读取的数据类型，支持bool、short、ushort、int、uint、long、ulong、float、double</typeparam>
        /// <param name="address">Modbus地址</param>
        /// <returns>读取结果，包含实际值和操作状态</returns>
        public override async Task<OperateResult<T>> ReadAsync<T>(string address)
        {
            OperateResult<T> value = default;
            if (typeof(T) == typeof(bool))
            {
                value = (OperateResult<T>)(object)await modbusTcpNet.ReadBoolAsync(address);
            }
            else if (typeof(T) == typeof(short))
            {
                value = (OperateResult<T>)(object)await modbusTcpNet.ReadInt16Async(address);
            }
            else if (typeof(T) == typeof(ushort))
            {
                value = (OperateResult<T>)(object)await modbusTcpNet.ReadUInt16Async(address);
            }
            else if (typeof(T) == typeof(int))
            {
                value = (OperateResult<T>)(object)await modbusTcpNet.ReadInt32Async(address);
            }
            else if (typeof(T) == typeof(uint))
            {
                value = (OperateResult<T>)(object)await modbusTcpNet.ReadUInt32Async(address);
            }
            else if (typeof(T) == typeof(long))
            {
                value = (OperateResult<T>)(object)await modbusTcpNet.ReadInt64Async(address);
            }
            else if (typeof(T) == typeof(ulong))
            {
                value = (OperateResult<T>)(object)await modbusTcpNet.ReadUInt64Async(address);
            }
            else if (typeof(T) == typeof(float))
            {
                value = (OperateResult<T>)(object)await modbusTcpNet.ReadFloatAsync(address);
            }
            else if (typeof(T) == typeof(double))
            {
                value = (OperateResult<T>)(object)await modbusTcpNet.ReadDoubleAsync(address);
            }
            return value;
        }
        /// <summary>
        /// 异步读取指定地址的数组数据
        /// </summary>
        /// <typeparam name="T">要读取的数据类型</typeparam>
        /// <param name="address">起始地址</param>
        /// <param name="length">读取长度</param>
        /// <returns>读取结果，包含数组数据和操作状态</returns>
        public async Task<OperateResult<T[]>> ReadAsync<T>(string address, ushort length)
        {
            OperateResult<T[]> value = default;
            if (typeof(T) == typeof(bool))
            {
                value = (OperateResult<T[]>)(object)await modbusTcpNet.ReadBoolAsync(address, length);
            }
            else if (typeof(T) == typeof(short))
            {
                value = (OperateResult<T[]>)(object)await modbusTcpNet.ReadInt16Async(address, length);
            }
            else if (typeof(T) == typeof(ushort))
            {
                value = (OperateResult<T[]>)(object)await modbusTcpNet.ReadUInt16Async(address, length);
            }
            else if (typeof(T) == typeof(int))
            {
                value = (OperateResult<T[]>)(object)await modbusTcpNet.ReadInt32Async(address, length);
            }
            else if (typeof(T) == typeof(uint))
            {
                value = (OperateResult<T[]>)(object)await modbusTcpNet.ReadUInt32Async(address, length);
            }
            else if (typeof(T) == typeof(long))
            {
                value = (OperateResult<T[]>)(object)await modbusTcpNet.ReadInt64Async(address, length);
            }
            else if (typeof(T) == typeof(ulong))
            {
                value = (OperateResult<T[]>)(object)await modbusTcpNet.ReadUInt64Async(address, length);
            }
            else if (typeof(T) == typeof(float))
            {
                value = (OperateResult<T[]>)(object)await modbusTcpNet.ReadFloatAsync(address, length);
            }
            else if (typeof(T) == typeof(double))
            {
                value = (OperateResult<T[]>)(object)await modbusTcpNet.ReadDoubleAsync(address, length);
            }
            return value;
        }
        /// <summary>
        /// 异步读取指定地址的字符串数据
        /// </summary>
        /// <param name="address">起始地址</param>
        /// <param name="length">读取长度</param>
        /// <returns></returns>
        public async Task<OperateResult<string>> ReadStringAsync(string address, ushort length)
        {
            OperateResult<string> value = await modbusTcpNet.ReadStringAsync(address, length);
            return value;
        }

        /// <summary>
        /// 写入数据到指定地址
        /// </summary>
        /// <typeparam name="T">要写入的数据类型，支持bool、short、ushort、int、uint、long、ulong、float、double</typeparam>
        /// <param name="address">写入地址</param>
        /// <param name="value">写入数据</param>
        /// <returns></returns>
        public override OperateResult Write<T>(string address, T value)
        {
            OperateResult result = new OperateResult();
            if (typeof(T) == typeof(bool))
            {
                var data = (bool)(object)value;
                result = modbusTcpNet.Write(address, data);
            }
            else if (typeof(T) == typeof(string))
            {
                var data = (string)(object)value;
                result = modbusTcpNet.Write(address, data);
            }
            else if (typeof(T) == typeof(byte))
            {
                var data = (byte)(object)value;
                result = modbusTcpNet.Write(address, data);
            }
            else if (typeof(T) == typeof(short))
            {
                var data = (short)(object)value;
                result = modbusTcpNet.Write(address, data);
            }
            else if (typeof(T) == typeof(ushort))
            {
                var data = (ushort)(object)value;
                result = modbusTcpNet.Write(address, data);
            }
            else if (typeof(T) == typeof(int))
            {
                var data = (int)(object)value;
                result = modbusTcpNet.Write(address, data);
            }
            else if (typeof(T) == typeof(uint))
            {
                var data = (uint)(object)value;
                result = modbusTcpNet.Write(address, data);
            }
            else if (typeof(T) == typeof(long))
            {
                var data = (long)(object)value;
                result = modbusTcpNet.Write(address, data);
            }
            else if (typeof(T) == typeof(ulong))
            {
                var data = (ulong)(object)value;
                result = modbusTcpNet.Write(address, data);
            }
            else if (typeof(T) == typeof(float))
            {
                var data = (float)(object)value;
                result = modbusTcpNet.Write(address, data);
            }
            else if (typeof(T) == typeof(double))
            {
                var data = (double)(object)value;
                result = modbusTcpNet.Write(address, data);
            }
            return result;
        }
        /// <summary>
        /// 异步写入数据到指定地址
        /// </summary>
        /// <typeparam name="T">要写入的数据类型，支持bool、short、ushort、int、uint、long、ulong、float、double</typeparam>
        /// <param name="address">写入地址</param>
        /// <param name="value">写入数据</param>
        /// <returns></returns>
        public override async Task<OperateResult> WriteAsync<T>(string address, T value)
        {
            OperateResult result = null;
            if (typeof(T) == typeof(bool))
            {
                var data = (bool)(object)value;
                result = await modbusTcpNet.WriteAsync(address, data);
            }
            else if (typeof(T) == typeof(string))
            {
                var data = (string)(object)value;
                result = await modbusTcpNet.WriteAsync(address, data);
            }
            else if (typeof(T) == typeof(byte))
            {
                var data = (byte)(object)value;
                result = await modbusTcpNet.WriteAsync(address, data);
            }
            else if (typeof(T) == typeof(short))
            {
                var data = (short)(object)value;
                result = await modbusTcpNet.WriteAsync(address, data);
            }
            else if (typeof(T) == typeof(ushort))
            {
                var data = (ushort)(object)value;
                result = await modbusTcpNet.WriteAsync(address, data);
            }
            else if (typeof(T) == typeof(int))
            {
                var data = (int)(object)value;
                result = await modbusTcpNet.WriteAsync(address, data);
            }
            else if (typeof(T) == typeof(uint))
            {
                var data = (uint)(object)value;
                result = await modbusTcpNet.WriteAsync(address, data);
            }
            else if (typeof(T) == typeof(long))
            {
                var data = (long)(object)value;
                result = await modbusTcpNet.WriteAsync(address, data);
            }
            else if (typeof(T) == typeof(ulong))
            {
                var data = (ulong)(object)value;
                result = await modbusTcpNet.WriteAsync(address, data);
            }
            else if (typeof(T) == typeof(float))
            {
                var data = (float)(object)value;
                result = await modbusTcpNet.WriteAsync(address, data);
            }
            else if (typeof(T) == typeof(double))
            {
                var data = (double)(object)value;
                result = await modbusTcpNet.WriteAsync(address, data);
            }
            return result;
        }
    }
}