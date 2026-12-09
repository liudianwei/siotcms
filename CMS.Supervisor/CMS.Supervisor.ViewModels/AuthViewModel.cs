using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Drawing.Imaging;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Ao.Lang.Runtime;
using CMS.Framework.Authorization;
using CMS.Framework.Authorization.Enums;
using CMS.Framework.Authorization.Models.DTOs;
using CMS.Framework.Authorization.Utils;
using CMS.Supervisor.Events;
using CMS.Supervisor.Models;
using CMS.Supervisor.Services;
using CMS.Supervisor.Utils;
using CMS.Supervisor.Views.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.Configuration;
using Microsoft.Win32;
using QRCoder;
using Wpf.Ui.Common;
using Wpf.Ui.Common.Interfaces;
using Wpf.Ui.Mvvm.Contracts;

using Clipboard = System.Windows.Clipboard;

namespace CMS.Supervisor.ViewModels;

public class AuthViewModel : ObservableObject, INavigationAware, IRecipient<AuthorizationEvent>
{
	private bool _isInitialized;

	private readonly ISnackbarService _snackbarService;

	private readonly ProcessService _processService;

	private readonly AppDataRepository _appRepository;

	private readonly IConfiguration _configuration;

	private readonly AuthBuilderService _authBuilder;

	private readonly SemaphoreSlim _semaphoreSlim = new SemaphoreSlim(1);

	private readonly IAuthorizationInfoService _authorizationInfoService;

	private readonly IAuthorizationService _authorizationService;

	private ServerStartOptions _serverHostStartOptions;

	[ObservableProperty]
	private string _sn = MachineId.Value();

	[ObservableProperty]
	private string _authSn;

	[ObservableProperty]
	private string _status = string.Empty;

	[ObservableProperty]
	private string _expireTime = string.Empty;

	[ObservableProperty]
	private ImageSource _qrCode;

	[ObservableProperty]
	private string? _iotDeviceId;

	[ObservableProperty]
	private string? _oriSecKey;

	[ObservableProperty]
	private string? _currentAuth;

	[ObservableProperty]
	private Visibility _activedShow;

	[ObservableProperty]
	private Visibility _authShow;

	[ObservableProperty]
	private Visibility _onlineUpdateShow;

	[ObservableProperty]
	private Visibility _fileUpdateShow;

	[ObservableProperty]
	private bool _active;

	[ObservableProperty]
	private Visibility _failReasonShow;

	[ObservableProperty]
	private string? failReason;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? copySNCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? copyAuthSNCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? getIotDeviceCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? activateCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? activeKeyAuthCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? hardwareAuthCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? onlineUpdateCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? revokeAuthCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? authFileUpdateCommand;

	public string SubscriberName
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string Sn
	{
		get
		{
			return _sn;
		}
		[MemberNotNull("_sn")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_sn, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Sn);
				_sn = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Sn);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string AuthSn
	{
		get
		{
			return _authSn;
		}
		[MemberNotNull("_authSn")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_authSn, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AuthSn);
				_authSn = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AuthSn);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string Status
	{
		get
		{
			return _status;
		}
		[MemberNotNull("_status")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_status, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Status);
				_status = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Status);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string ExpireTime
	{
		get
		{
			return _expireTime;
		}
		[MemberNotNull("_expireTime")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_expireTime, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ExpireTime);
				_expireTime = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ExpireTime);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public ImageSource QrCode
	{
		get
		{
			return _qrCode;
		}
		[MemberNotNull("_qrCode")]
		set
		{
			if (!EqualityComparer<ImageSource>.Default.Equals(_qrCode, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.QrCode);
				_qrCode = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.QrCode);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string? IotDeviceId
	{
		get
		{
			return _iotDeviceId;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_iotDeviceId, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IotDeviceId);
				_iotDeviceId = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IotDeviceId);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string? OriSecKey
	{
		get
		{
			return _oriSecKey;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_oriSecKey, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OriSecKey);
				_oriSecKey = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OriSecKey);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string? CurrentAuth
	{
		get
		{
			return _currentAuth;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_currentAuth, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentAuth);
				_currentAuth = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentAuth);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility ActivedShow
	{
		get
		{
			return _activedShow;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_activedShow, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ActivedShow);
				_activedShow = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ActivedShow);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility AuthShow
	{
		get
		{
			return _authShow;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_authShow, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AuthShow);
				_authShow = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AuthShow);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility OnlineUpdateShow
	{
		get
		{
			return _onlineUpdateShow;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_onlineUpdateShow, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OnlineUpdateShow);
				_onlineUpdateShow = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OnlineUpdateShow);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility FileUpdateShow
	{
		get
		{
			return _fileUpdateShow;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_fileUpdateShow, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.FileUpdateShow);
				_fileUpdateShow = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.FileUpdateShow);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool Active
	{
		get
		{
			return _active;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_active, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Active);
				_active = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Active);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility FailReasonShow
	{
		get
		{
			return _failReasonShow;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_failReasonShow, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.FailReasonShow);
				_failReasonShow = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.FailReasonShow);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string? FailReason
	{
		get
		{
			return failReason;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(failReason, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.FailReason);
				failReason = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.FailReason);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand CopySNCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = copySNCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)OnCopySN);
				AsyncRelayCommand val2 = val;
				copySNCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand CopyAuthSNCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = copyAuthSNCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)OnCopyAuthSN);
				AsyncRelayCommand val2 = val;
				copyAuthSNCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand GetIotDeviceCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = getIotDeviceCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)OnGetIotDevice);
				AsyncRelayCommand val2 = val;
				getIotDeviceCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ActivateCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = activateCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)OnActivate);
				AsyncRelayCommand val2 = val;
				activateCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ActiveKeyAuthCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = activeKeyAuthCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)OnActiveKeyAuth);
				AsyncRelayCommand val2 = val;
				activeKeyAuthCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand HardwareAuthCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = hardwareAuthCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnHardwareAuth);
				RelayCommand val2 = val;
				hardwareAuthCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand OnlineUpdateCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = onlineUpdateCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)OnOnlineUpdate);
				AsyncRelayCommand val2 = val;
				onlineUpdateCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand RevokeAuthCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = revokeAuthCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)OnRevokeAuth);
				AsyncRelayCommand val2 = val;
				revokeAuthCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand AuthFileUpdateCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = authFileUpdateCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)OnAuthFileUpdate);
				RelayCommand val2 = val;
				authFileUpdateCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	public AuthViewModel(ISnackbarService snackbarService, ProcessService processService, AppDataRepository appRepository, IConfiguration configuration, AuthBuilderService authBuilder, IAuthorizationInfoService authorizationInfoService, IAuthorizationService authorizationService)
	{
		_snackbarService = snackbarService;
		_processService = processService;
		_appRepository = appRepository;
		_configuration = configuration;
		_authBuilder = authBuilder;
		_authorizationInfoService = authorizationInfoService;
		_authorizationService = authorizationService;
		UpdateAuthText();
	}

	public void OnNavigatedTo()
	{
		if (!_isInitialized)
		{
			InitializeViewModel();
		}
		_serverHostStartOptions = AppDataRepositoryExtensions.GetServerStartOptions(_appRepository);
		IotDeviceId = _serverHostStartOptions.CloudIotDevice.CloudDeviceId;
		OriSecKey = _serverHostStartOptions.CloudIotDevice.OriginalSecret;
		UpdateAuthText();
	}

	public void OnNavigatedFrom()
	{
	}

	private void InitializeViewModel()
	{
		IMessengerExtensions.RegisterAll((IMessenger)(object)WeakReferenceMessenger.Default, (object)this);
		_isInitialized = true;
	}

	[RelayCommand]
	private async Task OnCopySN()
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
			Clipboard.SetText(Sn);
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
	private async Task OnCopyAuthSN()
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
			Clipboard.SetText(AuthSn);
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
	private async Task OnGetIotDevice()
	{
		if (CheckRunningAndMessage())
		{
			(bool, string, DataCollectInfoData) tuple = await _authorizationService.GetDataCollectInfoAsync();
			if (!tuple.Item1 && tuple.Item3 == null)
			{
				_snackbarService.Show(LanguageManager.Instance.Root["App:Auth", Array.Empty<object>()], LanguageManager.Instance.Root["SLM:Tips:ErrorCheckLinked", Array.Empty<object>()]);
				return;
			}
			if (tuple.Item1 && tuple.Item3 == null)
			{
				_snackbarService.Show(LanguageManager.Instance.Root["App:Auth", Array.Empty<object>()], LanguageManager.Instance.Root["SLM:ErrorMessage", Array.Empty<object>()] + "：" + tuple.Item2 + "\r\n");
				return;
			}
			_serverHostStartOptions.CloudIotDevice = new CloudIotDevice
			{
				ServerName = tuple.Item3.IotdaHost,
				Port = tuple.Item3.IotdaPort,
				CloudDeviceId = tuple.Item3.IotDeviceId,
				OriginalSecret = tuple.Item3.OriSecKey
			};
			AppDataRepositoryExtensions.SaveServerStartOptions(_appRepository, _serverHostStartOptions);
			IotDeviceId = tuple.Item3.IotDeviceId;
			OriSecKey = tuple.Item3.OriSecKey;
			_snackbarService.Show(LanguageManager.Instance.Root["App:Auth", Array.Empty<object>()], LanguageManager.Instance.Root["SLM:Tips:GetAuthSuccess", Array.Empty<object>()]);
		}
	}

	private bool CheckRunningAndMessage()
	{
		if (_processService.Running)
		{
			_snackbarService.Show(LanguageManager.Instance.Root["App:Auth", Array.Empty<object>()], LanguageManager.Instance.Root["Auth:Tips:Running", Array.Empty<object>()]);
			return false;
		}
		return true;
	}

	private void Auth(Func<string, (bool, string?)> @do)
	{
		if (!CheckRunningAndMessage())
		{
			return;
		}
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Multiselect = false;
		openFileDialog.Title = LanguageManager.Instance.Root["Auth:SelectLicense", Array.Empty<object>()];
		openFileDialog.Filter = "Licence files (*.lic)|*.lic|All files (*.*)|*.*";
		bool? flag = openFileDialog.ShowDialog();
		if (flag.HasValue && flag.Value)
		{
			string fileName = openFileDialog.FileName;
			if (File.Exists(fileName))
			{
				(bool, string) tuple = @do(fileName);
				ShowSnackBarAuth(tuple.Item1, tuple.Item2);
				UpdateAuthText();
			}
		}
	}

	private void ShowSnackBarAuth(bool ok, string? text)
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
		{
			if (ok)
			{
				_snackbarService.Show(LanguageManager.Instance.Root["App:Auth", Array.Empty<object>()], text);
			}
			else
			{
				_snackbarService.Show(LanguageManager.Instance.Root["App:Auth", Array.Empty<object>()], text, (SymbolRegular)62450);
			}
		}));
	}

	[RelayCommand]
	private Task OnActivate()
	{
		Auth((Func<string, (bool, string?)>)_authorizationService.AuthorizeByFileLicense);
		return Task.CompletedTask;
	}

	private void UpdateAuthText()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Invalid comparison between Unknown and I4
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Invalid comparison between Unknown and I4
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Invalid comparison between Unknown and I4
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Invalid comparison between Unknown and I4
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected I4, but got Unknown
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		AuthSn = _authorizationInfoService.SerialNumber;
		ActivedShow = (((int)_authorizationInfoService.Status == 0) ? Visibility.Collapsed : Visibility.Visible);
		AuthShow = (((int)_authorizationInfoService.Status != 0) ? Visibility.Collapsed : Visibility.Visible);
		OnlineUpdateShow = (((int)_authorizationInfoService.Type == 3) ? Visibility.Collapsed : Visibility.Visible);
		FileUpdateShow = (((int)_authorizationInfoService.Type == 1) ? Visibility.Collapsed : Visibility.Visible);
		FailReasonShow = (((int)_authorizationInfoService.Status != 3 && (int)_authorizationInfoService.Status != 4) ? Visibility.Collapsed : Visibility.Visible);
		if ((int)_authorizationInfoService.Status == 4)
		{
			FailReason = LanguageManager.Instance.Root["IneffectiveType:PendingUpdated", Array.Empty<object>()];
		}
		else
		{
			FailReason = GetFailReasonText(_authorizationInfoService.IneffectiveType);
		}
		Active = (int)_authorizationInfoService.Status == 1;
		AuthorizationType type = _authorizationInfoService.Type;
		switch ((int)type - 1)
		{
		case 0:
			CurrentAuth = LanguageManager.Instance.Root["Auth:AuthMgr:KeyAuth", Array.Empty<object>()];
			break;
		case 1:
			CurrentAuth = LanguageManager.Instance.Root["Auth:AuthMgr:HardwareAuth", Array.Empty<object>()];
			break;
		case 2:
			CurrentAuth = LanguageManager.Instance.Root["Auth:AuthMgr:OfflineFileAuth", Array.Empty<object>()];
			break;
		default:
			CurrentAuth = null;
			break;
		}
		Status = GetAuthStatusText(_authorizationInfoService.Status);
		ExpireTime = GetAuthExpireTimeText(_authorizationInfoService.Status, _authorizationInfoService.IsPermanent, _authorizationInfoService.OriginalExpiredTime);
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
		{
			QrCode = GetQrCode(Sn);
		}));
		ServerStartOptions serverHostStartOptions = _serverHostStartOptions;
		object iotDeviceId;
		if (serverHostStartOptions == null)
		{
			iotDeviceId = null;
		}
		else
		{
			CloudIotDevice cloudIotDevice = serverHostStartOptions.CloudIotDevice;
			iotDeviceId = ((cloudIotDevice != null) ? cloudIotDevice.CloudDeviceId : null);
		}
		IotDeviceId = (string?)iotDeviceId;
		ServerStartOptions serverHostStartOptions2 = _serverHostStartOptions;
		object oriSecKey;
		if (serverHostStartOptions2 == null)
		{
			oriSecKey = null;
		}
		else
		{
			CloudIotDevice cloudIotDevice2 = serverHostStartOptions2.CloudIotDevice;
			oriSecKey = ((cloudIotDevice2 != null) ? cloudIotDevice2.OriginalSecret : null);
		}
		OriSecKey = (string?)oriSecKey;
	}

	private string GetFailReasonText(IneffectiveType status)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected I4, but got Unknown
		return ((int)status - 1) switch
		{
			0 => LanguageManager.Instance.Root["IneffectiveType:DongleFailure", Array.Empty<object>()], 
			1 => LanguageManager.Instance.Root["IneffectiveType:SnMismatch", Array.Empty<object>()], 
			2 => LanguageManager.Instance.Root["IneffectiveType:OsLimited", Array.Empty<object>()], 
			_ => string.Empty, 
		};
	}

	private ImageSource GetQrCode(string sn)
	{
		string text = JsonSerializer.Serialize(new
		{
			codeType = "data_collect",
			edgeType = "CMS2",
			serialNumber = sn
		});
		Stream streamSource = new QRCodeBuilder
		{
			EciMode = (QRCoder.QRCodeGenerator.EciMode)26,
			DrawQuietZones = false
		}.BuildToStream(text, ImageFormat.Png);
		BitmapImage bitmapImage = new BitmapImage();
		bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
		bitmapImage.BeginInit();
		bitmapImage.StreamSource = streamSource;
		bitmapImage.EndInit();
		return bitmapImage;
	}

	private string GetAuthStatusText(AuthStatus authStatus)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		return (int)authStatus switch
		{
			0 => LanguageManager.Instance.Root["Auth:AuthStatus:Inactivated", Array.Empty<object>()], 
			1 => LanguageManager.Instance.Root["Auth:AuthStatus:Activated", Array.Empty<object>()], 
			2 => LanguageManager.Instance.Root["Auth:AuthStatus:Activated", Array.Empty<object>()], 
			_ => string.Empty, 
		};
	}

	private string GetAuthStatusText(AuthorizationStatus authStatus)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected I4, but got Unknown
		return (int)authStatus switch
		{
			0 => LanguageManager.Instance.Root["Auth:AuthStatus:Inactivated", Array.Empty<object>()], 
			1 => LanguageManager.Instance.Root["Auth:AuthStatus:Activated", Array.Empty<object>()], 
			3 => LanguageManager.Instance.Root["Auth:AuthStatus:Ineffective", Array.Empty<object>()], 
			2 => LanguageManager.Instance.Root["Auth:AuthStatus:Expired", Array.Empty<object>()], 
			4 => LanguageManager.Instance.Root["Auth:AuthStatus:PendingUpdated", Array.Empty<object>()], 
			_ => string.Empty, 
		};
	}

	private string GetAuthExpireTimeText(AuthorizationStatus authStatus, bool isPermanent, DateTime authExpireTime)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)authStatus != 1)
		{
			if ((int)authStatus == 2)
			{
				return authExpireTime.ToString("yyyy-MM-dd");
			}
			return string.Empty;
		}
		if (isPermanent)
		{
			return LanguageManager.Instance.Root["Auth:AuthStatus:Perpetual", Array.Empty<object>()];
		}
		return authExpireTime.ToString("yyyy-MM-dd");
	}

	private string GetAuthResultText(AuthReuslt authReuslt)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected I4, but got Unknown
		return (int)authReuslt switch
		{
			0 => LanguageManager.Instance.Root["Auth:AuthResult:Success", Array.Empty<object>()], 
			1 => LanguageManager.Instance.Root["Auth:AuthResult:VerifyFailed", Array.Empty<object>()], 
			2 => LanguageManager.Instance.Root["Auth:AuthResult:InvalidInfo", Array.Empty<object>()], 
			3 => LanguageManager.Instance.Root["Auth:AuthResult:SerialNumberMismatch", Array.Empty<object>()], 
			4 => LanguageManager.Instance.Root["Auth:AuthResult:Expired", Array.Empty<object>()], 
			_ => string.Empty, 
		};
	}

	[RelayCommand]
	private async Task OnActiveKeyAuth()
	{
		if (!CheckRunningAndMessage())
		{
			return;
		}
		KeyActivationView keyActivationView = new KeyActivationView();
		if (keyActivationView.ShowDialog() == true)
		{
			if (keyActivationView.LengthFail)
			{
				_snackbarService.Show(LanguageManager.Instance.Root["App:Auth", Array.Empty<object>()], LanguageManager.Instance.Root["IneffectiveType:SecretLengthFail", Array.Empty<object>()], (SymbolRegular)62450);
				return;
			}
			(bool, string) tuple = await _authorizationService.AuthorizeBySecretKeyAsync(keyActivationView.Secret).ConfigureAwait(continueOnCapturedContext: false);
			ShowSnackBarAuth(tuple.Item1, tuple.Item2);
			UpdateAuthText();
		}
	}

	[RelayCommand]
	private void OnHardwareAuth()
	{
		if (CheckRunningAndMessage())
		{
			(bool, string) tuple = _authorizationService.AuthorizeByDongle();
			if (tuple.Item1)
			{
				MessageView messageView = new MessageView();
				messageView.Text = LanguageManager.Instance.Root["CmsV2Authorization:DogTips", Array.Empty<object>()];
				messageView.ShowDialog();
			}
			else
			{
				ShowSnackBarAuth(tuple.Item1, tuple.Item2);
			}
		}
	}

	[RelayCommand]
	private async Task OnOnlineUpdate()
	{
		if (CheckRunningAndMessage())
		{
			AuthorizationType type = _authorizationInfoService.Type;
			switch ((int)type - 1)
			{
			case 0:
			{
				(bool, string) tuple2 = await _authorizationService.UpdateAuthorizeBySecretKeyAsync().ConfigureAwait(continueOnCapturedContext: false);
				ShowSnackBarAuth(tuple2.Item1, tuple2.Item2);
				UpdateAuthText();
				break;
			}
			case 1:
			{
				(bool, string) tuple = await _authorizationService.UpdateAuthorizeByDongleAsync().ConfigureAwait(continueOnCapturedContext: false);
				ShowSnackBarAuth(tuple.Item1, tuple.Item2);
				UpdateAuthText();
				break;
			}
			case 2:
				break;
			}
		}
	}

	[RelayCommand]
	private async Task OnRevokeAuth()
	{
		if (CheckRunningAndMessage() && new AuthRevokeView(LanguageManager.Instance, _authorizationInfoService.Type).ShowDialog() == true)
		{
			(bool, string) tuple = await _authorizationService.ReleaseAsync().ConfigureAwait(continueOnCapturedContext: false);
			UpdateAuthText();
			ShowSnackBarAuth(tuple.Item1, tuple.Item2);
		}
	}

	[RelayCommand]
	private void OnAuthFileUpdate()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		if (CheckRunningAndMessage())
		{
			AuthorizationType type = _authorizationInfoService.Type;
			if ((int)type != 1 && (int)type - 2 <= 1)
			{
				Auth((Func<string, (bool, string?)>)_authorizationService.UpdateAuthorizeByFileLicense);
			}
		}
	}

	public void Receive(AuthorizationEvent message)
	{
		UpdateAuthText();
	}
}
