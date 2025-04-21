using IModule.FDLPT.View.Page;
using System.Windows.Controls;
using System.Windows.Media;

namespace IModule.FDLPT.Modules.Pages
{
    public class CameraParameterModule : Master.Core.Module.WPF.IPageModule<UserControl, FontFamily?>
    {
        public CameraParameterModule(CameraParameterView view)
        {
            View = view;
        }
        public string Iconfont => "\xe87d";

        public ushort Index => 2;

        public string Name => "相机参数";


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
