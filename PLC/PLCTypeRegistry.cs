using IModule.FDLPT.Common;
using Master.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp2
{
    public class PlcTypeRegistry
    {
        // 使用泛型接口定义操作
        private interface ITypeOperations<T>
        {
            OperateResult<T> Read(string address);
            Task<OperateResult<T>> ReadAsync(string address);
            OperateResult<T[]> ReadArray(string address, ushort length);
            Task<OperateResult<T[]>> ReadArrayAsync(string address, ushort length);
            OperateResult Write(string address, T value);
            Task<OperateResult> WriteAsync(string address, T value);
            OperateResult WriteArray(string address, T[] value);
            Task<OperateResult> WriteArrayAsync(string address, T[] value);
        }

        // 实现类
        private class TypeOperations<T> : ITypeOperations<T>
        {
            private readonly Delegate _read, _readArray, _readAsync, _readArrayAsync;
            private readonly Delegate _write, _writeArray, _writeAsync, _writeArrayAsync;

            public TypeOperations(
                Delegate read, Delegate readArray,
                Delegate write, Delegate writeArray,
                Delegate readAsync, Delegate readArrayAsync,
                Delegate writeAsync, Delegate writeArrayAsync)
            {
                _read = read;
                _readArray = readArray;
                _write = write;
                _writeArray = writeArray;
                _readAsync = readAsync;
                _readArrayAsync = readArrayAsync;
                _writeAsync = writeAsync;
                _writeArrayAsync = writeArrayAsync;
            }

            public OperateResult<T> Read(string address)
                => ((dynamic)_read).Invoke(address);

            public OperateResult<T[]> ReadArray(string address, ushort length)
                => ((dynamic)_readArray).Invoke(address, length);

            public async Task<OperateResult<T>> ReadAsync(string address)
                => await ((dynamic)_readAsync).Invoke(address);

            public async Task<OperateResult<T[]>> ReadArrayAsync(string address, ushort length)
                => await ((dynamic)_readArrayAsync).Invoke(address, length);

            public OperateResult Write(string address, T value)
                => ((dynamic)_write).Invoke(address, value);

            public OperateResult WriteArray(string address, T[] value)
                => ((dynamic)_writeArray).Invoke(address, value);

            public async Task<OperateResult> WriteAsync(string address, T value)
                => await ((dynamic)_writeAsync).Invoke(address, value);

            public async Task<OperateResult> WriteArrayAsync(string address, T[] value)
                => await ((dynamic)_writeArrayAsync).Invoke(address, value);
        }

        // 存储类型操作的字典
        private readonly Dictionary<Type, object> _typeOperations = new();

        // 类型映射保持不变
        private static readonly Dictionary<Type, string> TypeMethodMap = new()
    {
        { typeof(bool), "Bool" },
        { typeof(short), "Int16" },
        { typeof(ushort), "UInt16" },
        { typeof(int), "Int32" },
        { typeof(uint), "UInt32" },
        { typeof(float), "Float" },
        { typeof(long), "Int64" },
        { typeof(ulong), "UInt64" },
        { typeof(double), "Double" }
    };

        // 自动注册所有支持的类型
        public void RegisterAllTypes<TPlc>(TPlc plc) where TPlc : class
        {
            var plcType = plc.GetType();

            foreach (var (type, methodSuffix) in TypeMethodMap)
            {
                // 获取方法保持不变
                var readMethod = plcType.GetMethod($"Read{methodSuffix}", new[] { typeof(string) });
                var readArrayMethod = plcType.GetMethod($"Read{methodSuffix}", new[] { typeof(string), typeof(ushort) });
                var readAsyncMethod = plcType.GetMethod($"Read{methodSuffix}Async", new[] { typeof(string) });
                var readArrayAsyncMethod = plcType.GetMethod($"Read{methodSuffix}Async", new[] { typeof(string), typeof(ushort) });
                var writeMethod = plcType.GetMethod("Write", new[] { typeof(string), type });
                var writeArrayMethod = plcType.GetMethod("Write", new[] { typeof(string), type.MakeArrayType() });
                var writeAsyncMethod = plcType.GetMethod("WriteAsync", new[] { typeof(string), type });
                var writeArrayAsyncMethod = plcType.GetMethod("WriteAsync", new[] { typeof(string), type.MakeArrayType() });

                // 创建委托（注意区分读写操作）
                var read = CreateDelegate(readMethod, plc, type,
                    isWrite: false, isArray: false, isAsync: false);
                var readArray = CreateDelegate(readArrayMethod, plc, type,
                    isWrite: false, isArray: true, isAsync: false);
                var readAsync = CreateDelegate(readAsyncMethod, plc, type,
                    isWrite: false, isArray: false, isAsync: true);
                var readArrayAsync = CreateDelegate(readArrayAsyncMethod, plc, type,
                    isWrite: false, isArray: true, isAsync: true);

                var write = CreateDelegate(writeMethod, plc, type,
                    isWrite: true, isArray: false, isAsync: false);
                var writeArray = CreateDelegate(writeArrayMethod, plc, type,
                    isWrite: true, isArray: true, isAsync: false);
                var writeAsync = CreateDelegate(writeAsyncMethod, plc, type,
                    isWrite: true, isArray: false, isAsync: true);
                var writeArrayAsync = CreateDelegate(writeArrayAsyncMethod, plc, type,
                    isWrite: true, isArray: true, isAsync: true);

                // 创建并存储类型操作
                var operations = CreateTypeOperations(type, read, readArray, write, writeArray,
                    readAsync, readArrayAsync, writeAsync, writeArrayAsync);
                _typeOperations[type] = operations;
            }
        }

        // 辅助方法：创建委托
        private static Delegate CreateDelegate(MethodInfo method, object target, Type type,
    bool isWrite = false, bool isArray = false, bool isAsync = false)
        {
            if (isWrite)
            {
                // 写入操作的委托类型
                var parameterType = isArray ? type.MakeArrayType() : type;
                return Delegate.CreateDelegate(
                    typeof(Func<,,>).MakeGenericType(
                        typeof(string),          // address
                        parameterType,           // value
                        isAsync ? typeof(Task<OperateResult>) : typeof(OperateResult)
                    ),
                    target,
                    method
                );
            }
            else
            {
                // 读取操作的委托类型
                if (isArray)
                {
                    // 数组读取：(string address, ushort length) => OperateResult<T[]>
                    return Delegate.CreateDelegate(
                        typeof(Func<,,>).MakeGenericType(
                            typeof(string),      // address
                            typeof(ushort),      // length
                            isAsync
                                ? typeof(Task<>).MakeGenericType(typeof(OperateResult<>).MakeGenericType(type.MakeArrayType()))
                                : typeof(OperateResult<>).MakeGenericType(type.MakeArrayType())
                        ),
                        target,
                        method
                    );
                }
                else
                {
                    // 单值读取：string => OperateResult<T>
                    return Delegate.CreateDelegate(
                        typeof(Func<,>).MakeGenericType(
                            typeof(string),      // address
                            isAsync
                                ? typeof(Task<>).MakeGenericType(typeof(OperateResult<>).MakeGenericType(type))
                                : typeof(OperateResult<>).MakeGenericType(type)
                        ),
                        target,
                        method
                    );
                }
            }
        }

        // 辅助方法：创建类型操作
        private static object CreateTypeOperations(Type type, params Delegate[] delegates)
        {
            var operationsType = typeof(TypeOperations<>).MakeGenericType(type);
            return Activator.CreateInstance(operationsType, delegates);
        }

        // 公共读写方法
        public OperateResult<T> Read<T>(string address)
        {
            OperateResult<T> op = new OperateResult<T>();
            op.IsSuccess = false;
            if (_typeOperations.TryGetValue(typeof(T), out var ops))
            {
                var ret = ((ITypeOperations<T>)ops).Read(address);
                if (!ret.IsSuccess)
                {
                    op.SetFailure($"读取失败{ret.Message}");
                    return op;
                }
                return op;
            }
            op.SetFailure($"不支持类型{typeof(T)}");
            return op;
        }

        public async Task<OperateResult<T>> ReadAsync<T>(string address)
        {
            OperateResult<T> op = new OperateResult<T>();
            op.IsSuccess = false;
            if (_typeOperations.TryGetValue(typeof(T), out var ops))
            {
                var ret = await ((ITypeOperations<T>)ops).ReadAsync(address);
                if (!ret.IsSuccess)
                {
                    op.SetFailure($"读取失败{ret.Message}");
                    return op;
                }
                return op;
            }
            op.SetFailure($"不支持类型{typeof(T)}");
            return op;
        }

        public OperateResult<T[]> ReadArray<T>(string address, ushort length)
        {
            OperateResult<T[]> op = new OperateResult<T[]>();
            op.IsSuccess = false;
            if (_typeOperations.TryGetValue(typeof(T), out var ops))
            {
                var ret = ((ITypeOperations<T>)ops).ReadArray(address, length);
                if (!ret.IsSuccess)
                {
                    op.SetFailure($"读取失败{ret.Message}");
                    return op;
                }
                return op;
            }
            op.SetFailure($"不支持类型{typeof(T)}");
            return op;
        }

        public async Task<OperateResult<T[]>> ReadArrayAsync<T>(string address, ushort length)
        {
            OperateResult<T[]> op = new OperateResult<T[]>();
            op.IsSuccess = false;
            if (_typeOperations.TryGetValue(typeof(T), out var ops))
            {
                var ret = await ((ITypeOperations<T>)ops).ReadArrayAsync(address, length);
                if (!ret.IsSuccess)
                {
                    op.SetFailure($"读取失败{ret.Message}");
                    return op;
                }
                return op;
            }
            op.SetFailure($"不支持类型{typeof(T)}");
            return op;
        }

        public OperateResult Write<T>(string address, T value)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = false;
            if (_typeOperations.TryGetValue(typeof(T), out var ops))
            {
                var ret = ((ITypeOperations<T>)ops).Write(address, value);
                if (!ret.IsSuccess)
                {
                    op.SetFailure($"写入失败{ret.Message}");
                    return op;
                }
                return op;
            }
            op.SetFailure($"不支持类型{typeof(T)}");
            return op;
        }

        public OperateResult WriteArray<T>(string address, T[] value)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = false;
            if (_typeOperations.TryGetValue(typeof(T), out var ops))
            {
                var ret = ((ITypeOperations<T>)ops).WriteArray(address, value);
                if (!ret.IsSuccess)
                {
                    op.SetFailure($"写入失败{ret.Message}");
                    return op;
                }
                return op;
            }
            op.SetFailure($"不支持类型{typeof(T)}");
            return op;
        }

        public async Task<OperateResult> WriteAsync<T>(string address, T value)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = false;
            if (_typeOperations.TryGetValue(typeof(T), out var ops))
            {
                var ret = await ((ITypeOperations<T>)ops).WriteAsync(address, value);
                if (!ret.IsSuccess)
                {
                    op.SetFailure($"写入失败{ret.Message}");
                    return op;
                }
                return op;
            }
            op.SetFailure($"不支持类型{typeof(T)}");
            return op;
        }

        public async Task<OperateResult> WriteArrayAsync<T>(string address, T[] value)
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = false;
            if (_typeOperations.TryGetValue(typeof(T), out var ops))
            {
                var ret = await ((ITypeOperations<T>)ops).WriteArrayAsync(address, value);
                if (!ret.IsSuccess)
                {
                    op.SetFailure($"写入失败{ret.Message}");
                    return op;
                }
                return op;
            }
            op.SetFailure($"不支持类型{typeof(T)}");
            return op;
        }
    }
}
