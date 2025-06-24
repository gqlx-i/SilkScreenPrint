using Master.Core;
using Master.ProtocolHub.Core.Device;
using OpenTK.Audio.OpenAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp2;

namespace IModule.FDLPT.PLC
{
    public abstract class HslPLCBase<TPLC> : PLCBase where TPLC : DeviceTcpNet
    {
        private PlcTypeRegistry _registry = new PlcTypeRegistry();

        public TPLC PLC { get; private set; }

        public HslPLCBase(bool isNeedParse) : base(isNeedParse)
        {
            PLC = Activator.CreateInstance<TPLC>();
            InitOperation();
        }

        public void InitOperation()
        {
            PLC.IpAddress = RemoteIPAddr.Value;
            PLC.Port = Port.Value;
            _registry.RegisterAllTypes(PLC);
        }

        /// <summary>
        /// 读取指定地址的数据
        /// </summary>
        /// <typeparam name="T">要读取的数据类型</typeparam>
        /// <param name="address">地址</param>
        /// <returns>包含读取结果的泛型操作结果</returns>
        public override OperateResult<T> Read<T>(string address) => _registry.Read<T>(address);

        /// <summary>
        /// 异步读取指定地址的数据
        /// </summary>
        /// <typeparam name="T">要读取的数据类型</typeparam>
        /// <param name="address">地址</param>
        /// <returns>包含读取结果的泛型操作结果的异步任务</returns>
        public override async Task<OperateResult<T>> ReadAsync<T>(string address) => await _registry.ReadAsync<T>(address);

        /// <summary>
        /// 读取指定地址的数据
        /// </summary>
        /// <typeparam name="T">要读取的数据类型</typeparam>
        /// <param name="address">地址</param>
        /// <param name="length">长度</param>
        /// <returns>包含读取结果的泛型操作结果</returns>
        public override OperateResult<T[]> ReadArray<T>(string address, ushort length) => _registry.ReadArray<T>(address, length);

        /// <summary>
        /// 异步读取指定地址的数据
        /// </summary>
        /// <typeparam name="T">要读取的数据类型</typeparam>
        /// <param name="address">地址</param>
        /// <param name="length">长度</param>
        /// <returns>包含读取结果的泛型操作结果的异步任务</returns>
        public async override Task<OperateResult<T[]>> ReadArrayAsync<T>(string address, ushort length) => await _registry.ReadArrayAsync<T>(address, length);

        /// <summary>
        /// 写入数据到指定地址
        /// </summary>
        /// <typeparam name="T">要写入的数据类型</typeparam>
        /// <param name="address">地址</param>
        /// <param name="value">要写入的值</param>
        /// <returns>操作结果</returns>
        public override OperateResult Write<T>(string address, T value) => _registry.Write(address, value);

        /// <summary>
        /// 异步写入数据到指定地址
        /// </summary>
        /// <typeparam name="T">要写入的数据类型</typeparam>
        /// <param name="address">地址</param>
        /// <param name="value">要写入的值</param>
        /// <returns>操作结果的异步任务</returns>
        public override async Task<OperateResult> WriteAsync<T>(string address, T value) => await _registry.WriteAsync<T>(address, value);

        /// <summary>
        /// 写入数据到指定地址
        /// </summary>
        /// <typeparam name="T">要写入的数据类型</typeparam>
        /// <param name="address">地址</param>
        /// <param name="value">要写入的值集合</param>
        /// <returns>操作结果</returns>
        public override OperateResult WriteArray<T>(string address, T[] value) => _registry.WriteArray<T>(address, value);

        /// <summary>
        /// 异步写入数据到指定地址
        /// </summary>
        /// <typeparam name="T">要写入的数据类型</typeparam>
        /// <param name="address">地址</param>
        /// <param name="value">要写入的值集合</param>
        /// <returns>操作结果的异步任务</returns>
        public override async Task<OperateResult> WriteArrayAsync<T>(string address, T[] value) => await _registry.WriteArrayAsync<T>(address, value);
    }
}
