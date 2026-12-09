using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Ao.Lang.Runtime;
using CMS.HotPlug.Core.Models;
using CMS.HotPlug.Manager;
using CMS.Supervisor.Models;
using CMS.Supervisor.ProcessRunners;
using CMS.Supervisor.Services;
using CMS.Supervisor.Utils;
using CMS.Supervisor.Views.Pages;
using CMS.Supervisor.Views.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MenuItem = Wpf.Ui.Controls.MenuItem;
using Wpf.Ui.Common;
using Wpf.Ui.Controls;
using Wpf.Ui.Controls.Interfaces;
using Wpf.Ui.Mvvm.Contracts;

namespace CMS.Supervisor.ViewModels;

public class ContainerViewModel : ObservableObject
{
	private bool _isInitialized;

	private CancellationTokenSource? _cancellationTokenSource;

	private Task? _shutdownTask;

	private Timer? _closingTimer;

	private readonly INavigationService _navigationService;

	private readonly ISnackbarService _snackbarService;

	private readonly IDialogService _dialogService;

	private readonly ProcessService _processService;

	private readonly AppDataRepository _appRepository;

	private readonly FilebeatProcessRunner _filebeatRunner;

	private readonly RemoteProcessRunner _remoteRunner;

	private readonly AppOptions _appOptions;

	private readonly IConfiguration _configuration;

	private readonly ILogger _logger;

	[ObservableProperty]
	private double _initProgress;

	[ObservableProperty]
	private string _initTips = string.Empty;

	[ObservableProperty]
	private bool _hasProgress = true;

	[ObservableProperty]
	private bool _showCancel = true;

	[ObservableProperty]
	private ObservableCollection<INavigationControl> _navigationItems = new ObservableCollection<INavigationControl>();

	[ObservableProperty]
	private ObservableCollection<INavigationControl> _navigationFooter = new ObservableCollection<INavigationControl>();

	[ObservableProperty]
	private ObservableCollection<Control> _trayMenuItems = new ObservableCollection<Control>();

	[ObservableProperty]
	private bool _enableTrialTips;

	private SortedDictionary<double, string> _targetProgressPoints = new SortedDictionary<double, string>();

	private Task? _targetProgressTask;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? skipCommand;

	public static ContainerViewModel Current { get; private set; }

	public bool FirstOpen => AppDataRepositoryExtensions.GetServerStartOptions(_appRepository).IsFirstOpen;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public double InitProgress
	{
		get
		{
			return _initProgress;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_initProgress, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.InitProgress);
				_initProgress = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.InitProgress);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string InitTips
	{
		get
		{
			return _initTips;
		}
		[MemberNotNull("_initTips")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_initTips, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.InitTips);
				_initTips = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.InitTips);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasProgress
	{
		get
		{
			return _hasProgress;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasProgress, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasProgress);
				_hasProgress = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasProgress);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowCancel
	{
		get
		{
			return _showCancel;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_showCancel, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowCancel);
				_showCancel = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowCancel);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<INavigationControl> NavigationItems
	{
		get
		{
			return _navigationItems;
		}
		[MemberNotNull("_navigationItems")]
		set
		{
			if (!EqualityComparer<ObservableCollection<INavigationControl>>.Default.Equals(_navigationItems, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NavigationItems);
				_navigationItems = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NavigationItems);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<INavigationControl> NavigationFooter
	{
		get
		{
			return _navigationFooter;
		}
		[MemberNotNull("_navigationFooter")]
		set
		{
			if (!EqualityComparer<ObservableCollection<INavigationControl>>.Default.Equals(_navigationFooter, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NavigationFooter);
				_navigationFooter = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NavigationFooter);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<Control> TrayMenuItems
	{
		get
		{
			return _trayMenuItems;
		}
		[MemberNotNull("_trayMenuItems")]
		set
		{
			if (!EqualityComparer<ObservableCollection<Control>>.Default.Equals(_trayMenuItems, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TrayMenuItems);
				_trayMenuItems = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TrayMenuItems);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool EnableTrialTips
	{
		get
		{
			return _enableTrialTips;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_enableTrialTips, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EnableTrialTips);
				_enableTrialTips = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EnableTrialTips);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand SkipCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = skipCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnSkip);
				RelayCommand val2 = val;
				skipCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	public event Action? Exiting;

	public ContainerViewModel(INavigationService navigationService, ISnackbarService snackbarService, IDialogService dialogService, ProcessService processService, AppDataRepository appRepository, FilebeatProcessRunner filebeatProcessRunner, IOptions<AppOptions> options, ILogger<ContainerViewModel> logger, IConfiguration configuration, RemoteProcessRunner remoteRunner)
	{
		_navigationService = navigationService;
		_snackbarService = snackbarService;
		_dialogService = dialogService;
		_processService = processService;
		_appRepository = appRepository;
		_filebeatRunner = filebeatProcessRunner;
		_remoteRunner = remoteRunner;
		_appOptions = options.Value;
		_configuration = configuration;
		_logger = logger;
		Current = this;
		if (!_isInitialized)
		{
			InitializeViewModel();
			StartClosingTimer();
		}
	}

	public async Task<bool> InitAsync()
	{
		_logger.LogInformation("Start init");
		SetInitProgress(0.0, LanguageManager.Instance.Root["App:Preparing", Array.Empty<object>()]);
		ProcessServiceOptions processServiceOptions = AppDataRepositoryExtensions.GetProcessServiceOptions(_appRepository);
		ServerStartOptions serverOptions = AppDataRepositoryExtensions.GetServerStartOptions(_appRepository);
		if (((int)_appOptions.Mode != 1 || !serverOptions.IsExperienceEnvironment) && serverOptions.DatabaseConfig.IsEmpty())
		{
			return false;
		}
		if (processServiceOptions.AutoStart)
		{
			if (_cancellationTokenSource != null && !_cancellationTokenSource.IsCancellationRequested)
			{
				_cancellationTokenSource.Cancel();
			}
			_cancellationTokenSource = new CancellationTokenSource();
			if (((int)_appOptions.Mode != 1 || !serverOptions.IsExperienceEnvironment) && !serverOptions.DatabaseConfig.IsEmpty())
			{
				_logger.LogInformation("Start test database");
				SetInitProgress(10.0, LanguageManager.Instance.Root["App:PreparingDatabase", Array.Empty<object>()]);
				int failedCount = 0;
				while (!CheckHelper.TestDbConnect(_configuration, serverOptions.DatabaseConfig, (ILogger)null) && !_cancellationTokenSource.IsCancellationRequested)
				{
					_logger.LogWarning("Db connect failed");
					failedCount++;
					if (failedCount > 12)
					{
						return false;
					}
					try
					{
						await Task.Delay(10000, _cancellationTokenSource.Token);
					}
					catch (Exception ex)
					{
						_logger.LogWarning("Db connect canceled: " + ex.Message);
						return false;
					}
				}
			}
			try
			{
				SetInitProgress(20.0, LanguageManager.Instance.Root["App:Preparing", Array.Empty<object>()]);
				Task.Run(async () =>
				{
					Dictionary<string, int> processIndex = _processService.ProcessRunners.Select((ProcessRunner value, int index) => new { value.ProcessTitle, index }).ToDictionary(x => x.ProcessTitle, x => x.index);
					int progressStart = 20;
					double progressProcessPart = 80.0 / (double)_processService.ProcessRunners.Count;
					while (InitProgress < 100.0 && !_processService.Running)
					{
						ProcessRunner val = _processService.ProcessRunners.FirstOrDefault((ProcessRunner x) =>
						{
							//IL_0001: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Invalid comparison between Unknown and I4
							return (int)x.ProcessState != 2;
						});
						if (val != null)
						{
							double progress = (double)progressStart + (double)processIndex[val.ProcessTitle] * progressProcessPart;
							SetInitProgress(progress, LanguageManager.Instance.Root["App:PreparingProcess", new object[1] { val.ProcessTitle }]);
						}
						await Task.Delay(100);
					}
				});
				_logger.LogInformation("Start process");
				await _processService.StartAsync((CancellationToken?)_cancellationTokenSource.Token);
			}
			catch (Exception exception)
			{
				_logger.LogWarning(exception, "Start process abort");
				SetInitProgress(100.0, string.Empty);
				return false;
			}
		}
		SetInitProgress(100.0, string.Empty);
		_logger.LogInformation("Init completed");
		await Task.Delay(1000);
		return true;
	}

	public void RigisterProcessServiceStop()
	{
		_processService.BeforeStop += OnProcessServiceBeforeStop;
		_processService.Stopped += OnProcessServiceStopped;
	}

	public bool StartInTary()
	{
		return AppDataRepositoryExtensions.GetAppUserOptions(_appRepository).StartInTray;
	}

	private void OnProcessServiceBeforeStop()
	{
		if (AppDataRepositoryExtensions.GetAppUserOptions(_appRepository).AutoExit)
		{
			App.ToastNotification(LanguageManager.Instance.Root["App:Title", Array.Empty<object>()], LanguageManager.Instance.Root["App:Stoping", Array.Empty<object>()]);
			HasProgress = false;
			ShowCancel = false;
			InitTips = LanguageManager.Instance.Root["App:Stoping", Array.Empty<object>()];
			Exiting?.Invoke();
		}
	}

	private void OnProcessServiceStopped()
	{
		if (AppDataRepositoryExtensions.GetAppUserOptions(_appRepository).AutoExit)
		{
			Task.Run(() =>
			{
				App.AppShutdown();
			});
		}
	}

	public Task InitRemoteAsync()
	{
		if (AppDataRepositoryExtensions.GetAppUserOptions(_appRepository).RemoteAutoStart)
		{
			try
			{
				_remoteRunner.SetStartInfo(true);
				((ProcessRunner)_remoteRunner).AutoRestart = true;
				((ProcessRunner)_remoteRunner).Start(false);
			}
			catch (Exception ex)
			{
				App.ToastNotification(LanguageManager.Instance.Root["App:Title", Array.Empty<object>()], ex.Message);
			}
		}
		return Task.CompletedTask;
	}

	public async Task InitAnalyzeAsync()
	{
		if (AppDataRepositoryExtensions.GetAnalyzeOptions(_appRepository).ShareAnalyzeData)
		{
			try
			{
				_filebeatRunner.SetStartInfo();
				((ProcessRunner)_filebeatRunner).Start(false);
			}
			catch (Exception ex)
			{
				App.ToastNotification(LanguageManager.Instance.Root["App:Title", Array.Empty<object>()], ex.Message);
			}
		}
	}

	public void InitTrial()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)_appOptions.Mode != 1)
		{
			return;
		}
		ServerStartOptions serverStartOptions = AppDataRepositoryExtensions.GetServerStartOptions(_appRepository);
		EnableTrialTips = serverStartOptions.IsExperienceEnvironment;
		if (!EnableTrialTips)
		{
			return;
		}
		try
		{
			IHotPlugManager val = HotPlugManager.Create((Action<HotPlugManagerOptions>)((HotPlugManagerOptions options) =>
			{
				options.AppPath = Environment.CurrentDirectory;
			}));
			IEnumerable<RegistryHotPlugInfo> hotPlugInfos = val.GetHotPlugInfos();
			val.Switch(hotPlugInfos.Select((RegistryHotPlugInfo x) => ((HotPlugInfo)x).HotPlugId), false);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, ex.Message);
		}
	}

	public void Refresh(bool isInstalling)
	{
		InitializaTrayMenuItems(isInstalling);
	}

	private void SetInitProgress(double progress, string tips)
	{
		_targetProgressPoints[progress] = tips;
		if (_targetProgressTask == null)
		{
			_targetProgressTask = UpdateInitProgressToTargetPoint();
		}
	}

	private async Task UpdateInitProgressToTargetPoint()
	{
		int ticks = 0;
		KeyValuePair<double, string> keyValuePair = _targetProgressPoints.ElementAt(0);
		InitProgress = keyValuePair.Key;
		InitTips = keyValuePair.Value;
		double currentTargetProgress = keyValuePair.Key;
		while (InitProgress < 100.0)
		{
			double num = currentTargetProgress - InitProgress;
			if (num > 10.0 || (num > 5.0 && ticks > 10) || (num > 0.0 && ticks > 20) || (num <= 0.0 && ticks > 20 && InitProgress < 90.0))
			{
				ticks = 0;
				InitProgress++;
			}
			IEnumerable<KeyValuePair<double, string>> source = _targetProgressPoints.Where((KeyValuePair<double, string> x) => x.Key > currentTargetProgress);
			if (source.Any())
			{
				KeyValuePair<double, string> keyValuePair2 = source.First();
				if (keyValuePair2.Key >= 100.0)
				{
					InitProgress = 100.0;
				}
				else if (currentTargetProgress > InitProgress)
				{
					InitProgress = currentTargetProgress;
				}
				currentTargetProgress = keyValuePair2.Key;
				InitTips = keyValuePair2.Value;
			}
			ticks++;
			await Task.Delay(100);
		}
	}

	private void InitializeViewModel()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Invalid comparison between Unknown and I4
		NavigationItems = new ObservableCollection<INavigationControl>
		{
			(INavigationControl)(object)CreateNavigationItem("Dashboard", (SymbolRegular)62593, typeof(DashboardPage)),
			(INavigationControl)(object)CreateNavigationItem("Server", (SymbolRegular)63340, typeof(ServerPage))
		};
		if ((int)App.AppServiceScope.ServiceProvider.GetRequiredService<IOptions<AppOptions>>().Value.Mode == 2)
		{
			NavigationItems.Add((INavigationControl)(object)CreateNavigationItem("Project", (SymbolRegular)59862, typeof(ProjectPage)));
		}
		NavigationItems.Add((INavigationControl)(object)CreateNavigationItem("Auth", (SymbolRegular)63167, typeof(AuthPage)));
		NavigationItems.Add((INavigationControl)(object)CreateNavigationItem("Plugin", (SymbolRegular)61748, typeof(PluginPage)));
		NavigationItems.Add((INavigationControl)(object)CreateNavigationItem("Remote", (SymbolRegular)62402, typeof(RemotePage)));
		NavigationFooter = new ObservableCollection<INavigationControl>
		{
			(INavigationControl)(object)CreateNavigationItem("About", (SymbolRegular)62628, typeof(AboutPage)),
			(INavigationControl)(object)CreateNavigationItem("Settings", (SymbolRegular)63146, typeof(SettingsPage))
		};
		InitializaTrayMenuItems();
		IMessengerExtensions.RegisterAll((IMessenger)(object)WeakReferenceMessenger.Default, (object)this);
		_isInitialized = true;
	}

	private void InitializaTrayMenuItems(bool isInstalling = false)
	{
		if (!isInstalling)
		{
			TrayMenuItems = new ObservableCollection<Control>
			{
				(Control)(object)CreateMenuItem("Dashboard", (SymbolRegular)62592),
				(Control)(object)CreateMenuItem("Logs", (SymbolRegular)60200),
				new Separator(),
				(Control)(object)CreateMenuItem("Settings", (SymbolRegular)63145),
				new Separator(),
				(Control)(object)CreateMenuItem("Exit", (SymbolRegular)57540)
			};
		}
		else
		{
			TrayMenuItems = new ObservableCollection<Control> { (Control)(object)CreateMenuItem("Exit", (SymbolRegular)57540) };
		}
	}

	private NavigationItem CreateNavigationItem(string key, SymbolRegular icon, Type pageType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_0035: Expected Obj, but got Unknown
		NavigationItem val = new NavigationItem
		{
			PageTag = key,
			Icon = icon,
			PageType = pageType
		};
		LangExtensions.BindLang((FrameworkElement)val, ContentControl.ContentProperty, "App:" + key, (object[])null, (string)null, (string)null, false);
		return val;
	}

	private MenuItem CreateMenuItem(string key, SymbolRegular icon)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_0040: Expected Obj, but got Unknown
		MenuItem val = new MenuItem();
		((FrameworkElement)val).Tag = key;
		val.SymbolIcon = icon;
		LangExtensions.BindLang((FrameworkElement)val, HeaderedItemsControl.HeaderProperty, "App:" + key, (object[])null, (string)null, (string)null, false);
		((MenuItem)val).Click += MenuItem_Click;
		return val;
	}

	private void MenuItem_Click(object sender, RoutedEventArgs e)
	{
		MenuItem val = (MenuItem)((sender is MenuItem) ? sender : null);
		if (val == null)
		{
			return;
		}
		switch (((FrameworkElement)(object)val).Tag as string)
		{
		case "Exit":
			StartShutdownTask();
			break;
		case "Logs":
		{
			string text = Path.Combine(AppContext.BaseDirectory, "logs");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			Process.Start("explorer.exe", text);
			break;
		}
		default:
			App.GetService<INavigationWindow>().ShowWindow();
			_navigationService.Navigate(((FrameworkElement)(object)val).Tag.ToString());
			break;
		}
	}

	[RelayCommand]
	private void OnSkip()
	{
		_cancellationTokenSource?.Cancel();
	}

	private void StartShutdownTask()
	{
		if (_shutdownTask != null && !_shutdownTask.IsCompleted)
		{
			App.ToastNotification(LanguageManager.Instance.Root["App:Title", Array.Empty<object>()], LanguageManager.Instance.Root["App:Stoping", Array.Empty<object>()]);
		}
		else if (!_processService.Running || new ConfirmView(LanguageManager.Instance.Root["Confirm:Stopping:Title", Array.Empty<object>()], LanguageManager.Instance.Root["Confirm:Stopping:Content", Array.Empty<object>()]).ShowDialog() == true)
		{
			_shutdownTask = Task.Run(() =>
			{
				App.AppShutdown();
			});
			App.ToastNotification(LanguageManager.Instance.Root["App:Title", Array.Empty<object>()], LanguageManager.Instance.Root["App:Stoping", Array.Empty<object>()]);
		}
	}

	private void StartClosingTimer()
	{
		if (_closingTimer != null)
		{
			_closingTimer.Dispose();
		}
		_closingTimer = new Timer((object? state) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			ProcessService val = (ProcessService)state;
			if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows) && ShareMemory.GetClose())
			{
				if (val.Running)
				{
					val.Stop();
				}
				ShareMemory.SetClose(false);
				_logger.LogInformation("更新退出");
				App.AppShutdown();
			}
		}, _processService, TimeSpan.Zero, TimeSpan.FromMilliseconds(500.0));
	}
}
