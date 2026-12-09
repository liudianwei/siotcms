using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Ao.Lang.Runtime;
using CMS.Framework.Authorization;
using CMS.Framework.Authorization.Utils;
using CMS.Supervisor.Models;
using CMS.Supervisor.ProcessRunners;
using CMS.Supervisor.RemoteServices.Interfaces;
using CMS.Supervisor.Services;
using CMS.Supervisor.Utils;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Wpf.Ui.Common.Interfaces;
using Wpf.Ui.Controls;
using Wpf.Ui.Mvvm.Contracts;

namespace CMS.Supervisor.ViewModels;

public class RemoteViewModel : ObservableObject, INavigationAware, IDisposable
{
	private readonly SemaphoreSlim _semaphoreSlim = new SemaphoreSlim(1);

	private readonly ISnackbarService _snackbarService;

	private readonly AppDataRepository _appRepository;

	private readonly AuthBuilderService _authBuilder;

	private readonly IAuthorizationInfoService _authorizationInfoService;

	private readonly RemoteProcessRunner _remoteProcessRunner;

	private readonly ISiotVpnProxyService _siotApi;

	private bool _isInitialized;

	private bool _isDisplay;

	private Timer? _connectStatusTimer;

	[ObservableProperty]
	public ObservableCollection<NetworkInterface> _networkInterfaces;

	[ObservableProperty]
	private RemoteStartOptions _remoteStartOptions;

	[ObservableProperty]
	private string _sn = MachineId.Value();

	[ObservableProperty]
	private bool _isServerStarted;

	[ObservableProperty]
	private bool _connectStatus;

	[ObservableProperty]
	private string _connectStatusText = string.Empty;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand<object>? startCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? stopCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? restartCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand<object>? copySNCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<NetworkInterface> NetworkInterfaces
	{
		get
		{
			return _networkInterfaces;
		}
		[MemberNotNull("_networkInterfaces")]
		set
		{
			if (!EqualityComparer<ObservableCollection<NetworkInterface>>.Default.Equals(_networkInterfaces, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NetworkInterfaces);
				_networkInterfaces = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NetworkInterfaces);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public RemoteStartOptions RemoteStartOptions
	{
		get
		{
			return _remoteStartOptions;
		}
		[MemberNotNull("_remoteStartOptions")]
		set
		{
			if (!EqualityComparer<RemoteStartOptions>.Default.Equals(_remoteStartOptions, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RemoteStartOptions);
				_remoteStartOptions = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RemoteStartOptions);
			}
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
	public bool ConnectStatus
	{
		get
		{
			return _connectStatus;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_connectStatus, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ConnectStatus);
				_connectStatus = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ConnectStatus);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string ConnectStatusText
	{
		get
		{
			return _connectStatusText;
		}
		[MemberNotNull("_connectStatusText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_connectStatusText, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ConnectStatusText);
				_connectStatusText = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ConnectStatusText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand<object> StartCommand => (IAsyncRelayCommand<object>)(object)(startCommand ?? (startCommand = new AsyncRelayCommand<object>((Func<object, Task>)OnStart)));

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
	public IAsyncRelayCommand<object> CopySNCommand => (IAsyncRelayCommand<object>)(object)(copySNCommand ?? (copySNCommand = new AsyncRelayCommand<object>((Func<object, Task>)OnCopySN)));

	public RemoteViewModel(ISnackbarService snackbarService, AppDataRepository appRepository, AuthBuilderService authBuilder, IAuthorizationInfoService authorizationInfoService, ISiotVpnProxyService siotApi, RemoteProcessRunner remoteProcessRunner)
	{
		_snackbarService = snackbarService;
		_appRepository = appRepository;
		_authBuilder = authBuilder;
		_authorizationInfoService = authorizationInfoService;
		_siotApi = siotApi;
		_remoteProcessRunner = remoteProcessRunner;
	}

	public void OnNavigatedTo()
	{
		if (!_isInitialized)
		{
			InitializeViewModel();
		}
		RemoteStartOptions remoteStartOptions = AppDataRepositoryExtensions.GetRemoteStartOptions(_appRepository);
		if (string.IsNullOrEmpty(remoteStartOptions.VerifCode))
		{
			remoteStartOptions.VerifCode = RandomHelper.GetRandomString(4);
		}
		if (string.IsNullOrEmpty(remoteStartOptions.Adapter))
		{
			remoteStartOptions.Adapter = NetworkInterfaces.FirstOrDefault((NetworkInterface x) => x.OperationalStatus == OperationalStatus.Up)?.Id ?? NetworkInterfaces.FirstOrDefault()?.Id ?? "";
		}
		RemoteStartOptions = remoteStartOptions;
		IsServerStarted = ((ProcessRunner)_remoteProcessRunner).Process != null && !((ProcessRunner)_remoteProcessRunner).Process.HasExited;
		if (IsServerStarted && _connectStatusTimer == null)
		{
			StartConnectStatusTimer();
		}
		_isDisplay = true;
	}

	public void OnNavigatedFrom()
	{
		_isDisplay = false;
	}

	private void InitializeViewModel()
	{
		_remoteProcessRunner.SetStartInfo(true);
		((ProcessRunner)_remoteProcessRunner).AutoRestart = true;
		NetworkInterfaces = new ObservableCollection<NetworkInterface>((from ni in NetworkInterface.GetAllNetworkInterfaces()
			where ni.NetworkInterfaceType == NetworkInterfaceType.Ethernet || ni.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 || ni.NetworkInterfaceType == NetworkInterfaceType.Wman || ni.NetworkInterfaceType == NetworkInterfaceType.Wwanpp || ni.NetworkInterfaceType == NetworkInterfaceType.Wwanpp2
			select ni).ToList());
		_isInitialized = true;
	}

	[RelayCommand]
	private async Task OnStart(object param)
	{
		object obj = ((param is PasswordBox) ? param : null);
		string verifCode = ((obj != null) ? ((PasswordBox)obj).Password : null) ?? string.Empty;
		RemoteStartOptions val = new RemoteStartOptions
		{
			IsInit = true,
			Adapter = RemoteStartOptions.Adapter,
			Server = RemoteStartOptions.Server,
			UseCompress = RemoteStartOptions.UseCompress,
			UseEncry = RemoteStartOptions.UseEncry,
			VerifCode = verifCode,
			Sn = Sn
		};
		try
		{
			EnsureRemoteConfig(val);
			AppDataRepositoryExtensions.SaveRemoteStartOptions(_appRepository, val);
		}
		catch (Exception ex)
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Server:VPNSettings", Array.Empty<object>()], ex.Message);
			return;
		}
		await OnStartAction();
	}

	private async Task OnStartAction()
	{
		try
		{
			(int, string) tuple = await _remoteProcessRunner.StartAsync(false);
			if (tuple.Item1 != 0)
			{
				_snackbarService.Show(LanguageManager.Instance.Root["Server:VPNSettings", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:ApplyFail", Array.Empty<object>()] + "：" + tuple.Item2);
				await OnStop();
				return;
			}
			_authBuilder.UpdateAuthInfo((SlmAuthStatus)(((int)_authorizationInfoService.Status != 1) ? (((int)_authorizationInfoService.Status == 2) ? 1 : 2) : 0));
		}
		catch (Exception ex)
		{
			_snackbarService.Show(LanguageManager.Instance.Root["Server:VPNSettings", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:ApplyFail", Array.Empty<object>()] + "：" + ex.Message);
			await OnStop();
			return;
		}
		StartConnectStatusTimer();
		IsServerStarted = true;
	}

	[RelayCommand]
	private async Task OnStop()
	{
		await Task.Run(() =>
		{
			((ProcessRunner)_remoteProcessRunner).Stop();
		});
		StopConnectStatusTimer();
		IsServerStarted = false;
	}

	[RelayCommand]
	private async Task OnRestart()
	{
		await OnStop();
		await Task.Delay(1000);
		await OnStartAction();
	}

	private void StartConnectStatusTimer()
	{
		_connectStatusTimer = new Timer(async (object? state) =>
		{
			if (IsServerStarted && _isDisplay)
			{
				ConnectStatus = await _siotApi.GetConnectStatusAsync();
				ConnectStatusText = (ConnectStatus ? "服务器连接成功" : "服务器连接失败");
			}
		}, null, 0, 1000);
	}

	private void StopConnectStatusTimer()
	{
		if (_connectStatusTimer != null)
		{
			_connectStatusTimer.Dispose();
			_connectStatusTimer = null;
		}
	}

	private void EnsureRemoteConfig(RemoteStartOptions remoteConfig)
	{
		if (string.IsNullOrEmpty(remoteConfig.Adapter))
		{
			throw new ArgumentException(LanguageManager.Instance.Root["Server:Message:NetworkNull", Array.Empty<object>()]);
		}
		if (string.IsNullOrEmpty(remoteConfig.Server))
		{
			throw new ArgumentException(LanguageManager.Instance.Root["Server:Message:ServerNull", Array.Empty<object>()]);
		}
		if (!IPHelper.IsDomain(remoteConfig.Server) && !IPHelper.IsLocalIp(remoteConfig.Server))
		{
			throw new ArgumentException(LanguageManager.Instance.Root["Server:Message:ServerError", Array.Empty<object>()]);
		}
		if (string.IsNullOrEmpty(remoteConfig.VerifCode))
		{
			throw new ArgumentException(LanguageManager.Instance.Root["Server:Message:VerifCodeNull", Array.Empty<object>()]);
		}
		if (!Regex.IsMatch(remoteConfig.VerifCode, "^[0-9a-zA-Z_-]+$"))
		{
			throw new ArgumentException(LanguageManager.Instance.Root["Server:Message:VerifCodeError", Array.Empty<object>()]);
		}
	}

	[RelayCommand]
	private async Task OnCopySN(object param)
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
			object obj = ((param is PasswordBox) ? param : null);
			string value = ((obj != null) ? ((PasswordBox)obj).Password : null) ?? string.Empty;
			Clipboard.SetText($"{LanguageManager.Instance.Root["Server:VPN:SN", Array.Empty<object>()]}:{Sn}\r\n{LanguageManager.Instance.Root["Server:VPN:VerificationCode", Array.Empty<object>()]}:{value}");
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

	public void Dispose()
	{
		if (IsServerStarted)
		{
			OnStop().GetAwaiter().GetResult();
		}
	}
}
