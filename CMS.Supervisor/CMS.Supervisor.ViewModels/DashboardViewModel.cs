using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using Ao.Lang.Runtime;
using CMS.Supervisor.Api;
using CMS.Supervisor.Models;
using CMS.Supervisor.Services;
using CMS.Supervisor.Views.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Win32;
using Wpf.Ui.Common.Interfaces;
using Wpf.Ui.Mvvm.Contracts;

namespace CMS.Supervisor.ViewModels;

public class DashboardViewModel : ObservableObject, INavigationAware
{
	private bool _isInitialized;

	private readonly RunMode _runMode;

	private readonly INavigationService _navigationService;

	private readonly ProjectService _projectService;

	private readonly SemaphoreSlim _semaphoreSlim = new SemaphoreSlim(1);

	private readonly ISnackbarService _snackbarService;

	private readonly AppDataRepository _appDataRepository;

	private readonly LogExportService _logExportService;

	[ObservableProperty]
	private InfoDto? _info;

	[ObservableProperty]
	private Visibility _visionOtherVisibility;

	private bool _eventDebugEnabled;

	private bool _serverDebugEnabled;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? visitWebVisionCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? visitWebEditorCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? visitDebugVariableCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? goProjectSettingCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? copyProjectIdCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? copyLogStoragePathCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? copyProjectStoragePathCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? exportLogCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand<string>? jumpToCommand;

	public bool EventDebugEnabled
	{
		get
		{
			return _eventDebugEnabled;
		}
		set
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			if (_eventDebugEnabled != value)
			{
				_eventDebugEnabled = value;
				ServerStartOptions serverStartOptions = AppDataRepositoryExtensions.GetServerStartOptions(_appDataRepository);
				serverStartOptions.UpdateDebugConfig(_runMode, (bool?)value, (bool?)null);
				AppDataRepositoryExtensions.SaveServerStartOptions(_appDataRepository, serverStartOptions);
				this.OnPropertyChanged("EventDebugEnabled");
			}
		}
	}

	public bool ServerDebugEnabled
	{
		get
		{
			return _serverDebugEnabled;
		}
		set
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			if (_serverDebugEnabled != value)
			{
				_serverDebugEnabled = value;
				ServerStartOptions serverStartOptions = AppDataRepositoryExtensions.GetServerStartOptions(_appDataRepository);
				serverStartOptions.UpdateDebugConfig(_runMode, (bool?)null, (bool?)value);
				AppDataRepositoryExtensions.SaveServerStartOptions(_appDataRepository, serverStartOptions);
				this.OnPropertyChanged("ServerDebugEnabled");
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public InfoDto? Info
	{
		get
		{
			return _info;
		}
		set
		{
			if (!EqualityComparer<InfoDto>.Default.Equals(_info, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Info);
				_info = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Info);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility VisionOtherVisibility
	{
		get
		{
			return _visionOtherVisibility;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_visionOtherVisibility, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.VisionOtherVisibility);
				_visionOtherVisibility = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.VisionOtherVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand VisitWebVisionCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = visitWebVisionCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)VisitWebVision);
				RelayCommand val2 = val;
				visitWebVisionCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand VisitWebEditorCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = visitWebEditorCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)VisitWebEditor);
				RelayCommand val2 = val;
				visitWebEditorCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand VisitDebugVariableCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = visitDebugVariableCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)VisitDebugVariable);
				RelayCommand val2 = val;
				visitDebugVariableCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand GoProjectSettingCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = goProjectSettingCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)GoProjectSetting);
				RelayCommand val2 = val;
				goProjectSettingCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand CopyProjectIdCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = copyProjectIdCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)CopyProjectId);
				AsyncRelayCommand val2 = val;
				copyProjectIdCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand CopyLogStoragePathCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = copyLogStoragePathCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)CopyLogStoragePath);
				AsyncRelayCommand val2 = val;
				copyLogStoragePathCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand CopyProjectStoragePathCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = copyProjectStoragePathCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)CopyProjectStoragePath);
				AsyncRelayCommand val2 = val;
				copyProjectStoragePathCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ExportLogCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = exportLogCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)ExportLog);
				AsyncRelayCommand val2 = val;
				exportLogCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand<string> JumpToCommand => (IRelayCommand<string>)(object)(jumpToCommand ?? (jumpToCommand = new RelayCommand<string>((Action<string>)JumpTo)));

	public DashboardViewModel(INavigationService navigationService, ISnackbarService snackbarService, AppDataRepository appDataRepository, IOptions<AppOptions> options, ProjectService projectService, LogExportService logExportService)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		_navigationService = navigationService;
		_snackbarService = snackbarService;
		_appDataRepository = appDataRepository;
		_runMode = options.Value.Mode;
		_projectService = projectService;
		_logExportService = logExportService;
		VisionOtherVisibility = (((int)_runMode != 2) ? Visibility.Collapsed : Visibility.Visible);
		UpdateInfo();
	}

	private void UpdateInfo()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Invalid comparison between Unknown and I4
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected Obj, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Expected Obj, but got Unknown
		//IL_0160: Expected Obj, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		Info = null;
		ServerStartOptions serverStartOptions = AppDataRepositoryExtensions.GetServerStartOptions(_appDataRepository);
		_eventDebugEnabled = serverStartOptions.GetDebugConfig(_runMode).EventDebugEnabled;
		_serverDebugEnabled = serverStartOptions.GetDebugConfig(_runMode).ServerDebugEnabled;
		int port = serverStartOptions.Port;
		Info = new InfoDto
		{
			Client = new ClientInfoDto
			{
				EditorUrl = $"http://127.0.0.1:{port}" + (((int)_runMode == 2) ? "/?vision#/editing/project/0/page" : string.Empty),
				VisionUrl = $"http://127.0.0.1:{port}/?vision#/running/project/0/page",
				DebugVariableUrl = $"http://127.0.0.1:{port}/?vision#/debugging/project/0"
			},
			Project = (_projectService.CurrentProject ?? new ProjectInfo()),
			Storage = new StorageInfoDto
			{
				LogPath = Path.Combine(AppContext.BaseDirectory, "logs"),
				ProjectPath = Path.Combine(AppContext.BaseDirectory, "projects")
			}
		};
	}

	public void OnNavigatedTo()
	{
		if (!_isInitialized)
		{
			InitializeViewModel();
		}
		UpdateInfo();
	}

	public void OnNavigatedFrom()
	{
	}

	private void InitializeViewModel()
	{
		_isInitialized = true;
	}

	[RelayCommand]
	public void VisitWebVision()
	{
		if (!App.AppServiceScope.ServiceProvider.GetRequiredService<ProcessService>().Running)
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Server:Message:MustStartService", Array.Empty<object>()], string.Empty);
		}
		else
		{
			Process.Start("explorer.exe", Info.Client.VisionUrl);
		}
	}

	[RelayCommand]
	public void VisitWebEditor()
	{
		if (!App.AppServiceScope.ServiceProvider.GetRequiredService<ProcessService>().Running)
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Server:Message:MustStartService", Array.Empty<object>()], string.Empty);
		}
		else
		{
			Process.Start("explorer.exe", Info.Client.EditorUrl);
		}
	}

	[RelayCommand]
	public void VisitDebugVariable()
	{
		if (!App.AppServiceScope.ServiceProvider.GetRequiredService<ProcessService>().Running)
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Server:Message:MustStartService", Array.Empty<object>()], string.Empty);
		}
		else
		{
			Process.Start("explorer.exe", Info.Client.DebugVariableUrl);
		}
	}

	[RelayCommand]
	public void GoProjectSetting()
	{
		_navigationService.Navigate("Project");
	}

	[RelayCommand]
	public async Task CopyProjectId()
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
			InfoDto? info = Info;
			object obj;
			if (info == null)
			{
				obj = null;
			}
			else
			{
				ProjectInfo project = info.Project;
				obj = ((project != null) ? project.Id : null);
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			Clipboard.SetText((string)obj);
			_snackbarService.Show(LanguageManager.Instance.Root["App:Auth", Array.Empty<object>()], LanguageManager.Instance.Root["Auth:Tips:SuccessfullyCopied", Array.Empty<object>()]);
		}
		catch (Exception)
		{
		}
		finally
		{
			_semaphoreSlim.Release();
		}
	}

	[RelayCommand]
	public async Task CopyLogStoragePath()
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
			InfoDto? info = Info;
			Clipboard.SetText((info != null) ? info.Storage.LogPath : null);
			_snackbarService.Show(LanguageManager.Instance.Root["App:Auth", Array.Empty<object>()], LanguageManager.Instance.Root["Auth:Tips:SuccessfullyCopied", Array.Empty<object>()]);
		}
		catch (Exception)
		{
		}
		finally
		{
			_semaphoreSlim.Release();
		}
	}

	[RelayCommand]
	public async Task CopyProjectStoragePath()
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
			InfoDto? info = Info;
			Clipboard.SetText((info != null) ? info.Storage.ProjectPath : null);
			_snackbarService.Show(LanguageManager.Instance.Root["App:Auth", Array.Empty<object>()], LanguageManager.Instance.Root["Auth:Tips:SuccessfullyCopied", Array.Empty<object>()]);
		}
		catch (Exception)
		{
		}
		finally
		{
			_semaphoreSlim.Release();
		}
	}

	[RelayCommand]
	public async Task ExportLog()
	{
		LogExportView logExportView = new LogExportView(_logExportService);
		logExportView.ShowDialog();
		if (!logExportView.Confirmed)
		{
			return;
		}
		LogExportOptions options = logExportView.Options;
		if (!options.SoftwareLog && !options.CommunicationLog && !options.OsLog && !options.DatabaseLog)
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Server:LogExport:Title", Array.Empty<object>()], LanguageManager.Instance.Root["Server:LogExport:SelectAtLeastOne", Array.Empty<object>()]);
			return;
		}
		string text = LanguageManager.Instance.Root["Server:LogExport:SaveFilter", Array.Empty<object>()];
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = text + "|*.zip",
			FileName = $"cms_logs_{logExportView.StartDate:yyyyMMdd}_{logExportView.EndDate:yyyyMMdd}"
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		string fileName = saveFileDialog.FileName;
		CancellationTokenSource cts = new CancellationTokenSource();
		ProgressViewModel progressVm = new ProgressViewModel(LanguageManager.Instance.Root["Server:LogExport:Title", Array.Empty<object>()]);
		ProgressView progressView = new ProgressView(progressVm, () =>
		{
			cts.Cancel();
		});
		((Window)(object)progressView).Show();
		Progress<(int, string)> progress = new Progress<(int, string)>(((int Percent, string Message) v) =>
		{
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
			{
				progressVm.ProcessPercentage = v.Percent;
				if (!string.IsNullOrEmpty(v.Message))
				{
					progressVm.Message = v.Message;
				}
			}));
		});
		try
		{
			await _logExportService.ExportAsync(logExportView.StartDate, logExportView.EndDate, options, fileName, (IProgress<(int, string)>)progress, cts.Token, "本地");
			_snackbarService.Show(LanguageManager.Instance.Root["Server:LogExport:Title", Array.Empty<object>()], LanguageManager.Instance.Root["Server:LogExport:ExportSuccess", Array.Empty<object>()]);
		}
		catch (OperationCanceledException)
		{
			if (((UIElement)(object)progressView).IsVisible)
			{
				((Window)(object)progressView).Close();
			}
		}
		catch (Exception)
		{
			if (((UIElement)(object)progressView).IsVisible)
			{
				((Window)(object)progressView).Close();
			}
			_snackbarService.Show(LanguageManager.Instance.Root["Server:LogExport:Title", Array.Empty<object>()], LanguageManager.Instance.Root["Server:LogExport:ExportFailed", Array.Empty<object>()]);
		}
	}

	[RelayCommand]
	public void JumpTo(string tag)
	{
		if (tag == "Logs")
		{
			string text = Path.Combine(AppContext.BaseDirectory, "host", "logs");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			Process.Start("explorer.exe", text);
		}
		else
		{
			_navigationService.Navigate(tag);
		}
	}
}
