using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Model
{
    public partial class ProductItem : ObservableObject
    {
        [ObservableProperty]
        private string _id;
        [ObservableProperty]
        private EProductStatus _status = EProductStatus.Printed;
    }
    public partial class ProductGroup : ObservableObject
    {
        [ObservableProperty]
        private string _pos;
        [ObservableProperty]
        private string _from = "A";
        [ObservableProperty]
        private ProductItem _productLeft;
        [ObservableProperty]
        private ProductItem _productRight;
    }

    public enum EProductStatus
    {
        Empty,
        Undefine,
        UnPrint,
        Printed
    }
}
