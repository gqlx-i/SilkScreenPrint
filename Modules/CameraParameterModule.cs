using MasterUtils;
using System.ComponentModel.Composition;
using System.Windows.Controls;

namespace IModule.FDLPT.Modules
{
    /// <summary>
    /// 主页模块
    /// </summary>
    [Export(typeof(AbsModuleBase))]
    public class CameraParameterModule : AbsModuleBase
    {
        private UserControl uc = new View.CameraParameterView();

        /// <inheritdoc/>
        public override string Iconfont => "\xe80b";

        /// <inheritdoc/>
        public override UserControl View
        { get { return uc; } }

        /// <inheritdoc/>
        public override int Index => 2;

        /// <inheritdoc/>
        public override string Name => MasterUtils.MasterStatus.Language=="en" ? "CameraParameter": "相机参数";

        /// <inheritdoc/>
        public override string UUID => "36BA9D02FC4DC3D609C65F966834BE22";
    }
}