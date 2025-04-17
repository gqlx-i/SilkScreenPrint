using MasterUtils;
using System.ComponentModel.Composition;
using System.Windows.Controls;

namespace IModule.FDLPT.Modules
{
    /// <summary>
    /// 主页模块
    /// </summary>
    [Export(typeof(AbsModuleBase))]
    public class SystemSettingModule : AbsModuleBase
    {
        private UserControl uc = new View.SystemSettingView();

        /// <inheritdoc/>
        public override string Iconfont => "\xe803";

        /// <inheritdoc/>
        public override UserControl View
        { get { return uc; } }

        /// <inheritdoc/>
        public override int Index => 3;

        /// <inheritdoc/>
        public override string Name => MasterUtils.MasterStatus.Language=="en" ? "SystemSetting" : "系统设置";

        /// <inheritdoc/>
        public override string UUID => "46BA9D02FC4DC3D609C65F966834BE22";
    }
}