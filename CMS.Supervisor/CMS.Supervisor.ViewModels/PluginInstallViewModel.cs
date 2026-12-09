using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Ao.Lang.Runtime;
using CMS.HotPlug.Core;
using CMS.HotPlug.Core.Models;
using CMS.HotPlug.Manager;
using CMS.HotPlug.Manager.Models;
using CMS.Supervisor.Models;
using CMS.Supervisor.Services;
using CMS.Supervisor.Utils;
using CMS.Supervisor.Views.Windows;
using HttpDownloadInfo = CMS.Supervisor.Services.UpdateService.HttpDownloadInfo;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Wpf.Ui.Mvvm.Contracts;

namespace CMS.Supervisor.ViewModels;

public class PluginInstallViewModel : ObservableObject
{
	private ImageSource UpgradeImage = new BitmapImage(new Uri("/Resources/Images/icon_up.png", UriKind.Relative));

	private ImageSource DowngradeImage = new BitmapImage(new Uri("/Resources/Images/icon_down.png", UriKind.Relative));

	private ImageSource AddImage = new BitmapImage(new Uri("/Resources/Images/icon_add.png", UriKind.Relative));

	private ImageSource NormalImage = new BitmapImage(new Uri("/Resources/Images/icon_equal.png", UriKind.Relative));

	private readonly ISnackbarService _snackbarService;

	private readonly UpdateService _updateService;

	private bool _isInitialized;

	private List<IHotPlugManager> _managers;

	private CancellationTokenSource cts = new CancellationTokenSource();

	[ObservableProperty]
	private string selectedPluginPath;

	private ObservableCollection<RegistryHotPlugInfo> registryHotPlugInfos = new ObservableCollection<RegistryHotPlugInfo>();

	private bool isAllChecked;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? confirmCommand;

	public Window View { get; set; }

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
	public string SelectedPluginPath
	{
		get
		{
			return selectedPluginPath;
		}
		[MemberNotNull("selectedPluginPath")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(selectedPluginPath, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedPluginPath);
				selectedPluginPath = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedPluginPath);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ConfirmCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = confirmCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)OnConfirm);
				AsyncRelayCommand val2 = val;
				confirmCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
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

	public PluginInstallViewModel(ISnackbarService snackbarService, UpdateService updateService)
	{
		_snackbarService = snackbarService;
		_updateService = updateService;
		_managers = new List<IHotPlugManager>();
	}

	private bool? VersionCompare(string? localVersion, string? newVersion)
	{
		localVersion = localVersion.TrimStart('v', 'V');
		newVersion = newVersion.TrimStart('v', 'V');
		Version version = new Version(localVersion);
		Version version2 = new Version(newVersion);
		if (version2 == version)
		{
			return null;
		}
		return version2 > version;
	}

	internal async Task OnSelectedAndInstall()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Multiselect = true;
		openFileDialog.DefaultExt = ".cmsplugs";
		openFileDialog.Filter = "cmsplugs|*.cmsplugs";
		if (openFileDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		RegistryHotPlugInfos.Clear();
		string[] fileNames = openFileDialog.FileNames;
		for (int i = 0; i < fileNames.Length; i++)
		{
			string text = (SelectedPluginPath = fileNames[i]);
			try
			{
				IHotPlugManager _manager = HotPlugManager.Create((Action<HotPlugManagerOptions>)((HotPlugManagerOptions options) =>
				{
					options.AppPath = Environment.CurrentDirectory;
				}));
				_managers.Add(_manager);
				_manager.AppointZipManager(text);
				HotPlugManager zipManager = _manager.ZipManager;
				IEnumerable<RegistryHotPlugInfo> enumerable = ((zipManager != null) ? zipManager.GetHotPlugInfos() : null);
				if (enumerable == null)
				{
					continue;
				}
				int index = 1;
				foreach (RegistryHotPlugInfo info in enumerable)
				{
					IEnumerable<RegistryHotPlugInfo> hotPlugInfos = _manager.GetHotPlugInfos();
					RegistryHotPlugInfoExtend registryHotPlugInfoExtend = new RegistryHotPlugInfoExtend(info)
					{
						IsChecked = true,
						No = index++
					};
					object obj;
					if (hotPlugInfos == null)
					{
						obj = null;
					}
					else
					{
						RegistryHotPlugInfo? val = hotPlugInfos.FirstOrDefault((RegistryHotPlugInfo p) => ((HotPlugInfo)p).HotPlugId == ((HotPlugInfo)info).HotPlugId);
						obj = ((val != null) ? ((HotPlugInfo)val).Version : null);
					}
					string text3 = (string)obj;
					string version = ((HotPlugInfo)info).Version;
					if (string.IsNullOrEmpty(text3) || string.IsNullOrEmpty(version))
					{
						registryHotPlugInfoExtend.UpgradeImage = AddImage;
					}
					else
					{
						registryHotPlugInfoExtend.IsUpgrade = VersionCompare(text3, version);
						if (text3 != null)
						{
							PluginConfict pluginConfict = new PluginConfict(info);
							pluginConfict.ShowDialog();
							if (pluginConfict.IsReplace)
							{
								registryHotPlugInfoExtend.IsUpgrade = true;
							}
							else if (!pluginConfict.KeepHight || registryHotPlugInfoExtend.IsUpgrade != true)
							{
								continue;
							}
						}
						if (!registryHotPlugInfoExtend.IsUpgrade.HasValue)
						{
							registryHotPlugInfoExtend.UpgradeImage = NormalImage;
						}
						else
						{
							registryHotPlugInfoExtend.UpgradeImage = ((registryHotPlugInfoExtend.IsUpgrade == true) ? UpgradeImage : DowngradeImage);
						}
					}
					ProgressViewModel processVM = new ProgressViewModel();
					ProgressView progressView = new ProgressView(processVM, () =>
					{
						cts.Cancel();
					});
					((Window)(object)progressView).Show();
					((Window)(object)progressView).Owner = View;
					InstallResult val2 = await _manager.ZipManager.InstallHotPlugs((IEnumerable<string>)new string[1] { ((HotPlugInfo)registryHotPlugInfoExtend).HotPlugId }, (Action<Progress>)((Progress progress) =>
					{
						processVM.ProcessPercentage = progress.Percentage;
					}), cts.Token);
					if (val2 == null || !val2.AllSucceed)
					{
						IEnumerable<string> enumerable2 = ((val2 == null) ? null : val2.Results?.SelectMany((HotPlugInstallResult p) => p.ResultDetails)?.Where((HotPlugDetailInstallResult p) => p == null || !p.IsSucceed)?.Select((HotPlugDetailInstallResult p) => p.ErrorMsg));
						_snackbarService.Show(LanguageManager.Instance.Root["Plugin:Tips:OperationFailed", Array.Empty<object>()], ((enumerable2 == null) ? "" : string.Join(",\r\n", enumerable2)) ?? "");
					}
				}
				IsAllChecked = true;
			}
			catch (Exception ex)
			{
				_snackbarService.Show(LanguageManager.Instance.Root["Plugin:Tips:ErrorTitle", Array.Empty<object>()], ex.Message);
				break;
			}
		}
	}

	[RelayCommand]
	internal async Task OnConfirm()
	{
		IEnumerable<string> listSelected = RegistryHotPlugInfos.Select((RegistryHotPlugInfo p) => ((HotPlugInfo)p).HotPlugId);
		if (listSelected == null || !listSelected.Any() || _managers.Count == 0)
		{
			return;
		}
		foreach (IHotPlugManager manager in _managers)
		{
			if (manager.ZipManager == null)
			{
				continue;
			}
			ProgressViewModel processVM = new ProgressViewModel();
			ProgressView progressView = new ProgressView(processVM, () =>
			{
				cts.Cancel();
			});
			((Window)(object)progressView).Show();
			((Window)(object)progressView).Owner = View;
			InstallResult val = await manager.ZipManager.InstallHotPlugs(listSelected, (Action<Progress>)((Progress progress) =>
			{
				processVM.ProcessPercentage = progress.Percentage;
			}), cts.Token);
			if (val == null || !val.AllSucceed)
			{
				IEnumerable<string> enumerable = ((val == null) ? null : val.Results?.SelectMany((HotPlugInstallResult p) => p.ResultDetails)?.Where((HotPlugDetailInstallResult p) => p == null || !p.IsSucceed)?.Select((HotPlugDetailInstallResult p) => p.ErrorMsg));
				_snackbarService.Show(LanguageManager.Instance.Root["Plugin:Tips:OperationFailed", Array.Empty<object>()], ((enumerable == null) ? "" : string.Join(",\r\n", enumerable)) ?? "");
				break;
			}
		}
	}

	internal async Task OnUpgradeAsync(IEnumerable<string> hotPluginIds)
	{
		try
		{
			foreach (RegistryHotPlugInfoExtend registryHotPlugInfo in (from e in RegistryHotPlugInfos.OfType<RegistryHotPlugInfoExtend>()
				where e.UpgradFiles.Count > 0 && hotPluginIds.Contains(((HotPlugInfo)e).HotPlugId)
				select e).ToList())
			{
				ProgressViewModel processVM = new ProgressViewModel
				{
					Title = LanguageManager.Instance.Root["Plugin:PluginUpgrade", Array.Empty<object>()]
				};
				ProgressView progressView = new ProgressView(processVM, () =>
				{
					cts.Cancel();
				});
				((Window)(object)progressView).Show();
				((Window)(object)progressView).Owner = View;
				int okCount = 0;
				double lastProc = 0.0;
				double pre = 1.0 / (double)registryHotPlugInfo.UpgradFiles.Count / 2.0;
				foreach (ServerFileAttributes upgradFile in registryHotPlugInfo.UpgradFiles)
				{
					ServerFileAttributes current = upgradFile;
					double curr = pre * (double)okCount * 100.0;
					string text = HttpUtility.UrlDecode(current.Url);
					string text2 = Path.Combine(AppContext.BaseDirectory, "temp");
					FileUtilHelper.CreateDirectory(text2);
					string fileNameNoExtension = FileUtilHelper.GetFileNameNoExtension(text);
					Progress<HttpDownloadInfo> progress = new Progress<HttpDownloadInfo>((HttpDownloadInfo info) =>
					{
						lastProc = curr + pre * info.Rate;
						processVM.ProcessPercentage = lastProc;
					});
					string localFile = await _updateService.DownLoadAsync(text, ((HotPlugInfo)registryHotPlugInfo).HotPlugName, (IProgress<HttpDownloadInfo>)progress, text2, fileNameNoExtension);
					okCount++;
					curr = pre * (double)okCount * 100.0;
					IHotPlugManager val = HotPlugManager.Create((Action<HotPlugManagerOptions>)((HotPlugManagerOptions options) =>
					{
						options.AppPath = Environment.CurrentDirectory;
					}));
					_managers.Add(val);
					val.AppointZipPatchManager(localFile);
					InstallResult val2 = await val.ZipManager.UpgradeHotPlugs(((HotPlugInfo)registryHotPlugInfo).HotPlugId, (Action<Progress>)((Progress val3) =>
					{
						lastProc = curr + pre * val3.Percentage;
						processVM.ProcessPercentage = lastProc;
					}), cts.Token);
					if (val2 == null || !val2.AllSucceed)
					{
						IEnumerable<string> enumerable = ((val2 == null) ? null : val2.Results?.SelectMany((HotPlugInstallResult p) => p.ResultDetails)?.Where((HotPlugDetailInstallResult p) => p == null || !p.IsSucceed)?.Select((HotPlugDetailInstallResult p) => p.ErrorMsg));
						_snackbarService.Show(LanguageManager.Instance.Root["Plugin:Tips:OperationFailed", Array.Empty<object>()], ((enumerable == null) ? "" : string.Join(",\r\n", enumerable)) ?? "");
					}
					File.Delete(localFile);
					okCount++;
				}
			}
		}
		catch (Exception ex)
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Plugin:Tips:ErrorTitle", Array.Empty<object>()], ex.Message);
		}
	}
}
