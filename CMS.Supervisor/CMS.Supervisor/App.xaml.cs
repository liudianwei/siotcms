using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using Ao.Lang;
using Ao.Lang.Runtime;
using CMS.Core.Services;
using CMS.Framework.Authorization;
using CMS.Framework.Authorization.Models;
using CMS.Framework.Authorization.Utils;
using CMS.Supervisor.Api;
using CMS.Supervisor.Models;
using CMS.Supervisor.Models.Consts;
using CMS.Supervisor.ProcessRunners;
using CMS.Supervisor.Services;
using CMS.Supervisor.Utils;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Toolkit.Uwp.Notifications;
using NLog;
using NLog.Extensions.Logging;
using Notifications.Wpf.Core;
using Windows.UI.Notifications;

namespace CMS.Supervisor;

public partial class App : Application
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static Action<HostBuilderContext, IConfigurationBuilder> _003C_003E9__24_0;

		public static Action<ILoggingBuilder> _003C_003E9__27_0;

		public static OnActivated _003C_003E9__28_0;

		public static Func<IServiceProvider, TimerBackupManager> _003C_003E9__28_2;

		public static Action<IServiceCollection, IConfiguration> _003C_003E9__28_1;

		public static CustomizeToast _003C_003E9__41_0;

		internal void _003CCreateHostBuilder_003Eb__24_0(HostBuilderContext ctx, IConfigurationBuilder c)
		{
			int num = Array.IndexOf(Environment.GetCommandLineArgs(), "--appPath");
			AppConst.TargetAppPath = ((num > 0) ? Environment.GetCommandLineArgs()[num + 1] : string.Empty);
			int num2 = Array.IndexOf(Environment.GetCommandLineArgs(), "--offlineUpdatePackagePath");
			AppConst.OfflineUpdatePackagePath = ((num2 > 0) ? Environment.GetCommandLineArgs()[num2 + 1] : string.Empty);
			c.SetBasePath(AppContext.BaseDirectory);
		}

		internal void _003CConfigureServices_003Eb__27_0(ILoggingBuilder loggingBuilder)
		{
			loggingBuilder.ClearProviders();
			ConfigureExtensions.AddNLog(loggingBuilder);
		}

		internal void _003COnStartup_003Eb__28_0(ToastNotificationActivatedEventArgsCompat toastArgs)
		{
			ToastArguments.Parse(toastArgs.Argument);
			_ = toastArgs.UserInput;
		}

		internal void _003COnStartup_003Eb__28_1(IServiceCollection ser, IConfiguration config)
		{
			ser.AddSingleton((IServiceProvider p) => AppServiceScope.ServiceProvider.GetRequiredService<TimerBackupManager>());
			ser.AddSingleton<IBackupOperator, BackupOperator>();
			ser.AddCore(config);
		}

		internal TimerBackupManager _003COnStartup_003Eb__28_2(IServiceProvider p)
		{
			return AppServiceScope.ServiceProvider.GetRequiredService<TimerBackupManager>();
		}

		internal void _003CNativeToastNotification_003Eb__41_0(ToastNotification toast)
		{
			toast.ExpirationTime = DateTime.Now.AddMinutes(1.0);
		}
	}

	private static readonly IHost _host;

	private static IHost? _webhost;

	private static AppOptions? _appOptions;

	private static Mutex? _appMutex;

	private static Version _tfmVersion;

	private static bool _isExit;

	private static Timer? _batteryTimer;

	private static readonly SemaphoreSlim _shutdownSemaphore;

	public static Microsoft.Extensions.Logging.ILogger Logger { get; set; }

	public static IServiceScope AppServiceScope { get; set; }

	public List<ProcessRunner> AppProcessRunners { get; private set; } = new List<ProcessRunner>();

	public static void AddI18N(string? defaultLang = null)
	{
		ILanguageService langService = LanguageManager.Instance.LangService;
		string[] supportedLangs = LangConsts.GetSupportedLangs();
		string[] array = supportedLangs;
		foreach (string text in array)
		{
			ILanguageNode builder = LanguageServiceExtensions.EnsureGetLangNode(langService, text);
			string[] langFilesPath = LangConsts.GetLangFilesPath(text);
			foreach (string path in langFilesPath)
			{
				((IConfigurationBuilder)builder).AddJsonFile(path, optional: false, reloadOnChange: true);
			}
		}
		defaultLang = ((defaultLang == null || !Enumerable.Contains(supportedLangs, defaultLang)) ? LangConsts.GetPreferenceLang() : defaultLang);
		LanguageManagerExtensions.SetCulture(LanguageManager.Instance, defaultLang);
	}

	public static void AddUnhandledExceptionHandler()
	{
		AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
	}

	public static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
	{
		RecordUnhandledException(e.ExceptionObject as Exception, $"UnhandledException,IsTerminating:{e.IsTerminating}");
	}

	private static void RecordUnhandledException(Exception? ex, string msg)
	{
		if (Logger == null)
		{
			File.WriteAllText("UnhandledException.txt", (ex == null) ? msg : $"{msg}\n{ex}");
		}
		if (ex != null)
		{
			Logger?.LogError(ex, msg);
		}
		else
		{
			Logger?.LogError(msg);
		}
	}

	static App()
	{
		_tfmVersion = new Version(10, 0, 17763, 0);
		_isExit = false;
		_shutdownSemaphore = new SemaphoreSlim(1, 1);
		string currentDirectory = Directory.GetCurrentDirectory();
		Directory.SetCurrentDirectory(AppContext.BaseDirectory);
		AddUnhandledExceptionHandler();
		AuthorizationConsts.MigrateV1Auth();
		MachineId.Value();
		_host = CreateHostBuilder().Build();
		AppServiceScope = _host.Services.GetRequiredService<IServiceScopeFactory>().CreateScope();
		Logger = _host.Services.GetRequiredService<ILogger<App>>();
		if (!string.Equals(Path.GetFullPath(currentDirectory), Path.GetFullPath(AppContext.BaseDirectory)))
		{
			Logger.LogWarning("Working directory from {0} changed to {1}", currentDirectory, AppContext.BaseDirectory);
		}
		Logger.LogInformation("App init completed");
	}

	public static IHostBuilder CreateHostBuilder()
	{
		return Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder().ConfigureAppConfiguration((HostBuilderContext ctx, IConfigurationBuilder c) =>
		{
			int num = Array.IndexOf(Environment.GetCommandLineArgs(), "--appPath");
			AppConst.TargetAppPath = ((num > 0) ? Environment.GetCommandLineArgs()[num + 1] : string.Empty);
			int num2 = Array.IndexOf(Environment.GetCommandLineArgs(), "--offlineUpdatePackagePath");
			AppConst.OfflineUpdatePackagePath = ((num2 > 0) ? Environment.GetCommandLineArgs()[num2 + 1] : string.Empty);
			c.SetBasePath(AppContext.BaseDirectory);
		}).ConfigureServices(ConfigureServices);
	}

	public static T GetService<T>() where T : class
	{
		return AppServiceScope.ServiceProvider.GetRequiredService(typeof(T)) as T;
	}

	public static void StopProcessService()
	{
		GetService<ProcessService>().Stop();
		((ProcessRunner)GetService<RemoteProcessRunner>()).Stop();
		((ProcessRunner)GetService<FilebeatProcessRunner>()).Stop();
	}

	private static void ConfigureServices(HostBuilderContext context, IServiceCollection services)
	{
		services.AddLogging((ILoggingBuilder loggingBuilder) =>
		{
			loggingBuilder.ClearProviders();
			ConfigureExtensions.AddNLog(loggingBuilder);
		});
		services.AddHostedService<ApplicationHostService>();
		services.AddSingleton<ProcessService>();
		services.AddSingleton<ProjectService>();
		services.AddScoped<SettingsService>();
		services.AddSingleton<ILanguageService>(LanguageManager.Instance.LangService);
		services.AddSingleton<LanguageManager>(LanguageManager.Instance);
		services.AddUI();
		services.AddCore(context.Configuration);
		services.AddAuth(context.Configuration);
		services.AddSingleton<IAuthorizationSubscriber, AuthorizationSubscriber>();
		services.AddSingleton<LogManageService>();
		services.AddSingleton<UpgradeService>();
	}

	private async void OnStartup(object sender, StartupEventArgs e)
	{
		Logger.LogInformation("Start running");
		GetService<UpgradeService>().UpgradeMigrate();
		AppConsts.Init();
		AppUserOptions appUserOptions = AppDataRepositoryExtensions.GetAppUserOptions(GetService<AppDataRepository>());
		AddI18N(appUserOptions.Language);
		Logger.LogInformation("Use language " + appUserOptions.Language);
		if (!EnsureSingleton())
		{
			await Task.Delay(2000);
			_isExit = true;
			Shutdown();
			return;
		}
		try
		{
			NeutralHelper.ApplyNeutral();
		}
		catch (Exception ex)
		{
			Logger.LogError(ex, ex.Message);
		}
		if (Environment.OSVersion.Version >= _tfmVersion)
		{
			OnActivated val = _003C_003Ec._003C_003E9__28_0;
			if (val == null)
			{
				OnActivated val2 = (ToastNotificationActivatedEventArgsCompat toastArgs) =>
				{
					ToastArguments.Parse(toastArgs.Argument);
					_ = toastArgs.UserInput;
				};
				_003C_003Ec._003C_003E9__28_0 = val2;
				val = val2;
			}
			ToastNotificationManagerCompat.OnActivated += val;
		}
		Logger.LogInformation($"Run on {Environment.OSVersion.Version}");
		await CheckUpdate();
		await _host.StartAsync();
		Logger.LogInformation("Host start completed");
		if (!string.IsNullOrWhiteSpace(AppConst.TargetAppPath))
		{
			return;
		}
		_appOptions = _host.Services.GetRequiredService<IOptions<AppOptions>>().Value;
		if ((int)_appOptions.Mode == 2)
		{
			_webhost = WebApp.GetWebApp((Action<IServiceCollection, IConfiguration>)((IServiceCollection ser, IConfiguration config) =>
			{
				ser.AddSingleton((IServiceProvider p) => AppServiceScope.ServiceProvider.GetRequiredService<TimerBackupManager>());
				ser.AddSingleton<IBackupOperator, BackupOperator>();
				ser.AddCore(config);
			}));
			ApiService.Init(_host.Services);
			Logger.LogInformation("Web host init completed");
			await _webhost.StartAsync();
			Logger.LogInformation("Web start init completed");
			AppServiceScope.ServiceProvider.GetRequiredService<TimerBackupManager>().HandleAutoBackup();
		}
		Logger.LogInformation("Running info: mode -> {0}, sn -> {1}", _appOptions.Mode, MachineId.Value());
		_host.Services.GetRequiredService<IAuthorizationInfoService>().Authorize((LocalLicense)null, false);
		_host.Services.GetRequiredService<LogManageService>();
		if (_appOptions.Battery.Enable)
		{
			EnableBatteryListen();
		}
		Logger.LogInformation("Start running completed");
	}

	private bool EnsureSingleton()
	{
		if (!string.IsNullOrWhiteSpace(AppConst.TargetAppPath))
		{
			return true;
		}
		_appMutex = new Mutex(initiallyOwned: true, Assembly.GetExecutingAssembly().GetName().Name, out var createdNew);
		if (!createdNew)
		{
			Process currentProcess = Process.GetCurrentProcess();
			Process[] processesByName = Process.GetProcessesByName(currentProcess.ProcessName);
			foreach (Process process in processesByName)
			{
				if (process.Id != currentProcess.Id)
				{
					if (((IntPtr)process.MainWindowHandle).ToInt32() == 0)
					{
						ToastNotification(LanguageManager.Instance.Root["App:Title", Array.Empty<object>()], LanguageManager.Instance.Root["App:Running", Array.Empty<object>()]);
					}
					else
					{
						InteropHelper.SetForegroundWindow(process.MainWindowHandle);
					}
				}
			}
		}
		return createdNew;
	}

	private async Task<bool> CheckUpdate()
	{
		try
		{
			ProcessServiceOptions processServiceOptions = AppDataRepositoryExtensions.GetProcessServiceOptions(_host.Services.GetRequiredService<AppDataRepository>());
			if (Environment.GetCommandLineArgs().Length > 1 || !processServiceOptions.EnableUpdate)
			{
				return false;
			}
			Logger.LogInformation("检查是否有版本更新！");
			using IServiceScope scope = _host.Services.CreateScope();
			return await scope.ServiceProvider.GetRequiredService<UpdateService>().IsNeedUpdate();
		}
		catch (Exception exception)
		{
			Logger.LogError(exception, "检查更新出现错误");
			return false;
		}
	}

	private void EnableBatteryListen()
	{
		_batteryTimer = new Timer((object? state) =>
		{
			if (_appOptions != null && _appOptions.Battery.Enable)
			{
				BatteryInfo batteryInfo = BatteryHelper.GetBatteryInfo();
				if (batteryInfo != null && batteryInfo.BatteryStatus == 1 && batteryInfo.EstimatedChargeRemaining <= _appOptions.Battery.Limit)
				{
					_batteryTimer?.Change(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
					ToastNotification(LanguageManager.Instance.Root["App:Title", Array.Empty<object>()], LanguageManager.Instance.Root["App:BatteryStoping", Array.Empty<object>()]);
					Logger.LogInformation($"The current battery level {batteryInfo.EstimatedChargeRemaining} is less than or equal to the set value {_appOptions.Battery.Limit}, and shutdown is set to  {_appOptions.Battery.Shutdown}");
					OnBatteryExit(_appOptions.Battery.Shutdown);
				}
			}
		}, null, TimeSpan.Zero, TimeSpan.FromSeconds(10.0));
	}

	public void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
	{
		RecordUnhandledException(e.Exception, "DispatcherUnhandledException");
		e.Handled = true;
	}

	private void OnExit(object sender, ExitEventArgs e)
	{
		Logger.LogInformation("Trigger process exit");
		AppShutdown();
	}

	private void OnSessionEnding(object sender, SessionEndingCancelEventArgs e)
	{
		Logger.LogInformation("Trigger session ending");
		AppShutdown();
	}

	private void OnBatteryExit(bool withSystemShutdown)
	{
		Logger.LogInformation("Trigger battery exit");
		AppShutdown(withSystemShutdown);
	}

	public static void AppShutdown(bool withSystemShutdown = false)
	{
		_shutdownSemaphore.Wait();
		try
		{
			if (!_isExit)
			{
				Logger.LogInformation("Stop running");
				StopProcessService();
				Logger.LogInformation("Stop running: process");
				if (_webhost != null)
				{
					_webhost?.Dispose();
					Logger.LogInformation("Stop running: web host");
				}
				if (Environment.OSVersion.Version >= _tfmVersion)
				{
					ToastNotificationManagerCompat.Uninstall();
				}
				_host.StopAsync().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
					.GetResult();
				_host.Dispose();
				Logger.LogInformation("Stop running: host");
				_isExit = true;
				Logger.LogInformation("Stop running completed");
				LogManager.Shutdown();
				if (withSystemShutdown)
				{
					SystemShutdown();
				}
				ExecuteOnUIThread(Application.Current.Shutdown);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("An error occurred: " + ex.Message);
		}
		finally
		{
			_shutdownSemaphore.Release();
		}
	}

	public static void SystemShutdown()
	{
		try
		{
			Process.Start(new ProcessStartInfo("shutdown", "/s /t 0")
			{
				UseShellExecute = false,
				CreateNoWindow = true
			});
		}
		catch (Exception ex)
		{
			MessageBox.Show("An error occurred: " + ex.Message);
		}
	}

	public static void ExecuteOnUIThread(Action action)
	{
		if (((DispatcherObject)Application.Current).Dispatcher.CheckAccess())
		{
			action();
		}
		else
		{
			((DispatcherObject)Application.Current).Dispatcher.Invoke(action);
		}
	}

	public static void ToastNotification(string title, string message)
	{
		if (Environment.OSVersion.Version >= _tfmVersion)
		{
			NativeToastNotification(title, message);
		}
		else
		{
			WpfToastNotification(title, message);
		}
	}

	private static void NativeToastNotification(string title, string message)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		try
		{
			ToastContentBuilder val = new ToastContentBuilder().AddText(title).AddText(message);
			CustomizeToast val2 = _003C_003Ec._003C_003E9__41_0;
			if (val2 == null)
			{
				CustomizeToast val3 = (ToastNotification toast) =>
				{
					toast.ExpirationTime = DateTime.Now.AddMinutes(1.0);
				};
				_003C_003Ec._003C_003E9__41_0 = val3;
				val2 = val3;
			}
			val.Show(val2);
		}
		catch
		{
			WpfToastNotification(title, message);
		}
	}

	private static async void WpfToastNotification(string title, string message)
	{
		NotificationManager val = new NotificationManager();
		NotificationContent val2 = new NotificationContent
		{
			Title = title,
			Message = message,
			Type = (NotificationType)0
		};
		await val.ShowAsync(val2, (string)null, (TimeSpan?)null, (Action)null, (Action)null, default(CancellationToken));
	}
}
