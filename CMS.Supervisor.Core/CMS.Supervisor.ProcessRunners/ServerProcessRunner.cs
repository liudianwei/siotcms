using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using CMS.Supervisor.Models;
using CMS.Supervisor.Services;
using CMS.Supervisor.Utils;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CMS.Supervisor.ProcessRunners;

public class ServerProcessRunner : ProcessRunner
{
	private readonly AppDataRepository _appDataRepository;

	private readonly RedisProcessRunner _redisProcessService;

	private readonly SiotProcessRunner _siotProcessService;

	private readonly InfluxDbProcessRunner _influxProcessService;

	private readonly ProjectService _projectService;

	private readonly IConfiguration _configuration;

	private readonly bool _isSkywalkingEnable;

	private readonly RunMode _runMode;

	public override string ProcessName
	{
		get
		{
			if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
			{
				return "CMS.Host";
			}
			return "CMS.Host.exe";
		}
	}

	public override string ProcessFolderName => "host";

	public override string ProcessRootFolderName => string.Empty;

	public override string ProcessTitle => "Server";

	public override bool SupportCancelSignal => true;

	public bool NeedStartupProject { get; init; }

	public ServerStartOptions? UsedOptions { get; set; }

	public ServerProcessRunner(IOptions<AppOptions> options, AppDataRepository appDataRepository, RedisProcessRunner redisProcessService, SiotProcessRunner siotProcessService, InfluxDbProcessRunner influxDbProcessRunner, ProjectService projectService, IConfiguration configuration, ILogger<ServerProcessRunner> logger)
		: base(logger)
	{
		_appDataRepository = appDataRepository;
		_projectService = projectService;
		_configuration = configuration;
		_redisProcessService = redisProcessService;
		_redisProcessService.AutoRestart = true;
		_siotProcessService = siotProcessService;
		_siotProcessService.AutoRestart = true;
		_influxProcessService = influxDbProcessRunner;
		_influxProcessService.AutoRestart = true;
		_runMode = options.Value.Mode;
		NeedStartupProject = options.Value.Mode == RunMode.Vision;
		_isSkywalkingEnable = false;
		string value = configuration["Skywalking:Enable"];
		if (!string.IsNullOrEmpty(value))
		{
			bool.TryParse(value, out var result);
			_isSkywalkingEnable = result;
		}
	}

	public void SetRunStartInfo(bool forceNoProject = false, bool trial = false)
	{
		string projectPath = string.Empty;
		if (!forceNoProject && NeedStartupProject)
		{
			projectPath = _projectService.CurrentProject.Path;
		}
		SetRunStartInfo(projectPath, forceNoProject, trial);
	}

	public void SetRunStartInfo(string projectPath, bool forceNoProject = false, bool trial = false)
	{
		ServerStartOptions serverStartOptions = _appDataRepository.GetServerStartOptions();
		StringBuilder stringBuilder = new StringBuilder();
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			stringBuilder.Append("-d");
		}
		if (!forceNoProject && NeedStartupProject)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(3, 1, stringBuilder2);
			handler.AppendLiteral(" \"");
			handler.AppendFormatted(projectPath);
			handler.AppendLiteral("\"");
			stringBuilder2.Append(ref handler);
		}
		string arguments = stringBuilder.ToString();
		SetStartInfo(serverStartOptions, arguments, trial);
	}

	public ProcessStartInfo CreateBackupProcessInfo(string outputDirPath, IEnumerable<string> ids, bool all, string? path = null)
	{
		string value = (all ? "--all" : string.Empty);
		ServerStartOptions serverStartOptions = _appDataRepository.GetServerStartOptions();
		if (path == null)
		{
			path = _projectService.CurrentProject.Path;
		}
		ProcessStartInfo processStartInfo = new ProcessStartInfo
		{
			FileName = ProcessPath,
			WorkingDirectory = ProcessFolderPath
		};
		ConfigStartInfo(serverStartOptions, processStartInfo, $"backup --project \"{path}\" --ids \"{string.Join(",", ids)}\" {value} \"{outputDirPath}\" ");
		return processStartInfo;
	}

	public Process StartBackupProcessInfo(ProcessStartInfo info)
	{
		ServerStartOptions serverStartOptions = _appDataRepository.GetServerStartOptions();
		bool flag = _siotProcessService.Process != null;
		bool flag2 = _redisProcessService.Process != null;
		bool flag3 = _influxProcessService.Process != null;
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			if (!flag)
			{
				_siotProcessService.SetStartInfo(!serverStartOptions.ShowConsole);
				_siotProcessService.Start();
			}
			if (!flag2)
			{
				_redisProcessService.SetStartInfo(!serverStartOptions.ShowConsole);
				_redisProcessService.Start();
			}
			if (!flag3)
			{
				_influxProcessService.SetStartInfo(!serverStartOptions.ShowConsole);
				_influxProcessService.Start();
			}
		}
		Process? process = System.Diagnostics.Process.Start(info);
		process.WaitForExit();
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			if (!flag)
			{
				_siotProcessService.Stop();
			}
			if (!flag2)
			{
				_redisProcessService.Stop();
			}
			if (!flag3)
			{
				_influxProcessService.Stop();
			}
		}
		return process;
	}

	public void SetBackupStartInfo(string outputDirPath, IEnumerable<string> ids, bool all, string? path = null)
	{
		string value = (all ? "--all" : string.Empty);
		ServerStartOptions serverStartOptions = _appDataRepository.GetServerStartOptions();
		if (path == null)
		{
			path = _projectService.CurrentProject.Path;
		}
		SetStartInfo(serverStartOptions, $"backup --project \"{path}\" --ids \"{string.Join(",", ids)}\" {value} \"{outputDirPath}\" ");
	}

	public void SetCleanStartInfo(IEnumerable<string> ids, bool all, string? path = null)
	{
		string value = (all ? "--all" : string.Empty);
		ServerStartOptions serverStartOptions = _appDataRepository.GetServerStartOptions();
		if (path == null)
		{
			path = _projectService.CurrentProject.Path;
		}
		SetStartInfo(serverStartOptions, $"clean --project \"{path}\" --ids \"{string.Join(",", ids)}\" {value} ");
	}

	public void SetRestoreStartInfo(string backupFilePath, IEnumerable<string> ids, bool all, RestoreMode restoreMode, string? path = null)
	{
		string value = (all ? "--all" : string.Empty);
		ServerStartOptions serverStartOptions = _appDataRepository.GetServerStartOptions();
		if (path == null)
		{
			path = _projectService.CurrentProject.Path;
		}
		SetStartInfo(serverStartOptions, $"restore --mode {restoreMode} --project \"{path}\" --ids \"{string.Join(",", ids)}\" {value} \"{backupFilePath}\" ");
	}

	private void ConfigStartInfo(ServerStartOptions options, ProcessStartInfo startInfo, string arguments, bool trial = false)
	{
		startInfo.UseShellExecute = false;
		startInfo.CreateNoWindow = !options.ShowConsole;
		if (_isSkywalkingEnable)
		{
			startInfo.EnvironmentVariables.Add("ASPNETCORE_HOSTINGSTARTUPASSEMBLIES", "SkyAPM.Agent.AspNetCore");
		}
		startInfo.EnvironmentVariables.Add("Kestrel__Endpoints__HTTP1__Url", $"http://+:{options.Port}");
		if (options.HttpsEnabled)
		{
			startInfo.EnvironmentVariables.Add("Kestrel__Endpoints__HTTPS__Url", $"https://+:{options.HttpsPort}");
			startInfo.EnvironmentVariables.Add("Kestrel__Endpoints__HTTPS__Protocols", "Http1AndHttp2");
		}
		startInfo.EnvironmentVariables.Add("DOTNET_ENVIRONMENT", "Production");
		startInfo.EnvironmentVariables.Add("PluginPath", Path.Combine(AppContext.BaseDirectory, "plugins"));
		startInfo.EnvironmentVariables.Add("DatabaseType", trial ? "sqlite" : options.DatabaseConfig.Type.ToString());
		startInfo.EnvironmentVariables.Add("ConnectionString__Runtime", trial ? "" : CheckHelper.GetConnectionString(_configuration, options.DatabaseConfig));
		startInfo.EnvironmentVariables.Add("CloudIotDevice__CloudDeviceId", options.CloudIotDevice?.CloudDeviceId);
		startInfo.EnvironmentVariables.Add("CloudIotDevice__OriginalSecret", options.CloudIotDevice?.OriginalSecret);
		startInfo.EnvironmentVariables.Add("CloudIotDevice__ServerName", options.CloudIotDevice?.ServerName);
		startInfo.EnvironmentVariables.Add("CloudIotDevice__Port", options.CloudIotDevice?.Port);
		startInfo.EnvironmentVariables.Add("EventDebugEnabled", options.GetDebugConfig(_runMode).EventDebugEnabled.ToString());
		startInfo.EnvironmentVariables.Add("ServerDebugEnabled", options.GetDebugConfig(_runMode).ServerDebugEnabled.ToString());
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			startInfo.EnvironmentVariables.Add("LD_LIBRARY_PATH", ProcessFolderPath);
		}
		startInfo.Arguments = arguments;
	}

	private void SetStartInfo(ServerStartOptions options, string arguments, bool trial = false)
	{
		_siotProcessService.SetStartInfo(!options.ShowConsole);
		_redisProcessService.SetStartInfo(!options.ShowConsole);
		_influxProcessService.SetStartInfo(!options.ShowConsole);
		SetStartInfo((ProcessStartInfo startInfo) =>
		{
			ConfigStartInfo(options, startInfo, arguments, trial);
			UsedOptions = options;
		});
	}

	public ServerStartOptionsCheckResult CheckStartOptions(ServerStartOptions options, bool trial = false)
	{
		if (!trial && !CheckHelper.TestDbConnect(_configuration, options.DatabaseConfig))
		{
			return ServerStartOptionsCheckResult.DbConnectFailed;
		}
		if (NeedStartupProject)
		{
			if (_projectService.CurrentProject == null || !File.Exists(_projectService.CurrentProject.Path))
			{
				return ServerStartOptionsCheckResult.UsedProjectNotExist;
			}
			ProjectInfo projectInfo = SQLiteProjectReader.ReadInfo(_projectService.CurrentProject.Path);
			if (string.IsNullOrWhiteSpace(projectInfo.Id))
			{
				return ServerStartOptionsCheckResult.UsedProjectNotAllowed;
			}
			if (new Version(VersionHelper.GetVersionFromAssembly()) < new Version(projectInfo.Version))
			{
				return ServerStartOptionsCheckResult.UsedProjectVersionNotMatch;
			}
		}
		return ServerStartOptionsCheckResult.Success;
	}

	public override int Start(bool waitForExit = false)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			_redisProcessService.Start();
			_influxProcessService.Start();
			_siotProcessService.Start();
		}
		return base.Start(waitForExit);
	}

	public override void Stop()
	{
		base.Stop();
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			_siotProcessService.Stop();
			_influxProcessService.Stop();
			_redisProcessService.Stop();
		}
	}

	public async Task<bool> IsWebReadyAsync(TimeSpan timeout)
	{
		string requestUri = $"http://127.0.0.1:{UsedOptions?.Port ?? 18000}";
		try
		{
			using HttpClient httpClient = new HttpClient();
			httpClient.Timeout = timeout;
			return (await httpClient.GetAsync(requestUri)).IsSuccessStatusCode;
		}
		catch
		{
			return false;
		}
	}

	public async Task<(bool, ServerReadyResult?)> IsApiReadyAsync(TimeSpan timeout)
	{
		string requestUri = $"http://127.0.0.1:{UsedOptions?.Port ?? 18000}/api/v1/info/ready";
		try
		{
			using HttpClient httpClient = new HttpClient();
			httpClient.Timeout = timeout;
			HttpResponseMessage httpResponseMessage = await httpClient.GetAsync(requestUri);
			if (!httpResponseMessage.IsSuccessStatusCode)
			{
				return (false, null);
			}
			ServerReadyResult serverReadyResult = await httpResponseMessage.Content.ReadFromJsonAsync<ServerReadyResult>();
			return (serverReadyResult?.Status ?? false, serverReadyResult);
		}
		catch
		{
			return (false, null);
		}
	}
}
