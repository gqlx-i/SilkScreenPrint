using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Model
{
    /// <summary>
    /// 值类型包装类
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public sealed class ValueBox<T> : ObservableObject where T : struct
    {
        private T value = default;

        /// <summary>
        /// 值
        /// </summary>
        public T Value
        {
            get => value;
            set => SetProperty(ref this.value, value);
        }

        public ValueBox(T _value)
        {
            Value = _value;
        }
    }
}
