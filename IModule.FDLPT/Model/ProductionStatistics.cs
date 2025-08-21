using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Model
{
    public partial class ProductionStatistics : ObservableObject
    {
        [ObservableProperty]
        private string _statisticsTime;
        [ObservableProperty]
        private int _unprint;
        [ObservableProperty]
        private int _printed;
    }
}
