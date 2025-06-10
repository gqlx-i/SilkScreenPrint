using IModule.FDLPT.Alarm;
using IModule.FDLPT.Common;
using IModule.FDLPT.Modules.Pages;
using IModule.FDLPT.Modules.QuickAccessToolBar;
using IModule.FDLPT.Modules.Ribbon;
using IModule.FDLPT.Modules.StatusBar;
using IModule.FDLPT.MotionControl;
using IModule.FDLPT.PLC;
using IModule.FDLPT.View;
using IModule.FDLPT.View.Page;
using IModule.FDLPT.View.QuickAccessToolBar;
using IModule.FDLPT.View.Ribbon;
using IModule.FDLPT.View.StatusBar;
using IModule.FDLPT.ViewModel;
using IModule.FDLPT.ViewModel.Page;
using IModule.FDLPT.ViewModel.QuickAccessToolBar;
using IModule.FDLPT.ViewModel.Ribbon;
using IModule.FDLPT.ViewModel.StatusBar;
using IModule.FDLPT.Vision;
using Master.Core.Module;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Logging;
using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Media;

namespace IModule.FDLPT.Extensions;


/// <summary>
/// 平台会反射所有<br/><see langword="静态的(static)"/>,<br/>
/// <see langword="公开的(public)"/>,<br/>
/// <see langword="无参的(No-parameter)"/><br/>
/// 且返回值是<br/><see langword="IServiceCollection类型"/><br/>的方法
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// 注册当前项目的所有服务
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection AddProjectServices(this IServiceCollection services)
    {
        //加载LiveChartsCore.SkiaSharpView.WPF.dll
        Debug.WriteLine(typeof(LiveChartsCore.SkiaSharpView.WPF.Chart).Name);

        services.AddSingleton<GlobalService>();
        services.AddSingleton<OPC>();
        services.AddSingleton<ModbusTcp>();
        services.AddSingleton<AlarmManager>();
        //services.AddSingleton<LogHelper>();
        services.AddSingleton<VisionHelper>();
        services.AddSingleton<IMotionController, MotionController>();
        services.AddSingleton<ProcessController>();

        //注册页面
        services.AddSingleton<HomeView>();
        services.AddSingleton<HomeViewModel>();
        services.AddSingleton<RecipesView>();
        services.AddSingleton<RecipesViewModel>();
        services.AddSingleton<CameraParameterView>();
        services.AddSingleton<CameraParameterViewModel>();
        services.AddSingleton<SystemSettingView>();
        services.AddSingleton<SystemSettingViewModel>();
        
        //状态栏
        services.AddSingleton<StatusBarView>();
        services.AddSingleton<StatusBarViewModel>();
        //功能栏
        services.AddSingleton<RibbonView>();
        services.AddSingleton<RibbonViewModel>();
        //快捷操作栏
        services.AddSingleton<QuickAccessToolBarView>();
        services.AddSingleton<QuickAccessToolBarViewModel>();
        //加载页面配置
        services.AddSingleton<IPlatformConfig, PlatformConfig>();
        //注册模块
        services.AddIModules();

        //注册相机
        services.AddDahuaCameraServices();

        return services;
    }

    /// <summary>
    /// 注册模块
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    private static IServiceCollection AddIModules(this IServiceCollection services)
    {
        services.AddSingleton<Master.Core.Module.WPF.IPageModule<UserControl, FontFamily?>, HomeModule>();
        services.AddSingleton<Master.Core.Module.WPF.IPageModule<UserControl, FontFamily?>, CameraParameterModule>();
        services.AddSingleton<Master.Core.Module.WPF.IPageModule<UserControl, FontFamily?>, RecipesModule>();
        services.AddSingleton<Master.Core.Module.WPF.IPageModule<UserControl, FontFamily?>, SystemSettingModule>();
        //状态栏
        services.AddSingleton<IStatusBarModule<UserControl>, StatusBarModule>();
        //功能栏
        services.AddSingleton<IRibbonModule<UserControl>, RibbonModule>();        
        //快捷操作栏
        services.AddSingleton<IQuickAccessToolBarModule<UserControl>, QuickAccessToolBarModule>();
        return services;
    }

}

