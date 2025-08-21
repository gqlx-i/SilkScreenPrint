using Master.ProtocolHub.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Common
{
    public class ByteWriter
    {
        private readonly byte[] buffer;
        private int offset;
        private IByteTransform byteTransform = new RegularByteTransform();

        public ByteWriter(int size)
        {
            buffer = new byte[size];
            offset = 0;
        }

        public void SetTransform(IByteTransform transform) => byteTransform = transform;

        public void Write<T>(T value)
        {
            if (typeof(T) == typeof(short))
            {
                byte[] temp = byteTransform.TransByte(new short[] { (short)(object)value });
                WriteRaw(temp);
            }
            else if (typeof(T) == typeof(int))
            {
                byte[] temp = byteTransform.TransByte(new int[] { (int)(object)value });
                WriteRaw(temp);
            }
            else if (typeof(T) == typeof(float))
            {
                byte[] temp = byteTransform.TransByte(new float[] { (float)(object)value });
                WriteRaw(temp);
            }
            else if (typeof(T) == typeof(double))
            {
                byte[] temp = byteTransform.TransByte(new double[] { (double)(object)value });
                WriteRaw(temp);
            }
            else
            {
                throw new NotSupportedException($"类型 {typeof(T)} 不支持写入");
            }
        }

        public void Write<T>(T[] array)
        {
            if (typeof(T) == typeof(short))
            {
                byte[] temp = byteTransform.TransByte(array as short[]);
                WriteRaw(temp);
            }
            else if (typeof(T) == typeof(int))
            {
                byte[] temp = byteTransform.TransByte(array as int[]);
                WriteRaw(temp);
            }
            else if (typeof(T) == typeof(float))
            {
                byte[] temp = byteTransform.TransByte(array as float[]);
                WriteRaw(temp);
            }
            else if (typeof(T) == typeof(double))
            {
                byte[] temp = byteTransform.TransByte(array as double[]);
                WriteRaw(temp);
            }
            else
            {
                throw new NotSupportedException($"数组类型 {typeof(T)} 不支持写入");
            }
        }

        public void WriteString(string value, int length, Encoding encoding = null)
        {
            encoding ??= Encoding.ASCII;
            byte[] strBytes = encoding.GetBytes(value.PadRight(length, '\0'));
            if (strBytes.Length > length)
                Array.Resize(ref strBytes, length);
            WriteRaw(strBytes);
        }

        private void WriteRaw(byte[] data)
        {
            if (offset + data.Length > buffer.Length)
                throw new IndexOutOfRangeException("写入数据超出范围");
            Array.Copy(data, 0, buffer, offset, data.Length);
            offset += data.Length;
        }

        public byte[] GetBytes() => buffer;
    }
}
