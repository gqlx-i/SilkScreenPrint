using IModule.FDLPT.View.Page;
using System.Windows.Controls;
using System.Windows.Media;

namespace IModule.FDLPT.Modules.Pages
{
    public class HomeModule : Master.Core.Module.WPF.IPageModule<UserControl, FontFamily?>
    {
        public HomeModule(HomeView view)
        {
            View = view;
        }
        public string Iconfont => "\xe84e";

        public ushort Index => 0;

        public string Name => "首页";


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
