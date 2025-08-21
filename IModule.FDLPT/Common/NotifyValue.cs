using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Common
{
    public class NotifyValue<T> : ObservableObjectWithLog
    {
        private T _data;
        public T Data
        {
            get => _data;
            set => SetProperty(ref _data, value);
        }
    }
}
