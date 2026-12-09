using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Threading;
using Ao.Lang.Runtime;
using CMS.Supervisor.Models;
using CMS.Supervisor.ProcessRunners;
using CMS.Supervisor.Services;
using CMS.Supervisor.Utils;
using CMS.Supervisor.Views.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Win32;
using Ookii.Dialogs.Wpf;
using Quartz.Util;
using Wpf.Ui.Common;
using Wpf.Ui.Common.Interfaces;
using Wpf.Ui.Controls;
using Wpf.Ui.Controls.Interfaces;
using Wpf.Ui.Mvvm.Contracts;

namespace CMS.Supervisor.ViewModels;

public class ServerViewModel : ObservableObject, INavigationAware
{
	private bool _isInitialized;

	private ServerStartOptions _serverHostStartOptions;

	private readonly AppOptions _appOptions;

	private readonly ProcessService _processService;

	private readonly ProjectService _projectService;

	private readonly ISnackbarService _snackbarService;

	private readonly IDialogService _dialogService;

	private readonly AppDataRepository _appRepository;

	private readonly SemaphoreSlim _semaphoreSlim = new SemaphoreSlim(1);

	private readonly IConfiguration _configuration;

	private readonly ILogger _logger;

	private System.Threading.Timer? _processWatcherTimer;

	[ObservableProperty]
	private bool _isServerStarted;

	[ObservableProperty]
	private bool _isServerWaitting;

	[ObservableProperty]
	private int _port = 18000;

	[ObservableProperty]
	private bool _httpsEnabled;

	[ObservableProperty]
	private int _httpsPort = 18443;

	[ObservableProperty]
	private bool _showConsole;

	[ObservableProperty]
	private List<ProcessStatus> _processStatuses = new List<ProcessStatus>();

	[ObservableProperty]
	private TimeSpan _runningTimeSpan = TimeSpan.Zero;

	[ObservableProperty]
	private string _runningStatus = string.Empty;

	[ObservableProperty]
	private bool _needStartupProject;

	private ProjectInfo _startupProject;

	[ObservableProperty]
	private ServerDatabaseAppliedConfig _dbAppliedConfig;

	[ObservableProperty]
	private List<Tuple<ServerDatabaseType, string>> _dbTypes = new List<Tuple<ServerDatabaseType, string>>();

	[ObservableProperty]
	private List<Tuple<ServerDataBaseAppliedType, string>> _appliedTypes = new List<Tuple<ServerDataBaseAppliedType, string>>();

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? startCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? stopCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? restartCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand<string>? copyUrlCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? baseSettingTestCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? baseSettingApplyCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? projectSetCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? projectUpdateCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? projectBackupCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? projectRestoreCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? changeDatabaseTypeCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand<object>? databaseSettingTestCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand<object>? databaseSettingApplyCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? pathModifyCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? installNowCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? clearCacheCommand;

	public string ProjectId
	{
		get
		{
			return _startupProject.Id;
		}
		set
		{
			_startupProject.Id = value;
			this.OnPropertyChanged("ProjectId");
		}
	}

	public string ProjectName
	{
		get
		{
			return _startupProject.Name;
		}
		set
		{
			_startupProject.Name = value;
			this.OnPropertyChanged("ProjectName");
		}
	}

	public string ProjectPath
	{
		get
		{
			return _startupProject.Path;
		}
		set
		{
			_startupProject.Path = value;
			this.OnPropertyChanged("ProjectPath");
		}
	}

	public string ProjectVersion
	{
		get
		{
			return _startupProject.Version;
		}
		set
		{
			_startupProject.Version = value;
			this.OnPropertyChanged("ProjectVersion");
		}
	}

	public PasswordBox? DbPasswordBox { get; set; }

	public PasswordBox? DefaultDbPasswordBox { get; set; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsServerStarted
	{
		get
		{
			return _isServerStarted;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isServerStarted, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsServerStarted);
				_isServerStarted = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsServerStarted);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsServerWaitting
	{
		get
		{
			return _isServerWaitting;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isServerWaitting, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsServerWaitting);
				_isServerWaitting = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsServerWaitting);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public int Port
	{
		get
		{
			return _port;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_port, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Port);
				_port = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Port);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HttpsEnabled
	{
		get
		{
			return _httpsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_httpsEnabled, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HttpsEnabled);
				_httpsEnabled = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HttpsEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public int HttpsPort
	{
		get
		{
			return _httpsPort;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_httpsPort, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HttpsPort);
				_httpsPort = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HttpsPort);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowConsole
	{
		get
		{
			return _showConsole;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_showConsole, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowConsole);
				_showConsole = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowConsole);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public List<ProcessStatus> ProcessStatuses
	{
		get
		{
			return _processStatuses;
		}
		[MemberNotNull("_processStatuses")]
		set
		{
			if (!EqualityComparer<List<ProcessStatus>>.Default.Equals(_processStatuses, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ProcessStatuses);
				_processStatuses = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ProcessStatuses);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public TimeSpan RunningTimeSpan
	{
		get
		{
			return _runningTimeSpan;
		}
		set
		{
			if (!EqualityComparer<TimeSpan>.Default.Equals(_runningTimeSpan, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RunningTimeSpan);
				_runningTimeSpan = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RunningTimeSpan);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string RunningStatus
	{
		get
		{
			return _runningStatus;
		}
		[MemberNotNull("_runningStatus")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_runningStatus, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RunningStatus);
				_runningStatus = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RunningStatus);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool NeedStartupProject
	{
		get
		{
			return _needStartupProject;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_needStartupProject, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NeedStartupProject);
				_needStartupProject = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NeedStartupProject);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public ServerDatabaseAppliedConfig DbAppliedConfig
	{
		get
		{
			return _dbAppliedConfig;
		}
		[MemberNotNull("_dbAppliedConfig")]
		set
		{
			if (!EqualityComparer<ServerDatabaseAppliedConfig>.Default.Equals(_dbAppliedConfig, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DbAppliedConfig);
				_dbAppliedConfig = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DbAppliedConfig);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public List<Tuple<ServerDatabaseType, string>> DbTypes
	{
		get
		{
			return _dbTypes;
		}
		[MemberNotNull("_dbTypes")]
		set
		{
			if (!EqualityComparer<List<Tuple<ServerDatabaseType, string>>>.Default.Equals(_dbTypes, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DbTypes);
				_dbTypes = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DbTypes);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public List<Tuple<ServerDataBaseAppliedType, string>> AppliedTypes
	{
		get
		{
			return _appliedTypes;
		}
		[MemberNotNull("_appliedTypes")]
		set
		{
			if (!EqualityComparer<List<Tuple<ServerDataBaseAppliedType, string>>>.Default.Equals(_appliedTypes, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AppliedTypes);
				_appliedTypes = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AppliedTypes);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand StartCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = startCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)OnStart);
				AsyncRelayCommand val2 = val;
				startCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand StopCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = stopCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)OnStop);
				AsyncRelayCommand val2 = val;
				stopCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand RestartCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = restartCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)OnRestart);
				AsyncRelayCommand val2 = val;
				restartCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand<string> CopyUrlCommand => (IAsyncRelayCommand<string>)(object)(copyUrlCommand ?? (copyUrlCommand = new AsyncRelayCommand<string>((Func<string, Task>)OnCopyUrl)));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand BaseSettingTestCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = baseSettingTestCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnBaseSettingTest);
				RelayCommand val2 = val;
				baseSettingTestCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand BaseSettingApplyCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = baseSettingApplyCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnBaseSettingApply);
				RelayCommand val2 = val;
				baseSettingApplyCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ProjectSetCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = projectSetCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnProjectSet);
				RelayCommand val2 = val;
				projectSetCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ProjectUpdateCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = projectUpdateCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnProjectUpdate);
				RelayCommand val2 = val;
				projectUpdateCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ProjectBackupCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = projectBackupCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)OnProjectBackup);
				AsyncRelayCommand val2 = val;
				projectBackupCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ProjectRestoreCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = projectRestoreCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)OnProjectRestore);
				AsyncRelayCommand val2 = val;
				projectRestoreCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ChangeDatabaseTypeCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = changeDatabaseTypeCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnChangeDatabaseType);
				RelayCommand val2 = val;
				changeDatabaseTypeCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand<object> DatabaseSettingTestCommand => (IAsyncRelayCommand<object>)(object)(databaseSettingTestCommand ?? (databaseSettingTestCommand = new AsyncRelayCommand<object>((Func<object, Task>)OnDatabaseSettingTest)));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand<object> DatabaseSettingApplyCommand => (IRelayCommand<object>)(object)(databaseSettingApplyCommand ?? (databaseSettingApplyCommand = new RelayCommand<object>((Action<object>)OnDatabaseSettingApply)));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand PathModifyCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = pathModifyCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnPathModify);
				RelayCommand val2 = val;
				pathModifyCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand InstallNowCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = installNowCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)OnInstallNow);
				AsyncRelayCommand val2 = val;
				installNowCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ClearCacheCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = clearCacheCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnClearCache);
				RelayCommand val2 = val;
				clearCacheCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	public ServerViewModel(IOptions<AppOptions> options, IDialogService dialogService, ISnackbarService snackbarService, ProcessService processService, AppDataRepository appRepository, ProjectService projectService, IConfiguration configuration, ILogger<ServerViewModel> logger)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Invalid comparison between Unknown and I4
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		_appOptions = options.Value;
		_dialogService = dialogService;
		_snackbarService = snackbarService;
		_processService = processService;
		_projectService = projectService;
		_appRepository = appRepository;
		_needStartupProject = _processService.NeedStartupProject;
		_configuration = configuration;
		_logger = logger;
		ServerDataBaseAppliedType[] values = Enum.GetValues<ServerDataBaseAppliedType>();
		for (int i = 0; i < values.Length; i++)
		{
			ServerDataBaseAppliedType val = values[i];
			AppliedTypes.Add(new Tuple<ServerDataBaseAppliedType, string>(val, LanguageManager.Instance.Root[$"Server:Database:ServerDataBaseAppliedType:{val}:Title", Array.Empty<object>()] ?? ((object)val/*cast due to constrained. prefix*/).ToString()));
		}
		if ((int)_appOptions.Mode == 2)
		{
			AppliedTypes.RemoveAll((Tuple<ServerDataBaseAppliedType, string> e) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Invalid comparison between Unknown and I4
				return (int)e.Item1 == 0;
			});
		}
		ServerDatabaseType[] values2 = Enum.GetValues<ServerDatabaseType>();
		for (int i = 0; i < values2.Length; i++)
		{
			ServerDatabaseType val2 = values2[i];
			DbTypes.Add(new Tuple<ServerDatabaseType, string>(val2, LanguageManager.Instance.Root[$"Server:Database:ServerDatabaseType:{val2}", Array.Empty<object>()] ?? ((object)val2/*cast due to constrained. prefix*/).ToString()));
		}
	}

	public void OnNavigatedTo()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected Obj, but got Unknown
		InitializeViewModel();
		_serverHostStartOptions = AppDataRepositoryExtensions.GetServerStartOptions(_appRepository);
		Port = _serverHostStartOptions.Port;
		HttpsEnabled = _serverHostStartOptions.HttpsEnabled;
		HttpsPort = _serverHostStartOptions.HttpsPort;
		ShowConsole = _serverHostStartOptions.ShowConsole;
		_startupProject = _projectService.CurrentProject ?? new ProjectInfo();
		if (DbPasswordBox != null)
		{
			DbPasswordBox.Password = string.Empty;
		}
		if (DefaultDbPasswordBox != null)
		{
			DefaultDbPasswordBox.Password = string.Empty;
		}
		DbAppliedConfig = new ServerDatabaseAppliedConfig
		{
			Type = _serverHostStartOptions.DataBaseAppliedType.Value,
			DbConfig = (_serverHostStartOptions.CustomDatabaseConfig.IsEmpty() ? ServerDatabaseConfig.DefaultMySql : _serverHostStartOptions.CustomDatabaseConfig),
			MySqlInstallConfig = (_serverHostStartOptions.MySqlInstallConfig.IsEmpty() ? ServerDatabaseInstallConfig.Default : _serverHostStartOptions.MySqlInstallConfig)
		};
		ProjectInfo currentProject = _projectService.CurrentProject;
		if (currentProject != null)
		{
			ProjectId = currentProject.Id;
			ProjectName = currentProject.Name;
			ProjectPath = currentProject.Path;
			ProjectVersion = currentProject.Version;
		}
		IsServerStarted = _processService.Running;
		StartProcessWatcher();
	}

	public void OnNavigatedFrom()
	{
		StopProcessWatcher();
	}

	private void InitializeViewModel()
	{
		if (!_isInitialized)
		{
			InitProcessService();
			_isInitialized = true;
		}
	}

	private void InitProcessService()
	{
		_processService.Started += OnProcessStarted;
		_processService.Stopped += OnProcessStopped;
		_processService.Aborted += OnProcessAborted;
		_processService.Message += OnMessage;
		ProcessStatuses = _processService.ProcessRunners.Select((ProcessRunner x) => new ProcessStatus(x)).ToList();
	}

	private void StartProcessWatcher()
	{
		if (_processWatcherTimer != null)
		{
			return;
		}
		_processWatcherTimer = new System.Threading.Timer((object? o) =>
		{
			ProcessRunner val = null;
			foreach (ProcessStatus processStatus in ProcessStatuses)
			{
				processStatus.Update();
				val = processStatus.Runner;
			}
			if (_processService.Running)
			{
				RunningStatus = (IsServerWaitting ? LanguageManager.Instance.Root["Server:MainInfo:RunningStatusType:Stopping", Array.Empty<object>()] : LanguageManager.Instance.Root["Server:MainInfo:RunningStatusType:Started", Array.Empty<object>()]);
				if (val != null && val.Process != null)
				{
					RunningTimeSpan = TimeSpan.FromSeconds((int)(DateTime.Now - val.Process.StartTime).TotalSeconds);
				}
			}
			else
			{
				RunningStatus = (IsServerWaitting ? LanguageManager.Instance.Root["Server:MainInfo:RunningStatusType:Starting", Array.Empty<object>()] : LanguageManager.Instance.Root["Server:MainInfo:RunningStatusType:Stopped", Array.Empty<object>()]);
				RunningTimeSpan = TimeSpan.Zero;
			}
		}, null, TimeSpan.Zero, TimeSpan.FromSeconds(1.0));
	}

	private void StopProcessWatcher()
	{
		if (_processWatcherTimer != null)
		{
			_processWatcherTimer.Dispose();
			_processWatcherTimer = null;
		}
	}

	[RelayCommand]
	private async Task OnStart()
	{
		if (CheckRun())
		{
			IsServerWaitting = true;
			try
			{
				await _processService.StartAsync((CancellationToken?)null);
			}
			catch (Exception ex)
			{
				_snackbarService.Show(LanguageManager.Instance.Root["Server:Message:StartupFailed", Array.Empty<object>()], ex.Message);
				await OnStopAction();
				return;
			}
			IsServerWaitting = false;
			IsServerStarted = true;
		}
	}

	[RelayCommand]
	private async Task OnStop()
	{
		if (new ConfirmView(LanguageManager.Instance.Root["Confirm:Stopping:Title", Array.Empty<object>()], LanguageManager.Instance.Root["Confirm:Stopping:Content", Array.Empty<object>()]).ShowDialog() == true)
		{
			await OnStopAction();
		}
	}

	private async Task OnStopAction()
	{
		IsServerWaitting = true;
		await Task.Run(() =>
		{
			_processService.Stop();
		});
		IsServerWaitting = false;
		IsServerStarted = false;
	}

	[RelayCommand]
	private async Task OnRestart()
	{
		if (new ConfirmView(LanguageManager.Instance.Root["Confirm:Stopping:Title", Array.Empty<object>()], LanguageManager.Instance.Root["Confirm:Stopping:Content", Array.Empty<object>()]).ShowDialog() == true)
		{
			await OnStopAction();
			await Task.Delay(1000);
			await OnStart();
			_snackbarService.Show(LanguageManager.Instance.Root["App:Title", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:RestartCompleted", Array.Empty<object>()]);
		}
	}

	[RelayCommand]
	private async Task OnCopyUrl(string url)
	{
		bool flag = _semaphoreSlim.CurrentCount == 0;
		if (!flag)
		{
			flag = !(await _semaphoreSlim.WaitAsync(1000));
		}
		if (flag)
		{
			return;
		}
		try
		{
			System.Windows.Clipboard.SetText(url);
			_snackbarService.Show(LanguageManager.Instance.Root["Server:MainInfo:Address", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:SuccessfullyCopied", Array.Empty<object>()]);
		}
		catch (Exception)
		{
		}
		finally
		{
			_semaphoreSlim.Release();
		}
	}

	private bool CheckRun()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		ServerStartOptions serverStartOptions = AppDataRepositoryExtensions.GetServerStartOptions(_appRepository);
		(bool, string) tuple = _processService.CheckStartOptions(_serverHostStartOptions, (int)_appOptions.Mode == 1 && serverStartOptions.IsExperienceEnvironment);
		if (!tuple.Item1)
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Server:Settings", Array.Empty<object>()], tuple.Item2, (SymbolRegular)62450);
		}
		return tuple.Item1;
	}

	private void OnProcessStarted()
	{
		((DispatcherObject)System.Windows.Application.Current).Dispatcher.Invoke((Action)(() =>
		{
			_snackbarService.Show(LanguageManager.Instance.Root["App:Title", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:StartupSuccess", Array.Empty<object>()]);
		}));
		IsServerStarted = true;
	}

	private void OnProcessStopped()
	{
		IsServerStarted = false;
	}

	private void OnProcessAborted()
	{
		((DispatcherObject)System.Windows.Application.Current).Dispatcher.Invoke((Action)(() =>
		{
			_snackbarService.Show(LanguageManager.Instance.Root["App:Title", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:Abort", Array.Empty<object>()], (SymbolRegular)62450);
		}));
		IsServerStarted = false;
	}

	private void OnMessage(string message)
	{
		((DispatcherObject)System.Windows.Application.Current).Dispatcher.Invoke((Action)(() =>
		{
			_snackbarService.Show(LanguageManager.Instance.Root["App:Title", Array.Empty<object>()], message);
		}));
	}

	[RelayCommand]
	private void OnBaseSettingTest()
	{
		if (CheckHelper.PortInUse(Port) || (HttpsEnabled && CheckHelper.PortInUse(HttpsPort)))
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Server:Settings", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:PortInUse", Array.Empty<object>()], (SymbolRegular)62450);
		}
		else
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Server:Settings", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:PortNotInUse", Array.Empty<object>()]);
		}
	}

	[RelayCommand]
	private void OnBaseSettingApply()
	{
		_serverHostStartOptions.Port = Port;
		_serverHostStartOptions.HttpsEnabled = HttpsEnabled;
		_serverHostStartOptions.HttpsPort = HttpsPort;
		_serverHostStartOptions.ShowConsole = ShowConsole;
		SaveOptionToDb();
	}

	[RelayCommand]
	private void OnProjectSet()
	{
		Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
		openFileDialog.Multiselect = false;
		openFileDialog.Title = LanguageManager.Instance.Root["Server:Project:Set", Array.Empty<object>()];
		openFileDialog.Filter = "Project files (*.cmsproj)|*.cmsproj|All files (*.*)|*.*";
		bool? flag = openFileDialog.ShowDialog();
		if (!flag.HasValue || !flag.Value)
		{
			return;
		}
		string fileName = openFileDialog.FileName;
		if (!File.Exists(fileName))
		{
			return;
		}
		ProjectInfo val = SQLiteProjectReader.ReadInfo(fileName);
		if (!string.IsNullOrWhiteSpace(val.Id))
		{
			if (val.Version != VersionHelper.GetVersionFromAssembly())
			{
				_snackbarService.Show(LanguageManager.Instance.Root["Server:Settings", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:ProjectFileVersionNotMatch", Array.Empty<object>()]);
				return;
			}
			_projectService.AddProject(val.Name, val);
			_projectService.SetCurrentProject(val.Id);
			ProjectInfo project = _projectService.GetProject(val.Id);
			ProjectId = project.Id;
			ProjectName = project.Name;
			ProjectPath = project.Path;
			ProjectVersion = project.Version;
		}
	}

	[RelayCommand]
	private void OnProjectUpdate()
	{
		if (string.IsNullOrWhiteSpace(ProjectId) || !File.Exists(ProjectPath))
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Server:Settings", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:UsedProjectNotExist", Array.Empty<object>()]);
		}
		Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
		openFileDialog.Multiselect = false;
		openFileDialog.Title = LanguageManager.Instance.Root["Server:Project:Update", Array.Empty<object>()];
		openFileDialog.Filter = "Project files (*.cmsproj)|*.cmsproj|All files (*.*)|*.*";
		bool? flag = openFileDialog.ShowDialog();
		if (!flag.HasValue || !flag.Value)
		{
			return;
		}
		string fileName = openFileDialog.FileName;
		if (!File.Exists(fileName))
		{
			return;
		}
		ProjectInfo val = SQLiteProjectReader.ReadInfo(fileName);
		if (string.IsNullOrWhiteSpace(val.Id))
		{
			return;
		}
		if (val.Version != VersionHelper.GetVersionFromAssembly())
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Server:Settings", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:ProjectFileVersionNotMatch", Array.Empty<object>()]);
			return;
		}
		string text = Path.Combine("temp", Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(text);
		string text2 = Path.Combine(text, Path.GetFileName(fileName));
		File.Copy(fileName, text2);
		if (!SQLiteProjectReader.UpdateInfo(text2, "Id", ProjectId))
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Server:Settings", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:UpdateFailed", Array.Empty<object>()]);
			return;
		}
		File.Copy(text2, ProjectPath, overwrite: true);
		ProjectVersion = val.Version;
		_snackbarService.Show(LanguageManager.Instance.Root["Server:Settings", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:UpdateSucceeded", Array.Empty<object>()]);
	}

	[RelayCommand]
	private async Task OnProjectBackup()
	{
		if (!CheckRun())
		{
			return;
		}
		VistaFolderBrowserDialog val = new VistaFolderBrowserDialog();
		val.Multiselect = false;
		val.UseDescriptionForTitle = true;
		val.Description = LanguageManager.Instance.Root["Server:Project:Backup", Array.Empty<object>()];
		bool? flag = val.ShowDialog();
		if (flag.HasValue && flag.Value)
		{
			string selectedPath = val.SelectedPath;
			if (!Directory.Exists(selectedPath))
			{
				Directory.CreateDirectory(selectedPath);
			}
			if (await _processService.BackupProjectAsync(selectedPath))
			{
				_snackbarService.Show(LanguageManager.Instance.Root["Server:Settings", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:BackupSucceeded", Array.Empty<object>()]);
			}
			else
			{
				_snackbarService.Show(LanguageManager.Instance.Root["Server:Settings", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:BackupFailed", Array.Empty<object>()]);
			}
		}
	}

	[RelayCommand]
	private async Task OnProjectRestore()
	{
		if (!CheckRun())
		{
			return;
		}
		Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
		openFileDialog.Multiselect = false;
		openFileDialog.CheckFileExists = true;
		openFileDialog.Title = LanguageManager.Instance.Root["Server:Project:Restore", Array.Empty<object>()];
		openFileDialog.Filter = "Backup files (*.cmsbak)|*.cmsbak|All files (*.*)|*.*";
		bool? flag = openFileDialog.ShowDialog();
		if (!flag.HasValue || !flag.Value)
		{
			return;
		}
		string backupFilePath = openFileDialog.FileName;
		string text = Path.Combine(AppContext.BaseDirectory, "temp", Guid.NewGuid().ToString("N"));
		try
		{
			Directory.CreateDirectory(text);
			ZipFile.ExtractToDirectory(backupFilePath, text);
		}
		catch (Exception)
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Server:Settings", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:RestoreFailed", Array.Empty<object>()]);
			return;
		}
		string text2 = Directory.GetFiles(text, "*.cmsproj", SearchOption.TopDirectoryOnly).FirstOrDefault();
		if (text2 == null)
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Server:Settings", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:RestoreFailed", Array.Empty<object>()]);
			return;
		}
		ProjectInfo val = SQLiteProjectReader.ReadInfo(text2);
		if (string.IsNullOrWhiteSpace(val.Id))
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Server:Settings", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:RestoreFailed", Array.Empty<object>()]);
			return;
		}
		if (val.Id != ProjectId)
		{
			IDialogControl dialog = _dialogService.GetDialogControl();
			dialog.ButtonLeftName = LanguageManager.Instance.Root["App:Yes", Array.Empty<object>()];
			dialog.ButtonRightName = LanguageManager.Instance.Root["App:No", Array.Empty<object>()];
			var val2 = await dialog.ShowAndWaitAsync(LanguageManager.Instance.Root["Server:Settings", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:RestoreProjectNotMatch", Array.Empty<object>()]);
			dialog.Hide();
			if ((int)val2 != 1)
			{
				return;
			}
		}
		if (await _processService.RestoreProjectAsync(backupFilePath))
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Server:Settings", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:RestoreSucceeded", Array.Empty<object>()]);
		}
		else
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Server:Settings", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:RestoreFailed", Array.Empty<object>()]);
		}
	}

	[RelayCommand]
	private void OnChangeDatabaseType()
	{
		ServerDatabaseConfig val = DbAppliedConfig.DbConfig.GetDefault();
		DbAppliedConfig.DbConfig.Host = val.Host;
		DbAppliedConfig.DbConfig.Port = val.Port;
		DbAppliedConfig.DbConfig.User = val.User;
		DbAppliedConfig.DbConfig.Password = val.Password;
		this.OnPropertyChanged("DbAppliedConfig");
	}

	[RelayCommand]
	private async Task OnDatabaseSettingTest(object parameter)
	{
		string password = ((PasswordBox)((parameter is PasswordBox) ? parameter : null)).Password;
		ServerDataBaseAppliedType type = DbAppliedConfig.Type;
		ServerDatabaseConfig val;
		if ((int)type == 1)
		{
			val = DbAppliedConfig.MySqlInstallConfig.Convert();
		}
		else
		{
			val = (((int)type != 2) ? new ServerDatabaseConfig() : new ServerDatabaseConfig
			{
				Type = DbAppliedConfig.DbConfig.Type,
				Host = DbAppliedConfig.DbConfig.Host,
				Port = DbAppliedConfig.DbConfig.Port,
				User = DbAppliedConfig.DbConfig.User,
				Password = password
			});
		}
		ServerDatabaseConfig config = val;
		if (!(await Task.Run(() => CheckHelper.TestDbConnect(_configuration, config, _logger))))
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Server:Settings", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:DbConnectFailed", Array.Empty<object>()], (SymbolRegular)62450);
			return;
		}
		string error = string.Empty;
		if (!(await Task.Run(() => CheckHelper.CheckDbVersion(_configuration, config, _logger, out error))))
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Server:Settings", Array.Empty<object>()], error, (SymbolRegular)62450);
		}
		else
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Server:Settings", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:DbConnectSuccess", Array.Empty<object>()]);
		}
	}

	[RelayCommand]
	private void OnDatabaseSettingApply(object parameter)
	{
		OnDatabaseSettingApply(parameter, showToolTips: true);
	}

	private void OnDatabaseSettingApply(object parameter, bool showToolTips)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected I4, but got Unknown
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		_serverHostStartOptions.DataBaseAppliedType = DbAppliedConfig.Type;
		ServerDatabaseAppliedConfig dbAppliedConfig = DbAppliedConfig;
		switch (dbAppliedConfig?.Type)
		{
		case (ServerDataBaseAppliedType)1L:
			_serverHostStartOptions.MySqlInstallConfig.Path = DbAppliedConfig.MySqlInstallConfig.Path;
			_serverHostStartOptions.MySqlInstallConfig.Port = DbAppliedConfig.MySqlInstallConfig.Port;
			_serverHostStartOptions.MySqlInstallConfig.DefaultUser = DbAppliedConfig.MySqlInstallConfig.DefaultUser;
			_serverHostStartOptions.MySqlInstallConfig.DefaultPassword = DefaultDbPasswordBox.Password;
			break;
		case (ServerDataBaseAppliedType)2L:
			if (DbAppliedConfig.DbConfig.IsEmpty())
			{
				return;
			}
			_serverHostStartOptions.CustomDatabaseConfig.Type = DbAppliedConfig.DbConfig.Type;
			_serverHostStartOptions.CustomDatabaseConfig.Host = DbAppliedConfig.DbConfig.Host;
			_serverHostStartOptions.CustomDatabaseConfig.Port = DbAppliedConfig.DbConfig.Port;
			_serverHostStartOptions.CustomDatabaseConfig.User = DbAppliedConfig.DbConfig.User;
			_serverHostStartOptions.CustomDatabaseConfig.Password = DbPasswordBox.Password;
			break;
		}
		SaveOptionToDb(showToolTips);
		ContainerViewModel.Current.EnableTrialTips = _serverHostStartOptions.IsExperienceEnvironment;
	}

	[RelayCommand]
	private void OnPathModify()
	{
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			DbAppliedConfig.MySqlInstallConfig.Path = folderBrowserDialog.SelectedPath;
			this.OnPropertyChanged("DbAppliedConfig");
		}
	}

	[RelayCommand]
	private async Task OnInstallNow()
	{
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		Process process = null;
		InstallMySQLHelper installHelper = new InstallMySQLHelper(DbAppliedConfig.MySqlInstallConfig, process, cancellationTokenSource, _logger);
		if (!installHelper.Validate(out string error))
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Server:Database:Intro", Array.Empty<object>()], error, (SymbolRegular)62450);
			return;
		}
		ProgressViewModel progressViewModel = new ProgressViewModel
		{
			Title = LanguageManager.Instance.Root["Server:Database:InstallMySQL", Array.Empty<object>()]
		};
		ProgressView progressView = new ProgressView(progressViewModel, () =>
		{
			Process process2 = process;
			if (process2 == null || !process2.HasExited)
			{
				installHelper.RollBackInstallMySQL();
			}
		});
		((Window)(object)progressView).Owner = System.Windows.Application.Current.MainWindow;
		((Window)(object)progressView).Show();
		error = await installHelper.InstallAsync(progressViewModel);
		if (StringExtensions.IsNullOrWhiteSpace(error))
		{
			OnDatabaseSettingApply(null, showToolTips: false);
			this.OnPropertyChanged("DbAppliedConfig");
			_snackbarService.Show(LanguageManager.Instance.Root["Server:Database:Intro", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:MySQLInstallSuccessed", Array.Empty<object>()]);
		}
		else
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Server:Database:Intro", Array.Empty<object>()], error, (SymbolRegular)62450);
		}
	}

	[RelayCommand]
	private void OnClearCache()
	{
		if (_processService != null && _processService.Running)
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Server:MainInfo:RunningMaintenance:DesktopClientCache", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:ClearCacheNotAllow", Array.Empty<object>()]);
			return;
		}
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "cms2", "Cache", "Cache_Data");
			_logger.LogInformation("Clear cache directory:" + text);
			if (Directory.Exists(text))
			{
				Directory.Delete(text, recursive: true);
			}
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Clear cache");
			_snackbarService.Show(LanguageManager.Instance.Root["Server:Message:ClearCacheFailed", Array.Empty<object>()], ex.Message);
			return;
		}
		_snackbarService.Show(LanguageManager.Instance.Root["Server:MainInfo:RunningMaintenance:ClearCache", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:ClearCacheSuccess", Array.Empty<object>()]);
	}

	private void SaveOptionToDb(bool showTips = true)
	{
		AppDataRepositoryExtensions.SaveServerStartOptions(_appRepository, _serverHostStartOptions);
		if (showTips)
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Server:Settings", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:ApplyComplete", Array.Empty<object>()]);
		}
	}
}
