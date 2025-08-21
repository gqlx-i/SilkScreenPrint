using Master.Core;
using Master.Core.Module;
using System.Reflection;
using System;
using System.Diagnostics;
using System.Windows;

namespace IModule.FDLPT.Extensions
{
    record class PlatformConfig : IPlatformConfig
    {
      

        public PlatformConfig(IPlatformService platformService)
        {
            // 获取当前执行的程序集的文件版本号
            var assembly = Assembly.GetExecutingAssembly();
            var fileVersionInfo = FileVersionInfo.GetVersionInfo(assembly.Location);
            string? fileVersion = fileVersionInfo.FileVersion;
            SubTitle =$"Ver. {fileVersion ?? "未知版本"}" ;
           
            Title= platformService.Language == "en" ? "FDLPT" : "丝网印刷";

        }
        /// <summary>
        /// <inheritdoc cref="IPlatformConfig.Title"/>
        /// </summary>
        public string? Title { get; init; } //Assets.Langs.Lang.FunctionsDemo;// Application.Current.Properties["Language"]?.ToString() == "en" ? "abcd" : "j甲乙丙丁";
        /// <summary>
        /// <inheritdoc cref="IPlatformConfig.SubTitle"/>
        /// </summary>
        public string? SubTitle { get; init; }

        /// <summary>
        /// <inheritdoc cref="IPlatformConfig.RunningMode"/>
        /// </summary>
        public RunningMode RunningMode { get; init; } = RunningMode.RunningFirst;
        public string? Slogan { get; init; } = " 高效运作 默契配合";

        /// <inheritdoc cref="IPlatformConfig.LoginAuthenticationAsync(IUserInfo)"/>
        public Task<OperateResult> LoginAuthenticationAsync(IUserInfo info)
        {
            return Task.FromResult(new OperateResult() {Message="未注册第三方登录接口" });
        }
    }
}