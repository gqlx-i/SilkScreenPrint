using IModule.FDLPT.View.Page;
using Master.Core;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;

namespace IModule.FDLPT.Modules.Pages
{
    public class SystemSettingModule : Master.Core.Module.WPF.IPageModule<UserControl, FontFamily?>
    {
        public SystemSettingModule(SystemSettingView view)
        {
            View = view;
        }
        public string Iconfont => "\xe803";

        public ushort Index => 3;

        public string Name => "系统设置";


        public UserControl View { get; }

        public FontFamily? FontFamily { get; } = default;
        //#if GDI
        //      this.gdiFamily = new System.Drawing.FontFamily(name);
        //#endif
        //#if WPF
        //      this.wpfFamily = new System.Windows.Media.FontFamily(name);
        //#endif


    }
}
