using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using Ao.Lang;
using Ao.Lang.Runtime;
using CMS.Supervisor.Models;
using CMS.Supervisor.RemoteServices.Dtos;
using CMS.Supervisor.Services;
using CMS.Supervisor.Utils;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Wpf.Ui.Common;
using Wpf.Ui.Common.Interfaces;
using Wpf.Ui.Controls;
using Wpf.Ui.Mvvm.Contracts;
using MessageBox = Wpf.Ui.Controls.MessageBox;

namespace CMS.Supervisor.ViewModels;

public class AboutViewModel : ObservableObject, INavigationAware
{
	private bool _isInitialized;

	private UpdateCheckResult? checkResult;

	private readonly UpdateService _updateService;

	private ILanguageRoot _languageRoot;

	private readonly ILogger<AboutViewModel> _logger;

	private readonly AppDataRepository _appDataRepository;

	private readonly ProcessService _processService;

	private readonly IConfiguration _configuration;

	private readonly ISnackbarService _snackbarService;

	private ProcessServiceOptions _processServiceOptions;

	[ObservableProperty]
	private string _appVersion = string.Empty;

	[ObservableProperty]
	private string _buildInfoVersion = string.Empty;

	[ObservableProperty]
	private string _buildInfoVersionFrontEnd = string.Empty;

	[ObservableProperty]
	private string _buildDate = string.Empty;

	[ObservableProperty]
	private string _versionTips = string.Empty;

	[ObservableProperty]
	private bool _isUpdateEnable;

	[ObservableProperty]
	private string _siotVersion = string.Empty;

	private bool _enableUpdate;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? showUpdateNoteCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? updateVersionCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? offlineUpdateCommand;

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

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string AppVersion
	{
		get
		{
			return _appVersion;
		}
		[MemberNotNull("_appVersion")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_appVersion, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AppVersion);
				_appVersion = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AppVersion);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string BuildInfoVersion
	{
		get
		{
			return _buildInfoVersion;
		}
		[MemberNotNull("_buildInfoVersion")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_buildInfoVersion, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.BuildInfoVersion);
				_buildInfoVersion = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.BuildInfoVersion);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string BuildInfoVersionFrontEnd
	{
		get
		{
			return _buildInfoVersionFrontEnd;
		}
		[MemberNotNull("_buildInfoVersionFrontEnd")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_buildInfoVersionFrontEnd, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.BuildInfoVersionFrontEnd);
				_buildInfoVersionFrontEnd = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.BuildInfoVersionFrontEnd);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string BuildDate
	{
		get
		{
			return _buildDate;
		}
		[MemberNotNull("_buildDate")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_buildDate, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.BuildDate);
				_buildDate = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.BuildDate);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string VersionTips
	{
		get
		{
			return _versionTips;
		}
		[MemberNotNull("_versionTips")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_versionTips, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.VersionTips);
				_versionTips = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.VersionTips);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsUpdateEnable
	{
		get
		{
			return _isUpdateEnable;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isUpdateEnable, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsUpdateEnable);
				_isUpdateEnable = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsUpdateEnable);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string SiotVersion
	{
		get
		{
			return _siotVersion;
		}
		[MemberNotNull("_siotVersion")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_siotVersion, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SiotVersion);
				_siotVersion = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SiotVersion);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ShowUpdateNoteCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = showUpdateNoteCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)ShowUpdateNote);
				AsyncRelayCommand val2 = val;
				showUpdateNoteCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand UpdateVersionCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = updateVersionCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)UpdateVersion);
				AsyncRelayCommand val2 = val;
				updateVersionCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand OfflineUpdateCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = offlineUpdateCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)OfflineUpdate);
				AsyncRelayCommand val2 = val;
				offlineUpdateCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	public AboutViewModel(UpdateService updateService, ILogger<AboutViewModel> logger, AppDataRepository appDataRepository, ProcessService processService, IConfiguration configuration, ISnackbarService snackbarService)
	{
		_updateService = updateService;
		_languageRoot = LanguageManager.Instance.Root;
		_logger = logger;
		_appDataRepository = appDataRepository;
		_processService = processService;
		_configuration = configuration;
		_snackbarService = snackbarService;
	}

	public void OnNavigatedTo()
	{
		InitializeViewModel();
	}

	public void OnNavigatedFrom()
	{
	}

	private async Task CoreUpdateVersion(bool updateNow, bool isOfflineUpdate = false, string? offlineUpdatePackagePath = null)
	{
		try
		{
			_logger.LogInformation("检查是否有版本更新！");
			if (_processService.Running & updateNow)
			{
				MessageBox val = new MessageBox
				{
					ButtonLeftName = LanguageManager.Instance.Root["About:Close", Array.Empty<object>()],
					ButtonRightName = LanguageManager.Instance.Root["About:Cancel", Array.Empty<object>()]
				};
				((ContentControl)val).Content = new TextBlock
				{
					Text = LanguageManager.Instance.Root["About:RunningExit", Array.Empty<object>()],
					HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
					VerticalAlignment = VerticalAlignment.Center
				};
				((System.Windows.Controls.Control)val).HorizontalContentAlignment = System.Windows.HorizontalAlignment.Center;
				((FrameworkElement)val).HorizontalAlignment = System.Windows.HorizontalAlignment.Center;
				((System.Windows.Controls.Control)val).VerticalContentAlignment = VerticalAlignment.Center;
				((FrameworkElement)val).VerticalAlignment = VerticalAlignment.Center;
				MessageBox box = val;
				bool selectClose = false;
				box.ButtonLeftClick += (object _, RoutedEventArgs __) =>
				{
					selectClose = true;
					((Window)(object)box).Close();
				};
				box.ButtonRightClick += (object _, RoutedEventArgs __) =>
				{
					((Window)(object)box).Close();
				};
				((Window)(object)box).ShowDialog();
				if (!selectClose)
				{
					return;
				}
				_processService.Stop();
			}
			if ((checkResult.HasUpdate || checkResult.ActualHasUpdate) | isOfflineUpdate)
			{
				List<string> list = _configuration.GetSection("UpdaterCopyBlacklist").Get<List<string>>();
				list = ((list == null) ? new List<string>() : list.Select((string a) => Path.Combine(AppContext.BaseDirectory, a)).ToList());
				string tempUpdaterPath = UpdateHelper.GetTempUpdaterPath(list);
				string fileName = Path.Combine(tempUpdaterPath, "CMS.Supervisor.exe");
				Process process = new Process();
				process.StartInfo.ArgumentList.Add("--lang");
				process.StartInfo.ArgumentList.Add(LanguageManager.Instance.CultureInfo.Name);
				if (updateNow)
				{
					process.StartInfo.ArgumentList.Add("--now");
					if (isOfflineUpdate)
					{
						process.StartInfo.ArgumentList.Add("--offlineUpdatePackagePath");
						process.StartInfo.ArgumentList.Add(offlineUpdatePackagePath ?? string.Empty);
					}
				}
				process.StartInfo.ArgumentList.Add("--appPath");
				process.StartInfo.ArgumentList.Add(AppContext.BaseDirectory);
				process.StartInfo.ArgumentList.Add("--appFunctionMode");
				process.StartInfo.ArgumentList.Add(((object)(AppFunctionMode)2/*cast due to constrained. prefix*/).ToString());
				process.StartInfo.WorkingDirectory = tempUpdaterPath;
				process.StartInfo.FileName = fileName;
				process.StartInfo.WindowStyle = ProcessWindowStyle.Normal;
				process.StartInfo.UseShellExecute = true;
				process.Start();
				_logger.LogInformation("启动更新程序:" + tempUpdaterPath + " " + string.Join(' ', process.StartInfo.ArgumentList));
				if (updateNow)
				{
					_logger.LogInformation("更新退出");
					App.AppShutdown();
				}
			}
			await UpdateCheckResult();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex.ToString(), "检查更新出现错误");
		}
	}

	[RelayCommand]
	private async Task ShowUpdateNote()
	{
		if (CheckFreeSpaceIsEnough())
		{
			await CoreUpdateVersion(updateNow: false);
		}
	}

	[RelayCommand]
	private async Task UpdateVersion()
	{
		if (CheckFreeSpaceIsEnough())
		{
			await CoreUpdateVersion(updateNow: true);
		}
	}

	[RelayCommand]
	private async Task OfflineUpdate()
	{
		if (!CheckFreeSpaceIsEnough())
		{
			return;
		}
		string tempDir = Path.Combine(AppContext.BaseDirectory, "temp");
		string text = TryGetLatestOfflinePackage(tempDir);
		if (string.IsNullOrWhiteSpace(text))
		{
			await SelectOfflineUpdatePackageAndRun();
			return;
		}
		MessageBox val = new MessageBox();
		val.ButtonLeftName = _languageRoot["About:OfflineUpdateDialog:ConfirmUpdate", Array.Empty<object>()];
		val.ButtonRightName = _languageRoot["About:OfflineUpdateDialog:ManualSelect", Array.Empty<object>()];
		((FrameworkElement)(object)val).MinHeight = 260.0;
		((ContentControl)(object)val).Content = new TextBlock
		{
			Text = _languageRoot["About:OfflineUpdateDialog:Content", new object[1] { text }],
			TextWrapping = TextWrapping.Wrap
		};
		((System.Windows.Controls.Control)(object)val).HorizontalContentAlignment = System.Windows.HorizontalAlignment.Center;
		((FrameworkElement)(object)val).HorizontalAlignment = System.Windows.HorizontalAlignment.Center;
		((System.Windows.Controls.Control)(object)val).VerticalContentAlignment = VerticalAlignment.Center;
		((FrameworkElement)(object)val).VerticalAlignment = VerticalAlignment.Center;
		MessageBox box = val;
		bool doUpdate = false;
		bool doManual = false;
		box.ButtonLeftClick += (object _, RoutedEventArgs __) =>
		{
			doUpdate = true;
			((Window)(object)box).Close();
		};
		box.ButtonRightClick += (object _, RoutedEventArgs __) =>
		{
			doManual = true;
			((Window)(object)box).Close();
		};
		((Window)(object)box).ShowDialog();
		if (doUpdate)
		{
			await CoreUpdateVersion(updateNow: true, isOfflineUpdate: true, text);
		}
		else if (doManual)
		{
			await SelectOfflineUpdatePackageAndRun();
		}
	}

	private string? TryGetLatestOfflinePackage(string tempDir)
	{
		try
		{
			if (!Directory.Exists(tempDir))
			{
				return null;
			}
			string text = (from path in Directory.EnumerateFiles(tempDir, "*.zip", SearchOption.TopDirectoryOnly)
				where Path.GetFileName(path).StartsWith("cms", StringComparison.OrdinalIgnoreCase)
				orderby File.GetLastWriteTimeUtc(path) descending
				select path).FirstOrDefault();
			return (string.IsNullOrWhiteSpace(text) || !File.Exists(text)) ? null : text;
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "检查离线更新包失败: {TempDir}", tempDir);
			return null;
		}
	}

	private async Task SelectOfflineUpdatePackageAndRun()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Multiselect = false;
		openFileDialog.DefaultExt = ".zip";
		openFileDialog.Filter = "CMS Zip|cms*.zip;CMS*.zip";
		if (openFileDialog.ShowDialog() == DialogResult.OK)
		{
			await CoreUpdateVersion(updateNow: true, isOfflineUpdate: true, openFileDialog.FileName);
		}
	}

	private string GetProductVersion(string? version)
	{
		if (version == null)
		{
			return null;
		}
		if (version.StartsWith("cms", StringComparison.OrdinalIgnoreCase))
		{
			return version.Substring(3);
		}
		return version;
	}

	public async Task UpdateCheckResult()
	{
		checkResult = await _updateService.GetAsync();
		if (checkResult.HasUpdate || checkResult.ActualHasUpdate)
		{
			AboutViewModel aboutViewModel = this;
			ILanguageRoot languageRoot = _languageRoot;
			object[] array = new object[1];
			AboutViewModel aboutViewModel2 = this;
			List<OnlineUpdateResDto> updateResults = checkResult.UpdateResults;
			array[0] = aboutViewModel2.GetProductVersion((updateResults != null) ? updateResults.OrderByDescending((OnlineUpdateResDto x) => x.VersionSequence).First().ProductVersion : null);
			aboutViewModel.VersionTips = languageRoot["About:FoundNewVersion", array];
		}
		else
		{
			VersionTips = _languageRoot["About:IsNewest", Array.Empty<object>()];
		}
		IsUpdateEnable = checkResult.HasUpdate || checkResult.ActualHasUpdate;
	}

	private void Update()
	{
		UpdateCheckResult().ContinueWith((Task t) =>
		{
			if (t.Exception != null)
			{
				_logger.LogError(t.Exception, "While update check result");
			}
		});
	}

	private void InitializeViewModel()
	{
		_languageRoot = LanguageManager.Instance.Root;
		VersionInfo buildVersionFromJson = VersionHelper.GetBuildVersionFromJson();
		if (buildVersionFromJson != null)
		{
			AppVersion = (buildVersionFromJson.Stable ? (buildVersionFromJson.StableCode + " " + buildVersionFromJson.ProductVersion) : buildVersionFromJson.ProductVersion);
			BuildInfoVersion = buildVersionFromJson.BuildInfoVersion;
			BuildInfoVersionFrontEnd = buildVersionFromJson.FrontEndBuildInfoVersion;
			BuildDate = buildVersionFromJson.BuildDate;
		}
		SiotVersion = GetSiotVersion();
		_isInitialized = true;
		Update();
		_processServiceOptions = AppDataRepositoryExtensions.GetProcessServiceOptions(_appDataRepository);
		EnableUpdate = _processServiceOptions.EnableUpdate;
	}

	private string GetSiotVersion()
	{
		try
		{
			string path = Path.Combine(AppContext.BaseDirectory, "ref-bin", "siot", "version.txt");
			if (!File.Exists(path))
			{
				return string.Empty;
			}
			string[] array = File.ReadAllLines(path);
			foreach (string text in array)
			{
				if (text.StartsWith("SOFTWARE_VERSION=", StringComparison.OrdinalIgnoreCase))
				{
					return text.Substring("SOFTWARE_VERSION=".Length).Trim();
				}
			}
			return string.Empty;
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "无法读取 SIOT 版本信息");
			return string.Empty;
		}
	}

	private bool CheckFreeSpaceIsEnough()
	{
		long num = 6L;
		if (!CheckHelper.CheckFreeSpaceIsEnough(num * 1024 * 1024 * 1024))
		{
			string driveName = GetDriveName(AppConsts.DataFolderPath);
			string text = string.Format(LanguageManager.Instance.Root["Updater:CheckFreeSpace", Array.Empty<object>()], driveName, num);
			_snackbarService.Show(LanguageManager.Instance.Root["Updater:AppUpdate", Array.Empty<object>()], text, (SymbolRegular)62450);
			return false;
		}
		return true;
	}

	private string GetDriveName(string path)
	{
		return path.Split(":")[0];
	}
}
