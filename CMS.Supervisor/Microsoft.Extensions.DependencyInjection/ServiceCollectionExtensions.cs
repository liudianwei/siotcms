using CMS.Supervisor;
using CMS.Supervisor.Services;
using CMS.Supervisor.ViewModels;
using CMS.Supervisor.ViewModels.OnlineUpdate;
using CMS.Supervisor.Views;
using CMS.Supervisor.Views.OnlineUpdate;
using CMS.Supervisor.Views.Pages;
using Wpf.Ui.Mvvm.Contracts;
using Wpf.Ui.Mvvm.Services;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddUI(this IServiceCollection services)
	{
		services.AddSingleton<IPageService, PageService>();
		services.AddSingleton<IThemeService, ThemeService>();
		services.AddSingleton<ITaskBarService, TaskBarService>();
		services.AddSingleton<INavigationService, NavigationService>();
		services.AddSingleton<ISnackbarService, SnackbarService>();
		services.AddSingleton<IDialogService, DialogService>();
		services.AddScoped<INavigationWindow, Container>();
		services.AddScoped<ContainerViewModel>();
		services.AddSingleton<UpdateWindow>();
		services.AddSingleton<UpdateWindowViewModel>();
		services.AddScoped<UpdateService>();
		services.AddScoped<WebDavService>();
		services.AddScoped<DashboardPage>();
		services.AddScoped<DashboardViewModel>();
		services.AddScoped<ServerPage>();
		services.AddScoped<ServerViewModel>();
		services.AddScoped<ProjectPage>();
		services.AddScoped<ProjectViewModel>();
		services.AddScoped<PluginPage>();
		services.AddScoped<PluginViewModel>();
		services.AddScoped<LogsPage>();
		services.AddScoped<LogsViewModel>();
		services.AddScoped<AuthPage>();
		services.AddScoped<AuthViewModel>();
		services.AddScoped<RemotePage>();
		services.AddScoped<RemoteViewModel>();
		services.AddScoped<AboutPage>();
		services.AddScoped<AboutViewModel>();
		services.AddScoped<SettingsPage>();
		services.AddScoped<SettingsViewModel>();
		services.AddScoped<MultiScreenViewModel>();
		services.AddSingleton<IBackupOperator, BackupOperator>();
		services.AddSingleton<TimerBackupManager>();
		services.AddScoped<LogExportService>();
		return services;
	}
}
