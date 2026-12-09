using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Ao.Lang.Runtime;
using CMS.Supervisor.Api;
using CMS.Supervisor.Events;
using CMS.Supervisor.Events.Settings;
using CMS.Supervisor.Models;
using CMS.Supervisor.ProcessRunners;
using CMS.Supervisor.Services;
using CMS.Supervisor.Utils;
using CMS.Supervisor.Views.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Diagnostics.Helpers;
using Diagnostics.Helpers.DotNetHeapDump;
using Microsoft.Diagnostics.NETCore.Client;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Win32;
using Wpf.Ui.Appearance;
using Wpf.Ui.Common.Interfaces;
using Wpf.Ui.Mvvm.Contracts;

using ThemeChangedEvent = CMS.Supervisor.Events.Settings.ThemeChangedEvent;

namespace CMS.Supervisor.ViewModels;

public class SettingsViewModel : ObservableObject, INavigationAware
{
	private static readonly HttpClient client = new HttpClient();

	private bool _isInitialized;

	private readonly AppOptions _appOptions;

	private readonly AppDataRepository _appDataRepository;

	private readonly FilebeatProcessRunner _filebeatRunner;

	private readonly ISnackbarService _snackbarService;

	private readonly SettingsService _settingsService;

	private readonly IServiceScopeFactory _serviceScopeFactory;

	private readonly ILogger _logger;

	private AppUserOptions _appUserOptions;

	private readonly IConfiguration _configuration;

	[ObservableProperty]
	private bool canModify;

	[ObservableProperty]
	private bool _isVision;

	[ObservableProperty]
	private ThemeType _currentTheme;

	[ObservableProperty]
	private ThemeType[] _themes = new ThemeType[2]
	{
		(ThemeType)1,
		(ThemeType)2
	};

	[ObservableProperty]
	private bool isEnablePassword;

	[ObservableProperty]
	private bool isInputPasswordEnable;

	[ObservableProperty]
	private Visibility passwordTipsShow;

	[ObservableProperty]
	private string password;

	[ObservableProperty]
	private string ensurePassword;

	[ObservableProperty]
	private KeyValuePair<string, string>? _currentLang;

	[ObservableProperty]
	private string logSize;

	[ObservableProperty]
	private double logWidth;

	[ObservableProperty]
	private Dictionary<string, string> _langs = LangConsts.GetSupportedLangs().ToDictionary((string x) => x, (string x) => CultureInfo.GetCultureInfo(x).NativeName);

	[ObservableProperty]
	private Visibility trackerVisibility;

	[ObservableProperty]
	private bool withDump;

	[ObservableProperty]
	private int withTrackSecond;

	[ObservableProperty]
	private Visibility olfVisibility = Visibility.Collapsed;

	[ObservableProperty]
	private Visibility olfButtonVisibility;

	private readonly ProcessService _processService;

	private bool _enableAutoStart;

	private bool _enableStartInTray;

	private bool _enableAutoExit;

	private SettingModel _clientStartOptions = new SettingModel();

	private bool _enableShowBlockError;

	private bool _enableFullWindow;

	private bool _enableFullAllWindow;

	private bool _enableMenuBar;

	private bool _disableUserSelect;

	private ProcessServiceOptions _processServiceOptions = new ProcessServiceOptions();

	private bool _enableProcessAutoStart;

	private bool _enableProcessAutoRestart;

	private bool _useProcessClient;

	private bool _enableUpdate;

	private bool _enableRemoteAutoStart;

	private AnalyzeOptions _analyzeOptions = new AnalyzeOptions();

	private bool _shareAnalyzeData;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? saveSecureCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? cleanLogCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? olfCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? stopOlfCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? flushTrackCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? dumpProcessCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? gcDumpCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? stackCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? goOlfFolderCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? cleanOlfFolderCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? openOLFWebCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? trackCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? changeThemeCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? changeLangCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? displaySettingCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? clickSoundSettingCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? loginSettingCommand;

	public bool EnableAutoStart
	{
		get
		{
			return _enableAutoStart;
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			AutoStartTool.SetAutoStart(value, AppConsts.GetAppName(_appOptions.Mode), false);
			this.SetProperty<bool>(ref _enableAutoStart, value, "EnableAutoStart");
		}
	}

	public bool EnableStartInTray
	{
		get
		{
			return _enableStartInTray;
		}
		set
		{
			if (_appUserOptions.StartInTray != value)
			{
				_appUserOptions.StartInTray = value;
				AppDataRepositoryExtensions.SaveAppUserOptions(_appDataRepository, _appUserOptions);
			}
			this.SetProperty<bool>(ref _enableStartInTray, value, "EnableStartInTray");
		}
	}

	public bool EnableAutoExit
	{
		get
		{
			return _enableAutoExit;
		}
		set
		{
			if (_appUserOptions.AutoExit != value)
			{
				_appUserOptions.AutoExit = value;
				AppDataRepositoryExtensions.SaveAppUserOptions(_appDataRepository, _appUserOptions);
			}
			this.SetProperty<bool>(ref _enableAutoExit, value, "EnableAutoExit");
		}
	}

	public bool EnableShowBlockError
	{
		get
		{
			return _enableShowBlockError;
		}
		set
		{
			if (_clientStartOptions.IsShowBlockError != value)
			{
				_clientStartOptions.IsShowBlockError = value;
				_settingsService.SetAll(_clientStartOptions);
			}
			this.SetProperty<bool>(ref _enableShowBlockError, value, "EnableShowBlockError");
		}
	}

	public bool EnableFullWindow
	{
		get
		{
			return _enableFullWindow;
		}
		set
		{
			if (_clientStartOptions.IsFullScreen != value)
			{
				_clientStartOptions.IsFullScreen = value;
				_settingsService.SetAll(_clientStartOptions);
			}
			this.SetProperty<bool>(ref _enableFullWindow, value, "EnableFullWindow");
		}
	}

	public bool EnableFullAllWindow
	{
		get
		{
			return _enableFullAllWindow;
		}
		set
		{
			if (_clientStartOptions.IsFullAllWindow != value)
			{
				_clientStartOptions.IsFullAllWindow = value;
				_settingsService.SetAll(_clientStartOptions);
			}
			this.SetProperty<bool>(ref _enableFullAllWindow, value, "EnableFullAllWindow");
		}
	}

	public bool EnableMenuBar
	{
		get
		{
			return _enableMenuBar;
		}
		set
		{
			if (_clientStartOptions.IsMenu != value)
			{
				_clientStartOptions.IsMenu = value;
				_settingsService.SetAll(_clientStartOptions);
			}
			this.SetProperty<bool>(ref _enableMenuBar, value, "EnableMenuBar");
		}
	}

	public bool DisableUserSelect
	{
		get
		{
			return _disableUserSelect;
		}
		set
		{
			if (_clientStartOptions.UserSelectDisabled != value)
			{
				_clientStartOptions.UserSelectDisabled = value;
				_settingsService.SetAll(_clientStartOptions);
			}
			this.SetProperty<bool>(ref _disableUserSelect, value, "DisableUserSelect");
		}
	}

	public bool EnableProcessAutoStart
	{
		get
		{
			return _enableProcessAutoStart;
		}
		set
		{
			if (_processServiceOptions.AutoStart != value)
			{
				_processServiceOptions.AutoStart = value;
				AppDataRepositoryExtensions.SaveProcessServiceOptions(_appDataRepository, _processServiceOptions);
			}
			this.SetProperty<bool>(ref _enableProcessAutoStart, value, "EnableProcessAutoStart");
		}
	}

	public bool EnableProcessAutoRestart
	{
		get
		{
			return _enableProcessAutoRestart;
		}
		set
		{
			if (_processServiceOptions.AutoRestart != value)
			{
				_processServiceOptions.AutoRestart = value;
				AppDataRepositoryExtensions.SaveProcessServiceOptions(_appDataRepository, _processServiceOptions);
			}
			this.SetProperty<bool>(ref _enableProcessAutoRestart, value, "EnableProcessAutoRestart");
		}
	}

	public bool UseProcessClient
	{
		get
		{
			return _useProcessClient;
		}
		set
		{
			if (_processServiceOptions.UseClient != value)
			{
				_processServiceOptions.UseClient = value;
				AppDataRepositoryExtensions.SaveProcessServiceOptions(_appDataRepository, _processServiceOptions);
			}
			this.SetProperty<bool>(ref _useProcessClient, value, "UseProcessClient");
		}
	}

	public bool EnableUpdate
	{
		get
		{
			return _enableUpdate;
		}
		set
		{
			if (_processServiceOptions.EnableUpdate != value)
			{
				_processServiceOptions.EnableUpdate = value;
				AppDataRepositoryExtensions.SaveProcessServiceOptions(_appDataRepository, _processServiceOptions);
			}
			this.SetProperty<bool>(ref _enableUpdate, value, "EnableUpdate");
		}
	}

	public bool EnableRemoteAutoStart
	{
		get
		{
			return _enableRemoteAutoStart;
		}
		set
		{
			if (_appUserOptions.RemoteAutoStart != value)
			{
				_appUserOptions.RemoteAutoStart = value;
				AppDataRepositoryExtensions.SaveAppUserOptions(_appDataRepository, _appUserOptions);
			}
			this.SetProperty<bool>(ref _enableRemoteAutoStart, value, "EnableRemoteAutoStart");
		}
	}

	public bool ShareAnalyzeData
	{
		get
		{
			return _shareAnalyzeData;
		}
		set
		{
			if (_analyzeOptions.ShareAnalyzeData != value)
			{
				OnChangeShareAnalyzeData(value);
				_analyzeOptions.ShareAnalyzeData = value;
				AppDataRepositoryExtensions.SaveAnalyzeOptions(_appDataRepository, _analyzeOptions);
			}
			this.SetProperty<bool>(ref _shareAnalyzeData, value, "ShareAnalyzeData");
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool CanModify
	{
		get
		{
			return canModify;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(canModify, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanModify);
				canModify = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanModify);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsVision
	{
		get
		{
			return _isVision;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isVision, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsVision);
				_isVision = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsVision);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public ThemeType CurrentTheme
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _currentTheme;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			if (!EqualityComparer<ThemeType>.Default.Equals(_currentTheme, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentTheme);
				_currentTheme = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentTheme);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public ThemeType[] Themes
	{
		get
		{
			return _themes;
		}
		[MemberNotNull("_themes")]
		set
		{
			if (!EqualityComparer<ThemeType[]>.Default.Equals(_themes, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Themes);
				_themes = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Themes);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsEnablePassword
	{
		get
		{
			return isEnablePassword;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(isEnablePassword, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsEnablePassword);
				isEnablePassword = value;
				OnIsEnablePasswordChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsEnablePassword);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsInputPasswordEnable
	{
		get
		{
			return isInputPasswordEnable;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(isInputPasswordEnable, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsInputPasswordEnable);
				isInputPasswordEnable = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsInputPasswordEnable);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility PasswordTipsShow
	{
		get
		{
			return passwordTipsShow;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(passwordTipsShow, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PasswordTipsShow);
				passwordTipsShow = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PasswordTipsShow);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string Password
	{
		get
		{
			return password;
		}
		[MemberNotNull("password")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(password, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Password);
				password = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Password);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string EnsurePassword
	{
		get
		{
			return ensurePassword;
		}
		[MemberNotNull("ensurePassword")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(ensurePassword, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EnsurePassword);
				ensurePassword = value;
				OnEnsurePasswordChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EnsurePassword);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public KeyValuePair<string, string>? CurrentLang
	{
		get
		{
			return _currentLang;
		}
		set
		{
			if (!EqualityComparer<KeyValuePair<string, string>?>.Default.Equals(_currentLang, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentLang);
				_currentLang = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentLang);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string LogSize
	{
		get
		{
			return logSize;
		}
		[MemberNotNull("logSize")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(logSize, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LogSize);
				logSize = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LogSize);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public double LogWidth
	{
		get
		{
			return logWidth;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(logWidth, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LogWidth);
				logWidth = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LogWidth);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public Dictionary<string, string> Langs
	{
		get
		{
			return _langs;
		}
		[MemberNotNull("_langs")]
		set
		{
			if (!EqualityComparer<Dictionary<string, string>>.Default.Equals(_langs, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Langs);
				_langs = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Langs);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility TrackerVisibility
	{
		get
		{
			return trackerVisibility;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(trackerVisibility, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TrackerVisibility);
				trackerVisibility = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TrackerVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool WithDump
	{
		get
		{
			return withDump;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(withDump, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.WithDump);
				withDump = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WithDump);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public int WithTrackSecond
	{
		get
		{
			return withTrackSecond;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(withTrackSecond, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.WithTrackSecond);
				withTrackSecond = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WithTrackSecond);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility OlfVisibility
	{
		get
		{
			return olfVisibility;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(olfVisibility, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OlfVisibility);
				olfVisibility = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OlfVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility OlfButtonVisibility
	{
		get
		{
			return olfButtonVisibility;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(olfButtonVisibility, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OlfButtonVisibility);
				olfButtonVisibility = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OlfButtonVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand SaveSecureCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = saveSecureCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)SaveSecure);
				RelayCommand val2 = val;
				saveSecureCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand CleanLogCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = cleanLogCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)CleanLog);
				RelayCommand val2 = val;
				cleanLogCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand OlfCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = olfCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnOlf);
				RelayCommand val2 = val;
				olfCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand StopOlfCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = stopOlfCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnStopOlf);
				RelayCommand val2 = val;
				stopOlfCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand FlushTrackCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = flushTrackCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)OnFlushTrack);
				AsyncRelayCommand val2 = val;
				flushTrackCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand DumpProcessCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = dumpProcessCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnDumpProcess);
				RelayCommand val2 = val;
				dumpProcessCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand GcDumpCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = gcDumpCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)OnGcDump);
				AsyncRelayCommand val2 = val;
				gcDumpCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand StackCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = stackCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnStack);
				RelayCommand val2 = val;
				stackCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand GoOlfFolderCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = goOlfFolderCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnGoOlfFolder);
				RelayCommand val2 = val;
				goOlfFolderCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand CleanOlfFolderCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = cleanOlfFolderCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnCleanOlfFolder);
				RelayCommand val2 = val;
				cleanOlfFolderCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand OpenOLFWebCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = openOLFWebCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnOpenOLFWeb);
				RelayCommand val2 = val;
				openOLFWebCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand TrackCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = trackCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnTrack);
				RelayCommand val2 = val;
				trackCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ChangeThemeCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = changeThemeCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnChangeTheme);
				RelayCommand val2 = val;
				changeThemeCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ChangeLangCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = changeLangCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnChangeLang);
				RelayCommand val2 = val;
				changeLangCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand DisplaySettingCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = displaySettingCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnDisplaySetting);
				RelayCommand val2 = val;
				displaySettingCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ClickSoundSettingCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = clickSoundSettingCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnClickSoundSetting);
				RelayCommand val2 = val;
				clickSoundSettingCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand LoginSettingCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = loginSettingCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnLoginSetting);
				RelayCommand val2 = val;
				loginSettingCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	public event Action? NavigatedTo;

	public SettingsViewModel(IOptions<AppOptions> options, AppDataRepository appDataRepository, FilebeatProcessRunner filebeatProcessRunner, ISnackbarService snackbarService, SettingsService mulitiScreenService, IServiceScopeFactory serviceScopeFactory, ProcessService processService, IConfiguration configuration, ILogger<SettingsViewModel> logger)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		_appOptions = options.Value;
		_appDataRepository = appDataRepository;
		_filebeatRunner = filebeatProcessRunner;
		_snackbarService = snackbarService;
		_settingsService = mulitiScreenService;
		_processService = processService;
		_serviceScopeFactory = serviceScopeFactory;
		CanModify = !_processService.Running;
		_processService.RunningChanged += OnRunningChanged;
		PasswordTipsShow = Visibility.Collapsed;
		_configuration = configuration;
		_logger = logger;
	}

	private void OnRunningChanged(object? sender, bool e)
	{
		CanModify = !e;
	}

	[RelayCommand]
	private void SaveSecure()
	{
		if (IsEnablePassword && !string.IsNullOrWhiteSpace(Password))
		{
			string md5Hash = GetMd5Hash(Password);
			File.WriteAllText(AppConsts.AccessTokenFilePath, md5Hash);
			HashBearerHandler.StoredToken = md5Hash;
		}
		else if (File.Exists(AppConsts.AccessTokenFilePath))
		{
			File.Delete(AppConsts.AccessTokenFilePath);
			HashBearerHandler.StoredToken = null;
		}
	}

	private static string GetMd5Hash(string input)
	{
		using MD5 mD = MD5.Create();
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		byte[] array = mD.ComputeHash(bytes);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	public void OnNavigatedTo()
	{
		InitializeViewModel();
		if (IsVision)
		{
			SettingModel val = (_clientStartOptions = _settingsService.GetAll());
			EnableShowBlockError = val.IsShowBlockError;
			EnableFullWindow = val.IsFullScreen;
			EnableFullAllWindow = val.IsFullAllWindow;
			EnableMenuBar = val.IsMenu;
			DisableUserSelect = val.UserSelectDisabled;
		}
		IMessengerExtensions.Send<NavigatedEvent>((IMessenger)(object)WeakReferenceMessenger.Default, new NavigatedEvent("settings"));
		TrackHelper.OlfRunningChanged += OnOlfRunningChanged;
		NavigatedTo?.Invoke();
	}

	private void OnOlfRunningChanged(object? sender, bool e)
	{
		OlfVisibility = ((!e) ? Visibility.Collapsed : Visibility.Visible);
		OlfButtonVisibility = (e ? Visibility.Collapsed : Visibility.Visible);
	}

	public void OnNavigatedFrom()
	{
		TrackHelper.OlfRunningChanged -= OnOlfRunningChanged;
	}

	private void InitializeViewModel()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		_appUserOptions = AppDataRepositoryExtensions.GetAppUserOptions(_appDataRepository);
		IsVision = (int)_appOptions.Mode == 2;
		CurrentTheme = Theme.GetAppTheme();
		CurrentLang = Langs.FirstOrDefault((KeyValuePair<string, string> x) => x.Key == LanguageManager.Instance.CultureInfo.Name);
		EnableAutoStart = AutoStartTool.IsEnableAutoStart(AppConsts.GetAppName(_appOptions.Mode));
		ProcessServiceOptions val = (_processServiceOptions = AppDataRepositoryExtensions.GetProcessServiceOptions(_appDataRepository));
		EnableProcessAutoStart = val.AutoStart;
		EnableProcessAutoRestart = val.AutoRestart;
		UseProcessClient = val.UseClient;
		EnableUpdate = val.EnableUpdate;
		EnableRemoteAutoStart = _appUserOptions.RemoteAutoStart;
		EnableStartInTray = _appUserOptions.StartInTray;
		EnableAutoExit = _appUserOptions.AutoExit;
		ShareAnalyzeData = (_analyzeOptions = AppDataRepositoryExtensions.GetAnalyzeOptions(_appDataRepository)).ShareAnalyzeData;
		IsEnablePassword = File.Exists(AppConsts.AccessTokenFilePath);
		long directorySize = FileUtilHelper.GetDirectorySize(Path.Combine(AppContext.BaseDirectory, "logs"));
		LogSize = FileUtilHelper.FormatBytes(directorySize);
		LogWidth = (double)directorySize / (double)FileUtilHelper.GetDirectoryFreeSize(Path.Combine(AppContext.BaseDirectory, "logs")) * 600.0;
		bool value = _configuration.GetValue<bool>("Tracker:Enable");
		TrackerVisibility = ((!value) ? Visibility.Collapsed : Visibility.Visible);
		_isInitialized = true;
	}

	[RelayCommand]
	private void CleanLog()
	{
		FileUtilHelper.DeleteDirectory(Path.Combine(AppContext.BaseDirectory, "logs"));
		InitializeViewModel();
	}

	[RelayCommand]
	private void OnOlf()
	{
		TrackHelper.StartOLF();
	}

	[RelayCommand]
	private void OnStopOlf()
	{
		TrackHelper.StopOLF();
	}

	[RelayCommand]
	private async Task OnFlushTrack()
	{
		try
		{
			if (!App.AppServiceScope.ServiceProvider.GetRequiredService<ProcessService>().Running)
			{
				_snackbarService.Show(string.Empty, LanguageManager.Instance.Root["OLF:NotStart", Array.Empty<object>()]);
				return;
			}
			AppDataRepository requiredService = App.AppServiceScope.ServiceProvider.GetRequiredService<AppDataRepository>();
			string requestUri = $"http://127.0.0.1:{AppDataRepositoryExtensions.GetServerStartOptions(requiredService).Port}/api/v1/info/TraceFlush";
			using HttpResponseMessage httpResponseMessage = await client.GetAsync(requestUri);
			httpResponseMessage.EnsureSuccessStatusCode();
			_snackbarService.Show(string.Empty, LanguageManager.Instance.Root["OLF:FlushSucceed", Array.Empty<object>()]);
		}
		catch (Exception ex)
		{
			_snackbarService.Show(string.Empty, ex.Message);
		}
	}

	[RelayCommand]
	private void OnDumpProcess()
	{
		try
		{
			if (!App.AppServiceScope.ServiceProvider.GetRequiredService<ProcessService>().Running)
			{
				_snackbarService.Show(string.Empty, LanguageManager.Instance.Root["OLF:NotStart", Array.Empty<object>()]);
				return;
			}
			ServerProcessRunner requiredService = App.AppServiceScope.ServiceProvider.GetRequiredService<ServerProcessRunner>();
			string text = Path.Combine(Path.GetTempPath(), $"{((ProcessRunner)requiredService).Process.ProcessName}.{DateTime.Now:yyyyMMddHHmmss}.dump");
			DumpHelper.Dump(((ProcessRunner)requiredService).Process.Id, text);
			Process.Start("explorer.exe", "/e,/select," + text);
			_snackbarService.Show(string.Empty, LanguageManager.Instance.Root["OLF:DumpSucceed", Array.Empty<object>()]);
		}
		catch (Exception ex)
		{
			_snackbarService.Show(string.Empty, ex.Message);
		}
	}

	[RelayCommand]
	private async Task OnGcDump()
	{
		try
		{
			if (!App.AppServiceScope.ServiceProvider.GetRequiredService<ProcessService>().Running)
			{
				_snackbarService.Show(string.Empty, LanguageManager.Instance.Root["OLF:NotStart", Array.Empty<object>()]);
				return;
			}
			ServerProcessRunner requiredService = App.AppServiceScope.ServiceProvider.GetRequiredService<ServerProcessRunner>();
			string tmp = Path.Combine(Path.GetTempPath(), $"{((ProcessRunner)requiredService).Process.ProcessName}.{DateTime.Now:yyyyMMddHHmmss}.gcdump");
			StringBuilder sb = new StringBuilder();
			MemoryGraph val = default;
			if (GcDumpHelper.TryCollectMemoryGraph(((ProcessRunner)requiredService).Process.Id, 30, (TextWriter)new StringWriter(sb), out val, false, 50000, default(CancellationToken)))
			{
				using FileStream fs = File.Open(tmp, FileMode.Create);
				using StreamWriter sw = new StreamWriter(fs);
				await GcDumpHelper.WriteAsync(val, (TextWriter)sw);
			}
			Process.Start("explorer.exe", "/e,/select," + tmp);
			_snackbarService.Show(string.Empty, LanguageManager.Instance.Root["OLF:GcDumpSucceed", Array.Empty<object>()]);
		}
		catch (Exception ex)
		{
			_snackbarService.Show(string.Empty, ex.Message);
		}
	}

	[RelayCommand]
	private void OnStack()
	{
		try
		{
			if (!App.AppServiceScope.ServiceProvider.GetRequiredService<ProcessService>().Running)
			{
				_snackbarService.Show(string.Empty, LanguageManager.Instance.Root["OLF:NotStart", Array.Empty<object>()]);
				return;
			}
			ServerProcessRunner requiredService = App.AppServiceScope.ServiceProvider.GetRequiredService<ServerProcessRunner>();
			string text = Path.Combine(Path.GetTempPath(), $"{((ProcessRunner)requiredService).Process.ProcessName}.{DateTime.Now:yyyyMMddHHmmss}.stack");
			StackSnapshotCollection stackSnapshots = StackHelper.GetStackSnapshots(((ProcessRunner)requiredService).Process.Id);
			try
			{
				using (FileStream stream = File.Open(text, FileMode.Create))
				{
					using StreamWriter streamWriter = new StreamWriter(stream);
					streamWriter.WriteLine(((object)stackSnapshots).ToString());
				}
				Process.Start("explorer.exe", "/e,/select," + text);
				_snackbarService.Show(string.Empty, LanguageManager.Instance.Root["OLF:StackSucceed", Array.Empty<object>()]);
			}
			finally
			{
				((IDisposable)stackSnapshots)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			_snackbarService.Show(string.Empty, ex.Message);
		}
	}

	[RelayCommand]
	private void OnGoOlfFolder()
	{
		try
		{
			string arguments = Path.Combine(AppContext.BaseDirectory, "host", "traces");
			Process.Start("explorer.exe", arguments);
		}
		catch (Exception)
		{
		}
	}

	[RelayCommand]
	private void OnCleanOlfFolder()
	{
		try
		{
			foreach (string item in Directory.EnumerateFiles(Path.Combine(AppContext.BaseDirectory, "host", "traces"), "*"))
			{
				try
				{
					File.Delete(item);
				}
				catch (Exception)
				{
				}
			}
		}
		catch (Exception)
		{
		}
	}

	[RelayCommand]
	private void OnOpenOLFWeb()
	{
		try
		{
			Process.Start("explorer.exe", "http://127.0.0.1:19988");
		}
		catch (Exception)
		{
		}
	}

	[RelayCommand]
	private void OnTrack()
	{
		if (Process.GetProcessesByName("CMS.Host").Length == 0)
		{
			_snackbarService.Show(string.Empty, LanguageManager.Instance.Root["Tracker:ProcessNoStarted", Array.Empty<object>()]);
			return;
		}
		string text = $"{DateTime.Now:yyyy-MM-dd HHmmss}.zip";
		string text2 = Path.Combine(Path.GetTempPath(), text);
		TrackHelper.StartTrack(text2, WithDump, (int?)WithTrackSecond);
		if (!File.Exists(text2))
		{
			return;
		}
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			FileName = text
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		using FileStream fileStream = File.Open(text2, FileMode.Open);
		using FileStream destination = File.Open(saveFileDialog.FileName, FileMode.Create);
		fileStream.CopyTo(destination);
	}

	[RelayCommand]
	private void OnChangeTheme()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if ((int)CurrentTheme != 0)
		{
			Theme.Apply(CurrentTheme, (BackgroundType)3, true, false);
			IMessengerExtensions.Send<ThemeChangedEvent>((IMessenger)(object)WeakReferenceMessenger.Default, new ThemeChangedEvent(CurrentTheme));
		}
	}

	[RelayCommand]
	private void OnChangeLang()
	{
		if (CurrentLang.HasValue)
		{
			_appUserOptions.Language = CurrentLang.Value.Key;
			AppDataRepositoryExtensions.SaveAppUserOptions(_appDataRepository, _appUserOptions);
			LanguageManagerExtensions.SetCulture(LanguageManager.Instance, CurrentLang.Value.Key);
			CultureInfo.CurrentCulture = new CultureInfo(CurrentLang.Value.Key);
			IMessengerExtensions.Send<LangChangedEvent>((IMessenger)(object)WeakReferenceMessenger.Default, new LangChangedEvent(CurrentLang.Value.Key));
		}
	}

	[RelayCommand]
	private void OnDisplaySetting()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		AppDataRepository requiredService = App.AppServiceScope.ServiceProvider.GetRequiredService<AppDataRepository>();
		(bool, string) tuple = _processService.CheckStartOptions(AppDataRepositoryExtensions.GetServerStartOptions(requiredService), (int)_appOptions.Mode == 1 && AppDataRepositoryExtensions.GetServerStartOptions(requiredService).IsExperienceEnvironment);
		if (tuple.Item1)
		{
			((Window)(object)new MultiScreenView(new MultiScreenViewModel(_settingsService, _serviceScopeFactory))).ShowDialog();
		}
		else
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Setting:Setting", Array.Empty<object>()], tuple.Item2);
		}
	}

	[RelayCommand]
	private void OnClickSoundSetting()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		AppDataRepository requiredService = App.AppServiceScope.ServiceProvider.GetRequiredService<AppDataRepository>();
		(bool, string) tuple = _processService.CheckStartOptions(AppDataRepositoryExtensions.GetServerStartOptions(requiredService), (int)_appOptions.Mode == 1 && AppDataRepositoryExtensions.GetServerStartOptions(requiredService).IsExperienceEnvironment);
		if (tuple.Item1)
		{
			SettingsService requiredService2 = App.AppServiceScope.ServiceProvider.GetRequiredService<SettingsService>();
			SettingModel all = requiredService2.GetAll();
			bool? flag;
			if (all == null)
			{
				flag = null;
			}
			else
			{
				ClickSound clickSound = all.ClickSound;
				flag = ((clickSound != null) ? new bool?(clickSound.Enable) : ((bool?)null));
			}
			bool? flag2 = flag;
			bool valueOrDefault = flag2 == true;
			object selectedValue;
			if (all == null)
			{
				selectedValue = null;
			}
			else
			{
				ClickSound clickSound2 = all.ClickSound;
				selectedValue = ((clickSound2 != null) ? clickSound2.FileName : null);
			}
			ClickSoundView clickSoundView = new ClickSoundView(valueOrDefault, (string)selectedValue);
			if (clickSoundView.ShowDialog() == true)
			{
				if (all.ClickSound == null)
				{
					all.ClickSound = new ClickSound();
				}
				all.ClickSound.Enable = clickSoundView.IsEnableClickSound;
				all.ClickSound.FileName = clickSoundView.Value;
				requiredService2.SetAll(all);
			}
		}
		else
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Setting:Setting", Array.Empty<object>()], tuple.Item2);
		}
	}

	[RelayCommand]
	private void OnLoginSetting()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		AppDataRepository requiredService = ApiService.ServiceProvider.GetRequiredService<AppDataRepository>();
		(bool, string) tuple = _processService.CheckStartOptions(AppDataRepositoryExtensions.GetServerStartOptions(requiredService), (int)_appOptions.Mode == 1 && AppDataRepositoryExtensions.GetServerStartOptions(requiredService).IsExperienceEnvironment);
		if (tuple.Item1 || tuple.Item2 != LanguageManager.Instance.Root["Server:Message:UsedProjectNotExist", Array.Empty<object>()])
		{
			_ = ((Window)(object)new LoginSettingWindow(new LoginSettingViewModel(ApiService.ServiceProvider.GetRequiredService<SettingsService>()))).ShowDialog() == true;
		}
		else
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Setting:Setting", Array.Empty<object>()], tuple.Item2);
		}
	}

	private void OnChangeShareAnalyzeData(bool enable)
	{
		try
		{
			if (enable)
			{
				_filebeatRunner.SetStartInfo();
				((ProcessRunner)_filebeatRunner).Start(false);
			}
			else
			{
				((ProcessRunner)_filebeatRunner).Stop();
			}
		}
		catch (Exception ex)
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Setting:Setting", Array.Empty<object>()], ex.Message);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnIsEnablePasswordChanged(bool value)
	{
		IsInputPasswordEnable = value;
		if (!value)
		{
			SaveSecure();
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnEnsurePasswordChanged(string value)
	{
		if (!string.IsNullOrEmpty(value) && value == Password)
		{
			PasswordTipsShow = Visibility.Collapsed;
		}
		else
		{
			PasswordTipsShow = Visibility.Visible;
		}
	}
}
