using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Ao.Lang.Runtime;
using CMS.Supervisor.Services;
using CMS.Supervisor.Views.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
using Wpf.Ui.Common.Interfaces;
using Wpf.Ui.Mvvm.Contracts;

namespace CMS.Supervisor.ViewModels;

internal class BackupManagerViewModel : ObservableObject, INavigationAware
{
	private readonly TimerBackupManager timerBackupManager;

	private BackupModel? backupMode;

	private readonly SemaphoreSlim _semaphoreSlim = new SemaphoreSlim(1);

	private readonly ISnackbarService _snackbarService;

	[ObservableProperty]
	private bool canModify;

	[ObservableProperty]
	private bool enable;

	[ObservableProperty]
	private bool modifySub;

	[ObservableProperty]
	private string? fileStorePath;

	[ObservableProperty]
	private string? planText;

	[ObservableProperty]
	private int keepFile;

	[ObservableProperty]
	private bool failRetry;

	[ObservableProperty]
	private int retryMinutes;

	[ObservableProperty]
	private int retryCount;

	[ObservableProperty]
	private string? logPath;

	[ObservableProperty]
	private bool isVision;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? settingBackupCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? copyBackupPathCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? copyLogPathCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? selectBackupPathCommand;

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
	public bool Enable
	{
		get
		{
			return enable;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(enable, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Enable);
				enable = value;
				OnEnableChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Enable);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ModifySub
	{
		get
		{
			return modifySub;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(modifySub, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ModifySub);
				modifySub = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ModifySub);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string? FileStorePath
	{
		get
		{
			return fileStorePath;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(fileStorePath, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.FileStorePath);
				fileStorePath = value;
				OnFileStorePathChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.FileStorePath);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string? PlanText
	{
		get
		{
			return planText;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(planText, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PlanText);
				planText = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PlanText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public int KeepFile
	{
		get
		{
			return keepFile;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(keepFile, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.KeepFile);
				keepFile = value;
				OnKeepFileChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.KeepFile);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool FailRetry
	{
		get
		{
			return failRetry;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(failRetry, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.FailRetry);
				failRetry = value;
				OnFailRetryChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.FailRetry);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public int RetryMinutes
	{
		get
		{
			return retryMinutes;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(retryMinutes, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RetryMinutes);
				retryMinutes = value;
				OnRetryMinutesChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RetryMinutes);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public int RetryCount
	{
		get
		{
			return retryCount;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(retryCount, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RetryCount);
				retryCount = value;
				OnRetryCountChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RetryCount);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string? LogPath
	{
		get
		{
			return logPath;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(logPath, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LogPath);
				logPath = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LogPath);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsVision
	{
		get
		{
			return isVision;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(isVision, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsVision);
				isVision = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsVision);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand SettingBackupCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = settingBackupCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)SettingBackup);
				RelayCommand val2 = val;
				settingBackupCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand CopyBackupPathCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = copyBackupPathCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)CopyBackupPath);
				AsyncRelayCommand val2 = val;
				copyBackupPathCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand CopyLogPathCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = copyLogPathCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)CopyLogPath);
				AsyncRelayCommand val2 = val;
				copyLogPathCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand SelectBackupPathCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = selectBackupPathCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)SelectBackupPath);
				RelayCommand val2 = val;
				selectBackupPathCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	public BackupManagerViewModel(bool isVision, bool canModify)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(Path.Combine(AppContext.BaseDirectory, "logs", "autobackup"));
		if (!directoryInfo.Exists)
		{
			directoryInfo.Create();
		}
		LogPath = directoryInfo.FullName;
		IsVision = isVision;
		timerBackupManager = App.AppServiceScope.ServiceProvider.GetRequiredService<TimerBackupManager>();
		LanguageManager.Instance.CultureInfoChanged += OnCultureInfoChanged;
		CanModify = canModify;
		_snackbarService = App.AppServiceScope.ServiceProvider.GetRequiredService<ISnackbarService>();
		UpdateVm();
		OnNavigatedTo();
	}

	private void OnCultureInfoChanged(CultureInfo obj)
	{
		backupMode = timerBackupManager.GetBackupMode();
		PlanText = GeneratePlanText(backupMode);
	}

	private string GeneratePlanText(BackupModel model)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected I4, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Invalid comparison between Unknown and I4
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Invalid comparison between Unknown and I4
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(model.Backup.StartTime);
		stringBuilder.Append(", ");
		if ((int)model.Backup.Type == 0)
		{
			stringBuilder.Append(LanguageManager.Instance.Root["BackupPlanManager:Pre", Array.Empty<object>()]);
			stringBuilder.Append(model.Backup.Interval);
			TimerBackupType type = model.Backup.Type;
			switch ((int)type)
			{
			case 0:
				stringBuilder.Append(LanguageManager.Instance.Root["BackupPlanManager:Day", Array.Empty<object>()]);
				break;
			case 1:
				stringBuilder.Append(LanguageManager.Instance.Root["BackupPlanManager:Week", Array.Empty<object>()]);
				break;
			case 2:
				stringBuilder.Append(LanguageManager.Instance.Root["BackupPlanManager:Month", Array.Empty<object>()]);
				break;
			}
		}
		if ((int)model.Backup.Type != 0)
		{
			if ((int)model.Backup.Type == 1)
			{
				stringBuilder.Append(string.Join("、", model.Backup.SelectWeekDay.OrderBy((int x) => (x != 1) ? x : 999).Select(GetWeek)));
			}
			else if ((int)model.Backup.Type == 2)
			{
				if (Enumerable.Contains(model.Backup.SelectMonthDay, -1))
				{
					stringBuilder.Append(LanguageManager.Instance.Root["BackupPlanManager:LastDay", Array.Empty<object>()]);
				}
				else
				{
					string hao = LanguageManager.Instance.Root["BackupPlanManager:Hao", Array.Empty<object>()];
					stringBuilder.Append(string.Join("、", model.Backup.SelectMonthDay.Select((int x) => $"{x}{hao}")));
				}
			}
		}
		return stringBuilder.ToString();
	}

	private static string GetWeek(int index)
	{
		return index switch
		{
			1 => LanguageManager.Instance.Root["BackupPlanManager:Sunday", Array.Empty<object>()], 
			2 => LanguageManager.Instance.Root["BackupPlanManager:Monday", Array.Empty<object>()], 
			3 => LanguageManager.Instance.Root["BackupPlanManager:Tuesday", Array.Empty<object>()], 
			4 => LanguageManager.Instance.Root["BackupPlanManager:Wednesday", Array.Empty<object>()], 
			5 => LanguageManager.Instance.Root["BackupPlanManager:Thursday", Array.Empty<object>()], 
			6 => LanguageManager.Instance.Root["BackupPlanManager:Friday", Array.Empty<object>()], 
			7 => LanguageManager.Instance.Root["BackupPlanManager:Saturday", Array.Empty<object>()], 
			_ => string.Empty, 
		};
	}

	public void UpdateVm()
	{
		backupMode = timerBackupManager.GetBackupMode();
		backupMode.LogPath = LogPath;
		Enable = backupMode.Enable;
		FileStorePath = backupMode.BackupPath;
		KeepFile = backupMode.KeepFile;
		FailRetry = backupMode.FailRetry;
		RetryMinutes = backupMode.RetryMinutes;
		RetryCount = backupMode.RetryCount;
		LogPath = backupMode.LogPath;
		PlanText = GeneratePlanText(backupMode);
	}

	[RelayCommand]
	private void SettingBackup()
	{
		TimerBackup backup = backupMode.Backup.Clone();
		if (new TimerSettingView(backup).ShowDialog() == true)
		{
			backupMode.Backup = backup;
			timerBackupManager.SetBackupMode(backupMode);
		}
		UpdateVm();
	}

	[RelayCommand]
	private async Task CopyBackupPath()
	{
		bool flag = _semaphoreSlim.CurrentCount == 0;
		if (!flag)
		{
			flag = !(await _semaphoreSlim.WaitAsync(1000));
		}
		if (flag || backupMode == null)
		{
			return;
		}
		try
		{
			Clipboard.SetText(backupMode.BackupPath);
			_snackbarService.Show(string.Empty, LanguageManager.Instance.Root["Server:Message:SuccessfullyCopied", Array.Empty<object>()]);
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
	private async Task CopyLogPath()
	{
		bool flag = _semaphoreSlim.CurrentCount == 0;
		if (!flag)
		{
			flag = !(await _semaphoreSlim.WaitAsync(1000));
		}
		if (flag || backupMode == null)
		{
			return;
		}
		try
		{
			Clipboard.SetText(backupMode.LogPath);
			_snackbarService.Show(string.Empty, LanguageManager.Instance.Root["Server:Message:SuccessfullyCopied", Array.Empty<object>()]);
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
	private void SelectBackupPath()
	{
		OpenFolderDialog openFolderDialog = new OpenFolderDialog();
		if (openFolderDialog.ShowDialog() == true)
		{
			backupMode.BackupPath = openFolderDialog.FolderName;
			timerBackupManager.SetBackupMode(backupMode);
			UpdateVm();
		}
	}

	public void OnNavigatedTo()
	{
		UpdateVm();
		CanModify = !App.AppServiceScope.ServiceProvider.GetRequiredService<ProcessService>().Running;
		ModifySub = CanModify;
	}

	public void OnNavigatedFrom()
	{
		OnNavigatedTo();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnEnableChanged(bool value)
	{
		backupMode.Enable = value;
		timerBackupManager.SetBackupMode(backupMode);
		ModifySub = value;
		UpdateVm();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnFileStorePathChanged(string? value)
	{
		backupMode.BackupPath = value;
		timerBackupManager.SetBackupMode(backupMode);
		UpdateVm();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnKeepFileChanged(int value)
	{
		backupMode.KeepFile = value;
		timerBackupManager.SetBackupMode(backupMode);
		UpdateVm();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnFailRetryChanged(bool value)
	{
		backupMode.FailRetry = value;
		timerBackupManager.SetBackupMode(backupMode);
		UpdateVm();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnRetryMinutesChanged(int value)
	{
		backupMode.RetryMinutes = value;
		timerBackupManager.SetBackupMode(backupMode);
		UpdateVm();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnRetryCountChanged(int value)
	{
		backupMode.RetryCount = value;
		timerBackupManager.SetBackupMode(backupMode);
		UpdateVm();
	}
}
