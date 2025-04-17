using MasterUtils;
using System.ComponentModel.Composition;
using System.Windows.Controls;

namespace IModule.FDLPT.Modules
{
    /// <summary>
    /// 模块2
    /// </summary>
    [Export(typeof(AbsModuleBase))]
    public class RecipesModule : AbsModuleBase
    {
        private UserControl uc = new View.RecipesView();

        /// <inheritdoc/>
        public override UserControl View => uc;

        /// <inheritdoc/>
        public override string Name => MasterUtils.MasterStatus.Language == "en" ? "Recipes" : "配方";

        /// <inheritdoc/>
        public override string UUID => "C75A531D73F499C6072F9FB2A3B84647";

        /// <inheritdoc/>
        public override int Index => 1;

        /// <inheritdoc/>
        public override string Iconfont => "\xe870";

        /// <inheritdoc/>
        public override void Init()
        {
            //模块初始化的时候需要做的事情，例如加载资源文件
        }

        /// <inheritdoc/>
        public override void Release()
        {
            //释放模块的资源
        }
    }
}