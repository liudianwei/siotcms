using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Ao.Lang.Runtime;
using CMS.Supervisor.Api;
using CMS.Supervisor.Models;
using CMS.Supervisor.Utils;
using CMS.Supervisor.Views.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Win32;
using Quartz.Util;
using Wpf.Ui.Common;
using Wpf.Ui.Controls;
using Wpf.Ui.Mvvm.Contracts;

namespace CMS.Supervisor.ViewModels;

public class GuideControlViewModel : ObservableObject
{
	private AppDataRepository _appDataRepository;

	private readonly ISnackbarService _snackbarService;

	private readonly ILogger _logger;

	private readonly IConfiguration _configuration;

	private readonly AppOptions _appOptions;

	private bool _hasImportProject;

	private bool _hasRestoreProject;

	[ObservableProperty]
	private GuideStep _currentStep;

	[ObservableProperty]
	private List<DataBaseAppliedTypeInfo> _dataBaseAppliedTypeInfos = new List<DataBaseAppliedTypeInfo>();

	[ObservableProperty]
	private AppUserOptions _appUserOptions;

	[ObservableProperty]
	private AnalyzeOptions _analyzeOptions;

	[ObservableProperty]
	private ServerStartOptions _serverStartOptions;

	[ObservableProperty]
	private List<Tuple<ServerDatabaseType, string>> _dbTypes = new List<Tuple<ServerDatabaseType, string>>();

	[ObservableProperty]
	private ProgressViewModel _installProgess;

	[ObservableProperty]
	private string? _installError;

	[ObservableProperty]
	private string? _restoreError;

	[ObservableProperty]
	private StepInfo? _stepInfo;

	[ObservableProperty]
	private List<StepInfo> _stepInfos = new List<StepInfo>();

	[ObservableProperty]
	private bool _canJump = true;

	private bool _enableAutoStart;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? changeDatabaseTypeCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? changeDataBaseAppliedTypeCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? changeStepCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? nextCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? previousCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? skipCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? testCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? pathModifyCommand;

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

	public PasswordBox DbPasswordBox { get; set; }

	public PasswordBox DefaultDbPasswordBox { get; set; }

	public bool ShouldStart
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			if (!_hasImportProject)
			{
				return (int)_appOptions.Mode != 2;
			}
			return true;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public GuideStep CurrentStep
	{
		get
		{
			return _currentStep;
		}
		set
		{
			if (!EqualityComparer<GuideStep>.Default.Equals(_currentStep, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentStep);
				_currentStep = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentStep);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public List<DataBaseAppliedTypeInfo> DataBaseAppliedTypeInfos
	{
		get
		{
			return _dataBaseAppliedTypeInfos;
		}
		[MemberNotNull("_dataBaseAppliedTypeInfos")]
		set
		{
			if (!EqualityComparer<List<DataBaseAppliedTypeInfo>>.Default.Equals(_dataBaseAppliedTypeInfos, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DataBaseAppliedTypeInfos);
				_dataBaseAppliedTypeInfos = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DataBaseAppliedTypeInfos);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public AppUserOptions AppUserOptions
	{
		get
		{
			return _appUserOptions;
		}
		[MemberNotNull("_appUserOptions")]
		set
		{
			if (!EqualityComparer<AppUserOptions>.Default.Equals(_appUserOptions, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AppUserOptions);
				_appUserOptions = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AppUserOptions);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public AnalyzeOptions AnalyzeOptions
	{
		get
		{
			return _analyzeOptions;
		}
		[MemberNotNull("_analyzeOptions")]
		set
		{
			if (!EqualityComparer<AnalyzeOptions>.Default.Equals(_analyzeOptions, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AnalyzeOptions);
				_analyzeOptions = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AnalyzeOptions);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public ServerStartOptions ServerStartOptions
	{
		get
		{
			return _serverStartOptions;
		}
		[MemberNotNull("_serverStartOptions")]
		set
		{
			if (!EqualityComparer<ServerStartOptions>.Default.Equals(_serverStartOptions, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ServerStartOptions);
				_serverStartOptions = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ServerStartOptions);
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
	public ProgressViewModel InstallProgess
	{
		get
		{
			return _installProgess;
		}
		[MemberNotNull("_installProgess")]
		set
		{
			if (!EqualityComparer<ProgressViewModel>.Default.Equals(_installProgess, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.InstallProgess);
				_installProgess = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.InstallProgess);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string? InstallError
	{
		get
		{
			return _installError;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_installError, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.InstallError);
				_installError = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.InstallError);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string? RestoreError
	{
		get
		{
			return _restoreError;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_restoreError, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RestoreError);
				_restoreError = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RestoreError);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public StepInfo? StepInfo
	{
		get
		{
			return _stepInfo;
		}
		set
		{
			if (!EqualityComparer<CMS.Supervisor.ViewModels.StepInfo>.Default.Equals(_stepInfo, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StepInfo);
				_stepInfo = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StepInfo);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public List<StepInfo> StepInfos
	{
		get
		{
			return _stepInfos;
		}
		[MemberNotNull("_stepInfos")]
		set
		{
			if (!EqualityComparer<List<CMS.Supervisor.ViewModels.StepInfo>>.Default.Equals(_stepInfos, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StepInfos);
				_stepInfos = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StepInfos);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool CanJump
	{
		get
		{
			return _canJump;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_canJump, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanJump);
				_canJump = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanJump);
			}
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
	public IRelayCommand ChangeDataBaseAppliedTypeCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = changeDataBaseAppliedTypeCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnChangeDataBaseAppliedType);
				RelayCommand val2 = val;
				changeDataBaseAppliedTypeCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ChangeStepCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = changeStepCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnChangeStep);
				RelayCommand val2 = val;
				changeStepCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand NextCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = nextCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)Next);
				AsyncRelayCommand val2 = val;
				nextCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand PreviousCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = previousCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)Previous);
				RelayCommand val2 = val;
				previousCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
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
				RelayCommand val = new RelayCommand((Action)Skip);
				RelayCommand val2 = val;
				skipCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand TestCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = testCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)OnTest);
				AsyncRelayCommand val2 = val;
				testCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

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

	public event Action? Exiting;

	public GuideControlViewModel()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Invalid comparison between Unknown and I4
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		_appDataRepository = App.AppServiceScope.ServiceProvider.GetRequiredService<AppDataRepository>();
		_snackbarService = App.AppServiceScope.ServiceProvider.GetRequiredService<ISnackbarService>();
		_logger = App.AppServiceScope.ServiceProvider.GetRequiredService<ILogger<GuideControlViewModel>>();
		_configuration = App.AppServiceScope.ServiceProvider.GetRequiredService<IConfiguration>();
		ServerDataBaseAppliedType[] values = Enum.GetValues<ServerDataBaseAppliedType>();
		foreach (ServerDataBaseAppliedType val in values)
		{
			DataBaseAppliedTypeInfos.Add(new DataBaseAppliedTypeInfo
			{
				Type = val,
				Name = LanguageManager.Instance.Root[$"Server:Database:ServerDataBaseAppliedType:{val}:GuideTitle", Array.Empty<object>()],
				ToolTips = LanguageManager.Instance.Root[$"Server:Database:ServerDataBaseAppliedType:{val}:GuideToolTips", Array.Empty<object>()],
				ImageSource = new BitmapImage(new Uri($"/Resources/Images/{val}.png", UriKind.Relative))
			});
		}
		_appOptions = App.AppServiceScope.ServiceProvider.GetRequiredService<IOptions<AppOptions>>().Value;
		if ((int)_appOptions.Mode == 2)
		{
			DataBaseAppliedTypeInfos.RemoveAll((DataBaseAppliedTypeInfo e) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Invalid comparison between Unknown and I4
				return (int)e.Type == 0;
			});
		}
		AppUserOptions = AppDataRepositoryExtensions.GetAppUserOptions(_appDataRepository);
		AnalyzeOptions = AppDataRepositoryExtensions.GetAnalyzeOptions(_appDataRepository);
		AnalyzeOptions.ShareAnalyzeData = true;
		_enableAutoStart = AutoStartTool.IsEnableAutoStart(AppConsts.GetAppName(_appOptions.Mode));
		ServerStartOptions = AppDataRepositoryExtensions.GetServerStartOptions(_appDataRepository);
		ServerDatabaseType[] values2 = Enum.GetValues<ServerDatabaseType>();
		for (int i = 0; i < values2.Length; i++)
		{
			ServerDatabaseType val2 = values2[i];
			DbTypes.Add(new Tuple<ServerDatabaseType, string>(val2, LanguageManager.Instance.Root[$"Server:Database:ServerDatabaseType:{val2}", Array.Empty<object>()] ?? ((object)val2/*cast due to constrained. prefix*/).ToString()));
		}
		Jump(GuideStep.Welcome);
	}

	[RelayCommand]
	private void OnChangeDatabaseType()
	{
		ServerDatabaseConfig val = ServerStartOptions.CustomDatabaseConfig.GetDefault();
		ServerStartOptions.CustomDatabaseConfig.CopyFrom(val);
		this.OnPropertyChanged("ServerStartOptions");
	}

	[RelayCommand]
	private void OnChangeDataBaseAppliedType()
	{
		RefreshSteps();
	}

	[RelayCommand]
	private void OnChangeStep()
	{
		if (StepInfo != null && StepInfo.Step != CurrentStep)
		{
			Jump(StepInfo.Step);
		}
	}

	[RelayCommand]
	private async Task Next()
	{
		string error = null;
		switch (CurrentStep)
		{
		case GuideStep.Welcome:
			Jump(GuideStep.ChoiceDBType);
			break;
		case GuideStep.ChoiceDBType:
		{
			ServerDataBaseAppliedType? dataBaseAppliedType = ServerStartOptions.DataBaseAppliedType;
			if (dataBaseAppliedType.HasValue)
			{
				ServerDataBaseAppliedType valueOrDefault = dataBaseAppliedType.GetValueOrDefault();
				switch ((int)valueOrDefault)
				{
				case 0:
					Jump(GuideStep.Setting);
					break;
				case 1:
					Jump(GuideStep.ConfirmDbInfo);
					break;
				case 2:
					Jump(GuideStep.EnterConnectionInfo);
					break;
				}
			}
			break;
		}
		case GuideStep.Setting:
			Jump(GuideStep.Finish);
			break;
		case GuideStep.ConfirmDbInfo:
			CanJump = false;
			try
			{
				ServerStartOptions.MySqlInstallConfig.DefaultPassword = DefaultDbPasswordBox.Password;
				CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
				Process process = null;
				InstallMySQLHelper installMySQLHelper = new InstallMySQLHelper(ServerStartOptions.MySqlInstallConfig, process, cancellationTokenSource, _logger);
				if (!installMySQLHelper.Validate(out error))
				{
					_snackbarService.Show(string.Empty, error, (SymbolRegular)62450);
					break;
				}
				Jump(GuideStep.InstallingDB);
				InstallProgess = new ProgressViewModel();
				InstallError = await installMySQLHelper.InstallAsync(InstallProgess);
				if (StringExtensions.IsNullOrWhiteSpace(InstallError))
				{
					Jump(GuideStep.InstallSuccess);
				}
				else
				{
					Jump(GuideStep.InstallFail);
				}
				break;
			}
			finally
			{
				CanJump = true;
			}
		case GuideStep.InstallSuccess:
			if ((int)_appOptions.Mode == 2)
			{
				Jump(GuideStep.ImportProject);
			}
			else
			{
				Jump(GuideStep.Setting);
			}
			break;
		case GuideStep.EnterConnectionInfo:
			SaveServerStartOptions();
			if ((int)_appOptions.Mode == 2)
			{
				Jump(GuideStep.ImportProject);
			}
			else
			{
				Jump(GuideStep.Setting);
			}
			break;
		case GuideStep.Finish:
			ServerStartOptions.CustomDatabaseConfig.Password = DbPasswordBox.Password;
			ServerStartOptions.IsFirstOpen = false;
			AnalyzeOptions.IsInit = true;
			SaveOptions();
			SaveServerStartOptions();
			Exiting?.Invoke();
			break;
		case GuideStep.ImportProject:
			if (ProjectHelper.Import(out error, _logger, multiselect: false, setToCurrent: true))
			{
				_hasImportProject = true;
				Jump(GuideStep.RestoreData);
			}
			else if (!StringExtensions.IsNullOrWhiteSpace(error))
			{
				_snackbarService.Show(string.Empty, error, (SymbolRegular)62450);
			}
			break;
		case GuideStep.RestoreData:
		{
			Microsoft.Win32.OpenFileDialog openFile = new Microsoft.Win32.OpenFileDialog
			{
				Filter = "CMSPROJ|*.cmsbak"
			};
			if (openFile.ShowDialog() != true)
			{
				break;
			}
			Jump(GuideStep.RestoringData);
			try
			{
				CanJump = false;
				ServerStartOptions.CustomDatabaseConfig.Password = DbPasswordBox.Password;
				SaveServerStartOptions();
				ServerDataBaseAppliedType? dataBaseAppliedType = ServerStartOptions.DataBaseAppliedType;
				if (!dataBaseAppliedType.HasValue)
				{
					goto IL_03e2;
				}
				ServerDataBaseAppliedType valueOrDefault = dataBaseAppliedType.GetValueOrDefault();
				ServerDatabaseConfig val;
				if ((int)valueOrDefault != 1)
				{
					if ((int)valueOrDefault != 2)
					{
						goto IL_03e2;
					}
					val = ServerStartOptions.CustomDatabaseConfig;
				}
				else
				{
					val = ServerStartOptions.MySqlInstallConfig.Convert();
				}
				goto IL_03e9;
				IL_03e2:
				val = new ServerDatabaseConfig();
				goto IL_03e9;
				IL_03e9:
				ServerDatabaseConfig config = val;
				if (!(await Task.Run(() => CheckHelper.TestDbConnect(_configuration, config, _logger))))
				{
					RestoreError = LanguageManager.Instance.Root["Server:Message:ResotrFailByDBConnectFailed", Array.Empty<object>()];
					Jump(GuideStep.RestoreDataFail);
					break;
				}
				await Task.Factory.StartNew(() =>
				{
					ProjectInfo val2 = ApiService.ProjectService.ProjectInfos.First((ProjectInfo x) => x.IsCurrent);
					(bool success, string? error) result = ProjectActions.RestoreCore(val2.Id, isAll: true, new List<string>(0), openFile.FileName).GetAwaiter().GetResult();
					((DispatcherObject)System.Windows.Application.Current).Dispatcher.Invoke((Action)(() =>
					{
						if (result.success)
						{
							_hasRestoreProject = true;
							Jump(GuideStep.RestoreDataSuccess);
						}
						else if (!StringExtensions.IsNullOrWhiteSpace(result.error))
						{
							RestoreError = result.error;
							Jump(GuideStep.RestoreDataFail);
						}
					}));
				});
				break;
			}
			catch (Exception ex)
			{
				RestoreError = ex.Message;
				_logger.LogError(ex, "还原工程数据");
				Jump(GuideStep.RestoreDataFail);
				break;
			}
			finally
			{
				CanJump = true;
			}
		}
		case GuideStep.RestoreDataSuccess:
			Jump(GuideStep.Setting);
			break;
		case GuideStep.InstallingDB:
		case GuideStep.InstallFail:
		case GuideStep.RestoringData:
		case GuideStep.RestoreDataFail:
			break;
		}
	}

	[RelayCommand]
	private void Previous()
	{
		switch (CurrentStep)
		{
		case GuideStep.RestoreDataFail:
			Jump(GuideStep.ImportProject);
			break;
		case GuideStep.InstallFail:
			Jump(GuideStep.ChoiceDBType);
			break;
		}
	}

	[RelayCommand]
	private void Skip()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		switch (CurrentStep)
		{
		case GuideStep.ChoiceDBType:
			ServerStartOptions.DataBaseAppliedType = (ServerDataBaseAppliedType)1;
			this.OnPropertyChanged("ServerStartOptions");
			SaveServerStartOptions();
			if ((int)_appOptions.Mode == 2)
			{
				Jump(GuideStep.ImportProject);
			}
			else
			{
				Jump(GuideStep.Setting);
			}
			break;
		case GuideStep.ImportProject:
			Jump(GuideStep.Setting);
			break;
		case GuideStep.RestoreData:
			Jump(GuideStep.Setting);
			break;
		}
	}

	[RelayCommand]
	private async Task OnTest()
	{
		ServerStartOptions.CustomDatabaseConfig.Password = DbPasswordBox.Password;
		ServerDatabaseConfig config = ServerStartOptions.CustomDatabaseConfig;
		if (!(await Task.Run(() => CheckHelper.TestDbConnect(_configuration, config, _logger))))
		{
			_snackbarService.Show(string.Empty, LanguageManager.Instance.Root["Server:Message:DbConnectFailed", Array.Empty<object>()], (SymbolRegular)62450);
			return;
		}
		string error = string.Empty;
		if (!(await Task.Run(() => CheckHelper.CheckDbVersion(_configuration, config, _logger, out error))))
		{
			_snackbarService.Show(string.Empty, error, (SymbolRegular)62450);
		}
		else
		{
			_snackbarService.Show(string.Empty, LanguageManager.Instance.Root["Server:Message:DbConnectSuccess", Array.Empty<object>()]);
		}
	}

	[RelayCommand]
	private void OnPathModify()
	{
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			ServerStartOptions.MySqlInstallConfig.Path = folderBrowserDialog.SelectedPath;
			this.OnPropertyChanged("ServerStartOptions");
			DefaultDbPasswordBox.Password = ServerStartOptions.MySqlInstallConfig.DefaultPassword;
		}
	}

	private void Jump(GuideStep step)
	{
		switch (step)
		{
		case GuideStep.ImportProject:
			if (_hasRestoreProject)
			{
				step = GuideStep.RestoreDataSuccess;
			}
			break;
		case GuideStep.ConfirmDbInfo:
			if (ServerStartOptions.MySqlInstallConfig.HadInstalled)
			{
				step = GuideStep.InstallSuccess;
			}
			break;
		}
		CurrentStep = step;
		RefreshSteps();
		switch (CurrentStep)
		{
		case GuideStep.InstallSuccess:
			ServerStartOptions.CustomDatabaseConfig.Password = DbPasswordBox.Password;
			SaveServerStartOptions();
			break;
		case GuideStep.ConfirmDbInfo:
			ServerStartOptions.MySqlInstallConfig.DefaultPassword = DefaultDbPasswordBox.Password;
			break;
		}
	}

	private void RefreshSteps()
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		List<StepInfo> list = new List<StepInfo>();
		list.Add(new StepInfo(GuideStep.Welcome));
		list.Add(new StepInfo(GuideStep.ChoiceDBType));
		ServerDataBaseAppliedType? dataBaseAppliedType = ServerStartOptions.DataBaseAppliedType;
		if (dataBaseAppliedType.HasValue)
		{
			ServerDataBaseAppliedType valueOrDefault = dataBaseAppliedType.GetValueOrDefault();
			if ((int)valueOrDefault != 1)
			{
				if ((int)valueOrDefault == 2)
				{
					list.Add(new StepInfo(GuideStep.EnterConnectionInfo));
				}
			}
			else
			{
				GuideStep currentStep = CurrentStep;
				if ((uint)(currentStep - 3) <= 2u)
				{
					list.Add(new StepInfo(CurrentStep));
				}
				else if (ServerStartOptions.MySqlInstallConfig.HadInstalled)
				{
					list.Add(new StepInfo(GuideStep.InstallSuccess));
				}
				else
				{
					list.Add(new StepInfo(GuideStep.ConfirmDbInfo));
				}
			}
		}
		if ((int)_appOptions.Mode == 2)
		{
			if (_hasRestoreProject)
			{
				list.Add(new StepInfo(GuideStep.RestoreDataSuccess));
			}
			else
			{
				GuideStep currentStep = CurrentStep;
				if ((uint)(currentStep - 9) <= 3u)
				{
					list.Add(new StepInfo(CurrentStep));
				}
				else if (CurrentStep == GuideStep.RestoreDataFail)
				{
					list.Add(new StepInfo(CurrentStep));
				}
				else
				{
					list.Add(new StepInfo(GuideStep.ImportProject));
				}
			}
		}
		list.Add(new StepInfo(GuideStep.Setting));
		list.Add(new StepInfo(GuideStep.Finish));
		StepInfos = list;
		StepInfo = StepInfos.FirstOrDefault((StepInfo e) => e.Step == CurrentStep);
	}

	private void SaveServerStartOptions()
	{
		AppDataRepositoryExtensions.SaveServerStartOptions(_appDataRepository, ServerStartOptions);
	}

	private void SaveOptions()
	{
		AnalyzeOptions.IsInit = true;
		AppDataRepositoryExtensions.SaveAppUserOptions(_appDataRepository, AppUserOptions);
		AppDataRepositoryExtensions.SaveAnalyzeOptions(_appDataRepository, AnalyzeOptions);
	}
}
