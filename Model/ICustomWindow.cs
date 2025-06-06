using IModule.FDLPT.View;
using IModule.FDLPT.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Model
{
    public interface ICustomWindow
    {
        string Title { get; set; }
        ECustomWindowSize Size { get; set; }
    }
    public interface IHandle
    {
        public void Load();
        public void Unload();
    }
}
