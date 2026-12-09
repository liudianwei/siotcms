using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Ao.Lang.Runtime;
using CMS.Supervisor.Models.Consts;
using CMS.Supervisor.Models.OnlineUpdate;
using CMS.Supervisor.RemoteServices.Dtos;
using CMS.Supervisor.RemoteServices.Interfaces;
using CMS.Supervisor.Services;
using CMS.Supervisor.Views.OnlineUpdate;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Wpf.Ui.Controls;
using Wpf.Ui.Mvvm.Contracts;
using MessageBox = Wpf.Ui.Controls.MessageBox;

namespace CMS.Supervisor.ViewModels.OnlineUpdate;

public class UpdateWindowViewModel : ObservableObject
{
	private readonly IServiceProvider _serviceProvider;

	private readonly IOperationRemoteService _operationRemoteService;

	private readonly ILogger _logger;

	private readonly IConfiguration _configuration;

	private readonly IDialogService dialogService;

	private readonly UpdateService _updateService;

	private List<OnlineUpdateResDto> _updateItems = new List<OnlineUpdateResDto>();

	private string _updateTypeStr = "版本";

	private AppType _appType;

	private string _updateInfoPath = Path.Combine(AppConst.TargetAppPath, "UpdateInfo.json");

	private Task task;

	[ObservableProperty]
	private string _versionInfo = string.Empty;

	[ObservableProperty]
	private string _updateType = string.Empty;

	[ObservableProperty]
	private string _updateContent = string.Empty;

	[ObservableProperty]
	private bool _skipVersionBtnIsEnabled = true;

	[ObservableProperty]
	private bool _ignoreBtnIsEnabled = true;

	[ObservableProperty]
	private bool _updateBtnIsEnabled = true;

	private int updateLocker;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? ignoreIncrementCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? switchProcessCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? skipVersionIncrementCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? updateIncrementCommand;

	public UpdateWindow? CurrentWindow { get; set; }

	public Task Task => task;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string VersionInfo
	{
		get
		{
			return _versionInfo;
		}
		[MemberNotNull("_versionInfo")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_versionInfo, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.VersionInfo);
				_versionInfo = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.VersionInfo);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string UpdateType
	{
		get
		{
			return _updateType;
		}
		[MemberNotNull("_updateType")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_updateType, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.UpdateType);
				_updateType = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.UpdateType);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string UpdateContent
	{
		get
		{
			return _updateContent;
		}
		[MemberNotNull("_updateContent")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_updateContent, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.UpdateContent);
				_updateContent = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.UpdateContent);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool SkipVersionBtnIsEnabled
	{
		get
		{
			return _skipVersionBtnIsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_skipVersionBtnIsEnabled, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SkipVersionBtnIsEnabled);
				_skipVersionBtnIsEnabled = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SkipVersionBtnIsEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IgnoreBtnIsEnabled
	{
		get
		{
			return _ignoreBtnIsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_ignoreBtnIsEnabled, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IgnoreBtnIsEnabled);
				_ignoreBtnIsEnabled = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IgnoreBtnIsEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool UpdateBtnIsEnabled
	{
		get
		{
			return _updateBtnIsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_updateBtnIsEnabled, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.UpdateBtnIsEnabled);
				_updateBtnIsEnabled = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.UpdateBtnIsEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand IgnoreIncrementCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = ignoreIncrementCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnIgnoreIncrement);
				RelayCommand val2 = val;
				ignoreIncrementCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand SwitchProcessCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = switchProcessCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnSwitchProcess);
				RelayCommand val2 = val;
				switchProcessCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand SkipVersionIncrementCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = skipVersionIncrementCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnSkipVersionIncrement);
				RelayCommand val2 = val;
				skipVersionIncrementCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand UpdateIncrementCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = updateIncrementCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnUpdateIncrement);
				RelayCommand val2 = val;
				updateIncrementCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	public event EventHandler StartProcess;

	public event EventHandler<string>? ContentChanged;

	public UpdateWindowViewModel(IServiceProvider serviceProvider, IOperationRemoteService operationRemoteService, ILogger<UpdateWindowViewModel> logger, IConfiguration configuration, IDialogService dialogService, UpdateService updateService)
	{
		_serviceProvider = serviceProvider;
		_operationRemoteService = operationRemoteService;
		_logger = logger;
		_configuration = configuration;
		this.dialogService = dialogService;
		_updateService = updateService;
	}

	public async Task InitInfo()
	{
		UpdateInfoDto val = await _updateService.GetUpdatInfo();
		VersionInfo = val.VersionInfo;
		UpdateType = val.UpdateType;
		UpdateContent = val.UpdateContent;
		_updateItems = val.UpdateItems;
		_updateTypeStr = val.UpdateType;
		_logger.LogInformation("333UpdateContent信息:" + UpdateContent);
		ContentChanged?.Invoke(this, UpdateContent);
	}

	[RelayCommand]
	private void OnIgnoreIncrement()
	{
		_updateService.SwitchProcess();
	}

	[RelayCommand]
	private void OnSwitchProcess()
	{
		_updateService.SwitchProcess();
	}

	[RelayCommand]
	private void OnSkipVersionIncrement()
	{
		_updateService.SkipVersion(_updateItems).Wait();
	}

	[RelayCommand]
	public void OnUpdateIncrement()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected Obj, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected Obj, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected Obj, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected Obj, but got Unknown
		//IL_00c4: Expected Obj, but got Unknown
		if (Interlocked.CompareExchange(ref updateLocker, 1, 0) != 0)
		{
			return;
		}
		try
		{
			if (ShareMemory.GetIsRunning())
			{
				MessageBox val = new MessageBox
				{
					ButtonLeftName = LanguageManager.Instance.Root["Updater:Tips:Close", Array.Empty<object>()],
					ButtonRightName = LanguageManager.Instance.Root["Updater:Tips:Cancel", Array.Empty<object>()]
				};
				((ContentControl)val).Content = new TextBlock
				{
					Text = LanguageManager.Instance.Root["Updater:Tips:ServerIsRunning", Array.Empty<object>()],
					HorizontalAlignment = HorizontalAlignment.Center,
					VerticalAlignment = VerticalAlignment.Center
				};
				((Control)val).HorizontalContentAlignment = HorizontalAlignment.Center;
				((FrameworkElement)val).HorizontalAlignment = HorizontalAlignment.Center;
				((Control)val).VerticalContentAlignment = VerticalAlignment.Center;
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
			}
			ShareMemory.SetClose(true);
			bool stop = false;
			Task task = System.Threading.Tasks.Task.Delay(TimeSpan.FromSeconds(30.0));
			if (System.Threading.Tasks.Task.WhenAny(System.Threading.Tasks.Task.Factory.StartNew(() =>
			{
				while (!stop && ShareMemory.GetIsRunning())
				{
				}
			}), task) == task)
			{
				_logger.LogError("等待关闭程序服务超时");
				System.Windows.MessageBox.Show(LanguageManager.Instance.Root["Updater:Tips:WaitTimeout", Array.Empty<object>()]);
				return;
			}
			IgnoreBtnIsEnabled = false;
			UpdateBtnIsEnabled = false;
			((Window)(object)new UpdateProcessWindow(_updateItems, _logger, _updateTypeStr, _updateInfoPath, dialogService, _updateService)).Show();
			StartProcess?.Invoke(this, EventArgs.Empty);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex.ToString(), "更新程序出现异常");
		}
		finally
		{
			Interlocked.Exchange(ref updateLocker, 0);
		}
	}
}
