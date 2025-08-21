using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Model
{
    public interface IViewModelParam<T>
    {
        bool IsConfirmed { get; set; }
        T Result { get; set; }
        object Expanded { get; set; }
    }

    public class ViewModelParam<T> : IViewModelParam<T>
    {
        public bool IsConfirmed { get; set; }
        public T Result { get; set; }
        public object Expanded { get; set; }
    }
}
