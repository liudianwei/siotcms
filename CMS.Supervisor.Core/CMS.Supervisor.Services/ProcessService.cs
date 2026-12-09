using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Ao.Lang.Runtime;
using CMS.Framework.Authorization;
using CMS.Host;
using CMS.Supervisor.Models;
using CMS.Supervisor.ProcessRunners;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CMS.Supervisor.Services;

public class ProcessService
{
	private readonly ILogger _logger;

	private readonly AppDataRepository _appDataRepository;

	private readonly ServerProcessRunner _serverProcessRunner;

	private readonly ClientProcessRunner _clientProcessRunner;

	private readonly ScriptProcessRunner _scriptProcessRunner;

	private readonly IAuthorizationInfoService _authorizationInfoService;

	private readonly int _startTimeout;

	private readonly bool _showClient;

	private readonly RunMode _runMode;

	private Timer? _authTimer;

	private Timer? _flushTimer;

	private CancellationTokenSource? _cancellationTokenSource;

	private readonly IServiceScopeFactory _serviceScopeFactory;

	private bool running;

	public List<ProcessRunner> ProcessRunners { get; private set; } = new List<ProcessRunner>();

	public bool NeedStartupProject => _serverProcessRunner.NeedStartupProject;

	public bool Running
	{
		get
		{
			return running;
		}
		private set
		{
			running = value;
			if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
			{
				ShareMemory.SetIsRunning(value);
			}
		}
	}

	public event Action? Started;

	public event Action? Stopped;

	public event Action? Aborted;

	public event Action? BeforeStop;

	public event Action<string>? Message;

	public event EventHandler<bool>? RunningChanged;

	public ProcessService(IOptions<AppOptions> options, AppDataRepository appDataRepository, ServerProcessRunner serverProcessRunner, ClientProcessRunner clientProcessRunner, ScriptProcessRunner scriptProcessRunner, SiotProcessRunner siotProcessRunner, RedisProcessRunner redisProcessRunner, InfluxDbProcessRunner influxDbProcessRunner, IAuthorizationInfoService authorizationInfoService, ILogger<ProcessService> logger, IServiceScopeFactory serviceScopeFactory)
	{
		_appDataRepository = appDataRepository;
		_authorizationInfoService = authorizationInfoService;
		_showClient = options.Value.Mode != RunMode.Server;
		_runMode = options.Value.Mode;
		_startTimeout = options.Value.Startup.Timeout;
		_logger = logger;
		_serverProcessRunner = serverProcessRunner;
		_serverProcessRunner.ProcessExited += OnServerProcessExited;
		_clientProcessRunner = clientProcessRunner;
		_clientProcessRunner.ProcessExited += OnClientProcessExited;
		_scriptProcessRunner = scriptProcessRunner;
		ProcessRunners.Add(redisProcessRunner);
		ProcessRunners.Add(influxDbProcessRunner);
		ProcessRunners.Add(siotProcessRunner);
		ProcessRunners.Add(serverProcessRunner);
		ProcessRunners.Add(scriptProcessRunner);
		ProcessRunners.Add(clientProcessRunner);
		_serviceScopeFactory = serviceScopeFactory;
	}

	public async Task StartAsync(CancellationToken? token = null)
	{
		ProcessServiceOptions processOptions = _appDataRepository.GetProcessServiceOptions();
		ServerStartOptions serverStartOptions = _appDataRepository.GetServerStartOptions();
		(bool, string) tuple = CheckStartOptions(serverStartOptions, _runMode == RunMode.Editor && serverStartOptions.IsExperienceEnvironment);
		if (!tuple.Item1)
		{
			throw new Exception(tuple.Item2);
		}
		SettingModel model = null;
		if (_runMode == RunMode.Vision)
		{
			using IServiceScope serviceScope = _serviceScopeFactory.CreateScope();
			model = serviceScope.ServiceProvider.GetRequiredService<SettingsService>().GetAll();
		}
		_serverProcessRunner.SetRunStartInfo(forceNoProject: false, _runMode == RunMode.Editor && serverStartOptions.IsExperienceEnvironment);
		_serverProcessRunner.AutoRestart = processOptions.AutoRestart;
		_clientProcessRunner.SetStartInfo(serverStartOptions, model);
		_clientProcessRunner.AutoRestart = processOptions.AutoRestart;
		_scriptProcessRunner.SetListenPort(serverStartOptions.Port.ToString(), !serverStartOptions.ShowConsole);
		_scriptProcessRunner.AutoRestart = processOptions.AutoRestart;
		if (_cancellationTokenSource != null && !_cancellationTokenSource.IsCancellationRequested)
		{
			_cancellationTokenSource.Cancel();
		}
		_cancellationTokenSource = ((!token.HasValue) ? new CancellationTokenSource() : CancellationTokenSource.CreateLinkedTokenSource(token.Value));
		if (_serverProcessRunner.Start() != 0)
		{
			throw new Exception(LanguageManager.Instance.Root["Server:Message:StartupAbort", Array.Empty<object>()]);
		}
		DateTime startTime = DateTime.Now;
		_serverProcessRunner.ProcessState = ProcessRunnerState.Waiting;
		while (!(await _serverProcessRunner.IsWebReadyAsync(TimeSpan.FromSeconds(1.0))) && !_cancellationTokenSource.Token.IsCancellationRequested)
		{
			await Task.Delay(1000, _cancellationTokenSource.Token);
			if ((DateTime.Now - startTime).TotalSeconds > (double)_startTimeout)
			{
				throw new Exception("Start server timeout");
			}
		}
		while (!_cancellationTokenSource.Token.IsCancellationRequested)
		{
			(bool, ServerReadyResult) tuple2 = await _serverProcessRunner.IsApiReadyAsync(TimeSpan.FromSeconds(1.0));
			if (tuple2.Item1)
			{
				if (tuple2.Item2?.ServiceResult ?? true)
				{
					break;
				}
				throw new Exception("Start server fail: " + (tuple2.Item2.ServiceResultMessage ?? "Unknown error"));
			}
			await Task.Delay(1000, _cancellationTokenSource.Token);
			if ((DateTime.Now - startTime).TotalSeconds > (double)_startTimeout)
			{
				throw new Exception("Start server timeout");
			}
		}
		_serverProcessRunner.ProcessState = ProcessRunnerState.Started;
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows) && !_cancellationTokenSource.Token.IsCancellationRequested)
		{
			_scriptProcessRunner.Start();
		}
		if (_showClient && processOptions.UseClient && !_cancellationTokenSource.Token.IsCancellationRequested)
		{
			_clientProcessRunner.Start();
		}
		if (_cancellationTokenSource.Token.IsCancellationRequested)
		{
			Stop();
			throw new OperationCanceledException(LanguageManager.Instance.Root["Server:Message:StartupAbort", Array.Empty<object>()]);
		}
		StartAuthTimer();
		Running = true;
		RunningChanged?.Invoke(this, Running);
		_logger.LogInformation("服务已启动");
		Started?.Invoke();
	}

	public void Stop()
	{
		if (_cancellationTokenSource != null && !_cancellationTokenSource.IsCancellationRequested)
		{
			_cancellationTokenSource.Cancel();
		}
		BeforeStop?.Invoke();
		try
		{
			_clientProcessRunner.Stop();
			_scriptProcessRunner.Stop();
			_serverProcessRunner.Stop();
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "停止服务时发生异常");
		}
		Running = false;
		RunningChanged?.Invoke(this, Running);
		_logger.LogInformation("服务已停止");
		Stopped?.Invoke();
	}

	public (bool, string) CheckStartOptions(ServerStartOptions options, bool trial = false)
	{
		return _serverProcessRunner.CheckStartOptions(options, trial) switch
		{
			ServerStartOptionsCheckResult.Success => (true, string.Empty), 
			ServerStartOptionsCheckResult.PortInUse => (false, LanguageManager.Instance.Root["Server:Message:PortInUse", Array.Empty<object>()]), 
			ServerStartOptionsCheckResult.DbConnectFailed => (false, LanguageManager.Instance.Root["Server:Message:DbConnectFailed", Array.Empty<object>()]), 
			ServerStartOptionsCheckResult.UsedProjectNotExist => (false, LanguageManager.Instance.Root["Server:Message:UsedProjectNotExist", Array.Empty<object>()]), 
			ServerStartOptionsCheckResult.UsedProjectNotAllowed => (false, LanguageManager.Instance.Root["Server:Message:UsedProjectNotExist", Array.Empty<object>()]), 
			ServerStartOptionsCheckResult.UsedProjectVersionNotMatch => (false, LanguageManager.Instance.Root["Server:Message:ProjectFileVersionNotMatch", Array.Empty<object>()]), 
			_ => (false, string.Empty), 
		};
	}

	public async Task<bool> BackupProjectAsync(string outputDirPath)
	{
		int result = 0;
		await Task.Run(() =>
		{
			try
			{
				_serverProcessRunner.SetBackupStartInfo(outputDirPath, Enumerable.Empty<string>(), all: true);
				result = _serverProcessRunner.Start(waitForExit: true);
			}
			catch
			{
				result = 1;
			}
			finally
			{
				_serverProcessRunner.Stop();
			}
		});
		return result == 0;
	}

	public async Task<bool> RestoreProjectAsync(string backupFilePath)
	{
		int result = 0;
		await Task.Run(async () =>
		{
			try
			{
				_serverProcessRunner.SetRestoreStartInfo(backupFilePath, Array.Empty<string>(), all: true, RestoreMode.TryInsert);
				result = _serverProcessRunner.Start(waitForExit: true);
			}
			catch
			{
				result = 1;
			}
			finally
			{
				_serverProcessRunner.Stop();
			}
		});
		return result == 0;
	}

	private void StartAuthTimer()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Invalid comparison between Unknown and I4
		if (_authTimer != null)
		{
			_authTimer.Dispose();
		}
		if (_runMode != RunMode.Vision || ((int)_authorizationInfoService.Status == 1 && _authorizationInfoService.IsPermanent))
		{
			return;
		}
		DateTime dateTime = (((int)_authorizationInfoService.Status == 1) ? _authorizationInfoService.ExpiredTime.AddHours(2.0) : DateTime.Now.AddHours(2.0));
		_authTimer = new Timer((object? state) =>
		{
			DateTime dateTime2 = (DateTime)state;
			if (DateTime.Now > dateTime2)
			{
				Stop();
				Message?.Invoke(LanguageManager.Instance.Root["Server:Message:AuthExpiredExit", Array.Empty<object>()]);
				_authTimer?.Change(-1, -1);
			}
			else if (dateTime2 - DateTime.Now < TimeSpan.FromMinutes(10.0))
			{
				Message?.Invoke(LanguageManager.Instance.Root["Server:Message:AuthAboutToExpire", new object[1] { (int)(dateTime2 - DateTime.Now).TotalMinutes }]);
			}
		}, dateTime, TimeSpan.Zero, TimeSpan.FromMinutes(1.0));
		if ((int)_authorizationInfoService.Status != 1)
		{
			Message?.Invoke(LanguageManager.Instance.Root["Server:Message:AuthTrialStatus", new object[1] { 2 }]);
		}
	}

	private void OnServerProcessExited()
	{
		if (_serverProcessRunner.Process != null && _serverProcessRunner.Process.HasExited && _serverProcessRunner.Process.ExitCode != 0)
		{
			string obj = (ProgramResults)_serverProcessRunner.Process.ExitCode switch
			{
				ProgramResults.ProjectFileNotExist => LanguageManager.Instance.Root["Server:Message:ProjectFileNotExist", Array.Empty<object>()], 
				ProgramResults.ProjectServiceStartFailed => LanguageManager.Instance.Root["Server:Message:ProjectServiceStartFailed", Array.Empty<object>()], 
				ProgramResults.AuthExceeded => LanguageManager.Instance.Root["Server:Message:AuthExceeded", Array.Empty<object>()], 
				_ => LanguageManager.Instance.Root["Server:Message:UnknowAbort", new object[1] { _serverProcessRunner.Process.ExitCode }], 
			};
			_logger.LogWarning($"服务端异常退出，退出码：{_serverProcessRunner.Process.ExitCode}");
			Message?.Invoke(obj);
			Aborted?.Invoke();
		}
		Stop();
	}

	private void OnClientProcessExited()
	{
		if (_clientProcessRunner.Process != null && _clientProcessRunner.Process.HasExited && _clientProcessRunner.Process.ExitCode != 0)
		{
			_logger.LogWarning($"客户端异常退出，退出码：{_clientProcessRunner.Process.ExitCode}");
			Message?.Invoke(LanguageManager.Instance.Root["Server:Message:UnknowAbort", new object[1] { _clientProcessRunner.Process.ExitCode }]);
			Aborted?.Invoke();
		}
		Stop();
	}
}
