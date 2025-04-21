using IModule.FDLPT.View.Page;
using System.Windows.Controls;
using System.Windows.Media;

namespace IModule.FDLPT.Modules.Pages
{
    public class RecipesModule : Master.Core.Module.WPF.IPageModule<UserControl, FontFamily?>
    {
        public RecipesModule(RecipesView view)
        {
            View = view;
        }
        public string Iconfont => "\xe81c";

        public ushort Index => 1;

        public string Name => "配方";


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
