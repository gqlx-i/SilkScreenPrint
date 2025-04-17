using IModule.FDLPT.ViewModel;
using MasterUtils;
using System.ComponentModel.Composition;
using System.Windows.Controls;

namespace IModule.FDLPT.Modules
{
    /// <summary>
    /// 主页模块
    /// </summary>
    [Export(typeof(AbsModuleBase))]
    public class HomeModule : AbsModuleBase
    {
        private UserControl uc = new View.HomeView();

        /// <inheritdoc/>
        public override string Iconfont => "\xe62a";

        /// <inheritdoc/>
        public override UserControl View
        { get { return uc; } }

        /// <inheritdoc/>
        public override int Index => 0;

        /// <inheritdoc/>
        public override string Name => IModule.FDLPT.Assets.Langs.Resource.Home;//或者自行判断 MasterUtils.MasterStatus.Language=="en"?"Moudle1":"模块1";

        /// <inheritdoc/>
        public override string UUID => "26BA9D02FC4DC3D609C65F966834BE22";

        public override void Init()
        {
            base.Init();
            ((HomeViewModel)View.DataContext).Inital();
        }
    }
}