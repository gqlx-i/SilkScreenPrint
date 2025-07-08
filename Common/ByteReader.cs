using Master.ProtocolHub.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Common
{
    public class ByteReader
    {
        private byte[] buffer;
        private int offset;

        private IByteTransform byteTransform { get; set; } = new RegularByteTransform();

        public ByteReader(byte[] datas)
        {
            buffer = datas;
            offset = 0;
        }
        public void SetTransform(IByteTransform transform) => byteTransform = transform;

        public T Read<T>(int bit = 0, int byteOffset = 0) where T : unmanaged
        {
            try
            {
                offset += byteOffset;
                T value = default(T);
                if (typeof(T) == typeof(bool))
                {
                    value = (T)(object)((buffer[offset] & (1 << bit)) != 0);
                    offset += bit == 7 ? 1 : 0;
                    return value;
                }
                if (typeof(T) == typeof(short))
                {
                    value = (T)(object)byteTransform.TransInt16(buffer, offset);
                    offset += 2;
                    return value;
                }
                if (typeof(T) == typeof(int))
                {
                    value = (T)(object)byteTransform.TransInt32(buffer, offset);
                    offset += 4;
                    return value;
                }
                if (typeof(T) == typeof(float))
                {
                    value = (T)(object)byteTransform.TransSingle(buffer, offset);
                    offset += 4;
                    return value;
                }
                if (typeof(T) == typeof(double))
                {
                    value = (T)(object)byteTransform.TransDouble(buffer, offset);
                    offset += 8;
                    return value;
                }


                throw new NotSupportedException($"不支持的类型 {typeof(T).Name}");
            }
            catch (Exception ex)
            {
                return default;
            }
        }

        public T[] ReadArray<T>(int count) where T : unmanaged
        {
            T[] result = new T[count];
            for (int i = 0; i < count; i++)
                result[i] = Read<T>();
            return result;
        }

        public string ReadString(int length, Encoding encoding = null)
        {
            encoding ??= Encoding.ASCII;
            string str = encoding.GetString(buffer, offset, length);
            offset += length;
            return str.TrimEnd('\0');  // 去除尾部空字符
        }

        //public T ToStruct<T>() where T : struct
        //{
        //    int size = Marshal.SizeOf<T>();
        //    if (offset + size > buffer.Length)
        //        throw new IndexOutOfRangeException("超出字节数组范围");

        //    IntPtr ptr = Marshal.AllocHGlobal(size);
        //    Marshal.Copy(buffer, offset, ptr, size);
        //    T result = Marshal.PtrToStructure<T>(ptr);
        //    Marshal.FreeHGlobal(ptr);
        //    offset += size;
        //    return result;
        //}
    }
}
