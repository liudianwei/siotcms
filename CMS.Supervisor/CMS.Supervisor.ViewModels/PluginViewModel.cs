using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Ao.Lang;
using Ao.Lang.Runtime;
using CMS.HotPlug.Core;
using CMS.HotPlug.Core.Models;
using CMS.HotPlug.Core.Utils;
using CMS.HotPlug.Manager;
using CMS.HotPlug.Manager.Models;
using CMS.Supervisor.Models;
using CMS.Supervisor.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Wpf.Ui.Common.Interfaces;
using Wpf.Ui.Controls.Interfaces;
using Wpf.Ui.Mvvm.Contracts;

namespace CMS.Supervisor.ViewModels;

public class PluginViewModel : ObservableObject, INavigationAware
{
	private ImageSource UpgradeImage = new BitmapImage(new Uri("/Resources/Images/icon_up.png", UriKind.Relative));

	private readonly ILogger _logger;

	private readonly ISnackbarService _snackbarService;

	private readonly UpdateService _updateService;

	private readonly WebDavService _webDavService;

	private readonly IDialogService _dialogService;

	private readonly ProcessService _processService;

	private readonly AppOptions _appOptions;

	private readonly AppDataRepository _appDataRepository;

	private bool _isInitialized;

	private IHotPlugManager? _manager;

	private IEnumerable<RegistryHotPlugInfo> _allRegistryHotPlugInfo;

	private CancellationTokenSource? _upgradeCheckCts;

	private int _upgradeCheckLogged;

	private string inputText = "";

	private ObservableCollection<RegistryHotPlugInfo> registryHotPlugInfos = new ObservableCollection<RegistryHotPlugInfo>();

	private bool isAllChecked;

	[ObservableProperty]
	private bool isBusy;

	[ObservableProperty]
	private bool enablePlugin = true;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand<object>? switchCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? installCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? uninstallCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? upgradeCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? exportCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand<object>? columnAscendingCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand<object>? columnDescendingCommand;

	public string InputText
	{
		get
		{
			return inputText;
		}
		set
		{
			this.SetProperty<string>(ref inputText, value, "InputText");
			OnSearch();
		}
	}

	public ObservableCollection<RegistryHotPlugInfo> RegistryHotPlugInfos
	{
		get
		{
			return registryHotPlugInfos;
		}
		set
		{
			registryHotPlugInfos = value;
			this.OnPropertyChanged("RegistryHotPlugInfos");
		}
	}

	public bool IsAllChecked
	{
		get
		{
			return isAllChecked;
		}
		set
		{
			isAllChecked = value;
			this.OnPropertyChanged("IsAllChecked");
			AllCheckedChanged(isAllChecked);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsBusy
	{
		get
		{
			return isBusy;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(isBusy, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsBusy);
				isBusy = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsBusy);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool EnablePlugin
	{
		get
		{
			return enablePlugin;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(enablePlugin, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EnablePlugin);
				enablePlugin = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EnablePlugin);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand<object> SwitchCommand => (IRelayCommand<object>)(object)(switchCommand ?? (switchCommand = new RelayCommand<object>((Action<object>)OnSwitch)));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand InstallCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = installCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)OnInstall);
				AsyncRelayCommand val2 = val;
				installCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand UninstallCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = uninstallCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)OnUninstall);
				AsyncRelayCommand val2 = val;
				uninstallCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand UpgradeCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = upgradeCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)OnUpgrade);
				AsyncRelayCommand val2 = val;
				upgradeCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ExportCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = exportCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)OnExport);
				AsyncRelayCommand val2 = val;
				exportCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand<object> ColumnAscendingCommand => (IRelayCommand<object>)(object)(columnAscendingCommand ?? (columnAscendingCommand = new RelayCommand<object>((Action<object>)OnColumnAscending)));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand<object> ColumnDescendingCommand => (IRelayCommand<object>)(object)(columnDescendingCommand ?? (columnDescendingCommand = new RelayCommand<object>((Action<object>)OnColumnDescending)));

	public PluginViewModel(IOptions<AppOptions> options, AppDataRepository appDataRepository, ISnackbarService snackbarService, IDialogService dialogService, ProcessService processService, ILogger<PluginViewModel> logger, UpdateService updateService, WebDavService webDavService)
	{
		_snackbarService = snackbarService;
		_dialogService = dialogService;
		_processService = processService;
		_appOptions = options.Value;
		_appDataRepository = appDataRepository;
		_logger = logger;
		_updateService = updateService;
		_webDavService = webDavService;
	}

	public void OnNavigatedTo()
	{
		if (!_isInitialized)
		{
			InitializeViewModel();
		}
		else
		{
			InitData();
		}
	}

	public void OnNavigatedFrom()
	{
		CancelUpgradeCheck();
	}

	private void InitializeViewModel()
	{
		InitData();
		_isInitialized = true;
	}

	private void InitData()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		ServerStartOptions serverStartOptions = AppDataRepositoryExtensions.GetServerStartOptions(_appDataRepository);
		EnablePlugin = (int)_appOptions.Mode != 1 || !serverStartOptions.IsExperienceEnvironment;
		RegistryHotPlugInfos.Clear();
		IsAllChecked = false;
		_manager = HotPlugManager.Create((Action<HotPlugManagerOptions>)((HotPlugManagerOptions options) =>
		{
			options.AppPath = Environment.CurrentDirectory;
		}));
		_allRegistryHotPlugInfo = _manager.GetHotPlugInfos();
		if (_allRegistryHotPlugInfo != null)
		{
			RefreshData(_allRegistryHotPlugInfo);
		}
	}

	private void AllCheckedChanged(bool isAllChecked)
	{
		foreach (RegistryHotPlugInfo registryHotPlugInfo in RegistryHotPlugInfos)
		{
			if (registryHotPlugInfo is RegistryHotPlugInfoExtend registryHotPlugInfoExtend)
			{
				registryHotPlugInfoExtend.IsChecked = isAllChecked;
			}
		}
	}

	private IEnumerable<string?>? GetSelectedIds()
	{
		return RegistryHotPlugInfos.Where((RegistryHotPlugInfo p) => (p as RegistryHotPlugInfoExtend)?.IsChecked ?? false)?.Select((RegistryHotPlugInfo p) => ((HotPlugInfo)p).HotPlugId);
	}

	[RelayCommand]
	private void OnSwitch(object pluginEnable)
	{
		IEnumerable<string> selectedIds = GetSelectedIds();
		if (selectedIds == null || !selectedIds.Any())
		{
			return;
		}
		IHotPlugManager? manager = _manager;
		BlockResult val = ((manager != null) ? manager.Switch(selectedIds, pluginEnable?.ToString() == "1") : null);
		if (val != null && val.AllSucceed)
		{
			_snackbarService.Show(LanguageManager.Instance.Root["App:Plugin", Array.Empty<object>()], LanguageManager.Instance.Root["Plugin:Tips:OperationSuccessful", Array.Empty<object>()]);
		}
		else
		{
			IEnumerable<string> enumerable = ((val == null) ? null : val.Results?.SelectMany((HotPlugBlockResult p) => p.ResultDetails)?.Where((HotPlugDetailBlockResult p) => !p.IsSucceed)?.Select((HotPlugDetailBlockResult p) => p.ErrorMsg));
			_snackbarService.Show(LanguageManager.Instance.Root["Plugin:Tips:OperationFailed", Array.Empty<object>()], ((enumerable == null) ? "" : string.Join(",\r\n", enumerable)) ?? "");
		}
		InitData();
	}

	[RelayCommand]
	private async Task OnInstall()
	{
		if (_processService != null && _processService.Running)
		{
			_snackbarService.Show(LanguageManager.Instance.Root["App:Plugin", Array.Empty<object>()], LanguageManager.Instance.Root["Plugin:Tips:Install_ServiceOn", Array.Empty<object>()]);
			return;
		}
		await new PluginInstallViewModel(_snackbarService, _updateService).OnSelectedAndInstall();
		InitData();
	}

	[RelayCommand]
	private async Task OnUninstall()
	{
		if (_processService != null && _processService.Running)
		{
			_snackbarService.Show(LanguageManager.Instance.Root["App:Plugin", Array.Empty<object>()], LanguageManager.Instance.Root["Plugin:Tips:UnInstall_ServiceOn", Array.Empty<object>()]);
			return;
		}
		IEnumerable<string?> ids = GetSelectedIds();
		if (ids != null && ids.Any())
		{
			IDialogControl dialog = _dialogService.GetDialogControl();
			dialog.ButtonLeftName = LanguageManager.Instance.Root["App:Yes", Array.Empty<object>()];
			dialog.ButtonRightName = LanguageManager.Instance.Root["App:No", Array.Empty<object>()];
			var val = await dialog.ShowAndWaitAsync(LanguageManager.Instance.Root["Plugin:Tips:UnInstallTitle", Array.Empty<object>()], LanguageManager.Instance.Root["Plugin:Tips:DeleteTips", Array.Empty<object>()]);
			dialog.Hide();
			if ((int)val == 1)
			{
				IsBusy = true;
				UninstallResult val2 = await Task.Run(() =>
				{
					IHotPlugManager? manager = _manager;
					return (manager == null) ? null : manager.UninstallHotPlugs(ids);
				});
				if (val2 != null && val2.AllSucceed)
				{
					_snackbarService.Show(LanguageManager.Instance.Root["App:Plugin", Array.Empty<object>()], LanguageManager.Instance.Root["Plugin:Tips:OperationSuccessful", Array.Empty<object>()]);
				}
				else
				{
					IEnumerable<string> enumerable = ((val2 == null) ? null : val2.Results?.SelectMany((HotPlugUninstallResult p) => p.ResultDetails)?.Where((HotPlugDetailUninstallResult p) => !p.IsSucceed)?.Select((HotPlugDetailUninstallResult p) => p.ErrorMsg));
					_snackbarService.Show(LanguageManager.Instance.Root["Plugin:Tips:OperationFailed", Array.Empty<object>()], ((enumerable == null) ? "" : string.Join(",\r\n", enumerable)) ?? "");
				}
				InitData();
			}
			IsBusy = false;
		}
		else
		{
			_snackbarService.Show(LanguageManager.Instance.Root["App:Plugin", Array.Empty<object>()], LanguageManager.Instance.Root["Plugin:Tips:SelectPluginTips", Array.Empty<object>()]);
		}
	}

	[RelayCommand]
	private async Task OnUpgrade()
	{
		if (_processService != null && _processService.Running)
		{
			_snackbarService.Show(LanguageManager.Instance.Root["App:Plugin", Array.Empty<object>()], LanguageManager.Instance.Root["Plugin:Tips:Install_ServiceOn", Array.Empty<object>()]);
			return;
		}
		IEnumerable<string?> ids = GetSelectedIds();
		if (ids != null && ids.Any())
		{
			IDialogControl dialog = _dialogService.GetDialogControl();
			dialog.ButtonLeftName = LanguageManager.Instance.Root["App:Yes", Array.Empty<object>()];
			dialog.ButtonRightName = LanguageManager.Instance.Root["App:No", Array.Empty<object>()];
			var val = await dialog.ShowAndWaitAsync(LanguageManager.Instance.Root["Plugin:Tips:UpgradeTitle", Array.Empty<object>()], LanguageManager.Instance.Root["Plugin:Tips:UpgradeTips", Array.Empty<object>()]);
			dialog.Hide();
			if ((int)val == 1)
			{
				IsBusy = true;
				await new PluginInstallViewModel(_snackbarService, _updateService)
				{
					RegistryHotPlugInfos = RegistryHotPlugInfos
				}.OnUpgradeAsync(ids);
				InitData();
				InitData();
			}
			IsBusy = false;
		}
		else
		{
			_snackbarService.Show(LanguageManager.Instance.Root["App:Plugin", Array.Empty<object>()], LanguageManager.Instance.Root["Plugin:Tips:SelectPluginTips", Array.Empty<object>()]);
		}
	}

	[RelayCommand]
	private async Task OnExport()
	{
		IEnumerable<string> selectedIds = GetSelectedIds();
		if (selectedIds != null && selectedIds.Any())
		{
			IsBusy = true;
			FolderBrowserDialog dialog = new FolderBrowserDialog();
			if (dialog.ShowDialog() == DialogResult.OK)
			{
				foreach (string item in selectedIds)
				{
					ExportResult val = await Task.Run(() =>
					{
						IHotPlugManager? manager = _manager;
						return (manager == null) ? null : manager.Export((IEnumerable<string>)new string[1] { item }, dialog.SelectedPath);
					});
					if (val != null && val.AllSucceed)
					{
						_snackbarService.Show(LanguageManager.Instance.Root["App:Plugin", Array.Empty<object>()], LanguageManager.Instance.Root["Plugin:Tips:OperationSuccessful", Array.Empty<object>()]);
						continue;
					}
					IEnumerable<string> enumerable = ((val == null) ? null : val.Results?.Where((HotPlugExportResult p) => p.ResultDetails != null).SelectMany((HotPlugExportResult p) => p.ResultDetails)?.Where((HotPlugDetailExportResult p) => !p.IsSucceed)?.Select((HotPlugDetailExportResult p) => p.ErrorMsg));
					_snackbarService.Show(LanguageManager.Instance.Root["Plugin:Tips:OperationFailed", Array.Empty<object>()], ((enumerable == null) ? "" : string.Join(",\r\n", enumerable)) ?? "");
				}
			}
			IsBusy = false;
		}
		else
		{
			_snackbarService.Show(LanguageManager.Instance.Root["App:Plugin", Array.Empty<object>()], LanguageManager.Instance.Root["Plugin:Tips:SelectPluginTips", Array.Empty<object>()]);
		}
	}

	[RelayCommand]
	private void OnColumnAscending(object parameter)
	{
		List<RegistryHotPlugInfo> list = new List<RegistryHotPlugInfo>();
		switch (parameter as string)
		{
		case "HotPlugName":
			list = RegistryHotPlugInfos.OrderBy((RegistryHotPlugInfo u) => ((HotPlugInfo)u).HotPlugName).ToList();
			break;
		case "Category":
			list = RegistryHotPlugInfos.OrderBy((RegistryHotPlugInfo u) => ((HotPlugInfo)u).Category).ToList();
			break;
		}
		RefreshData(list);
	}

	[RelayCommand]
	private void OnColumnDescending(object parameter)
	{
		List<RegistryHotPlugInfo> list = new List<RegistryHotPlugInfo>();
		switch (parameter as string)
		{
		case "HotPlugName":
			list = RegistryHotPlugInfos.OrderByDescending((RegistryHotPlugInfo u) => ((HotPlugInfo)u).HotPlugName).ToList();
			break;
		case "Category":
			list = RegistryHotPlugInfos.OrderByDescending((RegistryHotPlugInfo u) => ((HotPlugInfo)u).Category).ToList();
			break;
		}
		RefreshData(list);
	}

	private void RefreshData(IEnumerable<RegistryHotPlugInfo> list)
	{
		RegistryHotPlugInfos.Clear();
		if (list == null)
		{
			return;
		}
		IList<RegistryHotPlugInfo> obj = (list as IList<RegistryHotPlugInfo>) ?? list.ToList();
		bool flag = obj.Any((RegistryHotPlugInfo p) => !(p is RegistryHotPlugInfoExtend));
		List<RegistryHotPlugInfoExtend> list2 = new List<RegistryHotPlugInfoExtend>();
		CancellationToken cancellationToken = (flag ? ResetUpgradeCheckToken() : CancellationToken.None);
		int num = 1;
		foreach (RegistryHotPlugInfo item in obj)
		{
			RegistryHotPlugInfoExtend registryHotPlugInfoExtend = item as RegistryHotPlugInfoExtend;
			if (registryHotPlugInfoExtend == null)
			{
				registryHotPlugInfoExtend = new RegistryHotPlugInfoExtend(item);
				registryHotPlugInfoExtend.IsUpgrade = null;
				registryHotPlugInfoExtend.UpgradFiles = new List<ServerFileAttributes>();
				registryHotPlugInfoExtend.UpgradeImage = null;
				registryHotPlugInfoExtend.UpgradeInfo = null;
				list2.Add(registryHotPlugInfoExtend);
			}
			registryHotPlugInfoExtend.No = num++;
			RegistryHotPlugInfos.Add((RegistryHotPlugInfo)(object)registryHotPlugInfoExtend);
		}
		if (flag && list2.Count > 0)
		{
			LoadUpgradeInfoAsync(list2, cancellationToken);
		}
	}

	private CancellationToken ResetUpgradeCheckToken()
	{
		CancelUpgradeCheck();
		_upgradeCheckCts = new CancellationTokenSource();
		_upgradeCheckLogged = 0;
		return _upgradeCheckCts.Token;
	}

	private void CancelUpgradeCheck()
	{
		_upgradeCheckCts?.Cancel();
		_upgradeCheckCts?.Dispose();
		_upgradeCheckCts = null;
	}

	private async Task LoadUpgradeInfoAsync(IReadOnlyList<RegistryHotPlugInfoExtend> plugins, CancellationToken cancellationToken)
	{
		SemaphoreSlim semaphore = new SemaphoreSlim(4, 4);
		try
		{
			Task[] tasks = ((IEnumerable<RegistryHotPlugInfoExtend>)plugins).Select((Func<RegistryHotPlugInfoExtend, Task>)(async (RegistryHotPlugInfoExtend plugin) =>
			{
				await semaphore.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				try
				{
					await LoadUpgradeInfoCoreAsync(plugin, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				finally
				{
					semaphore.Release();
				}
			})).ToArray();
			try
			{
				await Task.WhenAll(tasks).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
			}
		}
		finally
		{
			if (semaphore != null)
			{
				((IDisposable)semaphore).Dispose();
			}
		}
	}

	private async Task LoadUpgradeInfoCoreAsync(RegistryHotPlugInfoExtend plugin, CancellationToken cancellationToken)
	{
		new List<ServerFileAttributes>();
		List<ServerFileAttributes> newer;
		try
		{
			newer = UpgradeHelper.GetNewer(await _webDavService.GetFilesAsync($"/{"plugins"}/{((HotPlugInfo)plugin).HotPlugId}/{UpgradeHelper.AnalyseMainVersion(((HotPlugInfo)plugin).Version)}", cancellationToken).ConfigureAwait(continueOnCapturedContext: false), ((HotPlugInfo)plugin).Version);
		}
		catch (OperationCanceledException)
		{
			return;
		}
		catch (Exception exception)
		{
			if (Interlocked.Exchange(ref _upgradeCheckLogged, 1) == 0)
			{
				_logger.LogWarning(exception, "获取插件更新失败: {HotPlugId}", ((HotPlugInfo)plugin).HotPlugId);
			}
			else
			{
				_logger.LogDebug(exception, "获取插件更新失败: {HotPlugId}", ((HotPlugInfo)plugin).HotPlugId);
			}
			newer = new List<ServerFileAttributes>();
		}
		await UpdatePluginUpgradeStateAsync(plugin, newer, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task UpdatePluginUpgradeStateAsync(RegistryHotPlugInfoExtend plugin, List<ServerFileAttributes> newer, CancellationToken cancellationToken)
	{
		System.Windows.Application current = System.Windows.Application.Current;
		Dispatcher val = ((current != null) ? ((DispatcherObject)current).Dispatcher : null);
		if (val != null && !val.CheckAccess())
		{
			await val.InvokeAsync((Action)(() =>
			{
				ApplyUpgradeState(plugin, newer);
			}), (DispatcherPriority)4, cancellationToken);
		}
		else
		{
			ApplyUpgradeState(plugin, newer);
		}
	}

	private void ApplyUpgradeState(RegistryHotPlugInfoExtend plugin, List<ServerFileAttributes> newer)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		plugin.UpgradFiles = newer;
		plugin.IsUpgrade = plugin.UpgradFiles.Count > 0;
		if (plugin.IsUpgrade == true)
		{
			plugin.UpgradeImage = UpgradeImage;
			ILanguageRoot root = LanguageManager.Instance.Root;
			object[] array = new object[1];
			ServerFileAttributes val = plugin.UpgradFiles.Last();
			array[0] = val.Version;
			plugin.UpgradeInfo = root["Plugin:PluginUpgradeVersionInfo", array];
		}
		else
		{
			plugin.UpgradeImage = null;
			plugin.UpgradeInfo = null;
		}
	}

	private void OnSearch()
	{
		RefreshData(_allRegistryHotPlugInfo.Where((RegistryHotPlugInfo p) => (((HotPlugInfo)p).HotPlugName != null && ((HotPlugInfo)p).HotPlugName.Contains(InputText)) || (((HotPlugInfo)p).Category != null && ((HotPlugInfo)p).Category.Contains(InputText)) || (((HotPlugInfo)p).Description != null && ((HotPlugInfo)p).Description.Contains(InputText))));
	}
}
