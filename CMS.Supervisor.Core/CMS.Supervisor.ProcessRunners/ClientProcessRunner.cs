using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.Json;
using CMS.Supervisor.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CMS.Supervisor.ProcessRunners;

public class ClientProcessRunner : ProcessRunner
{
	private readonly AppOptions _appOptions;

	private readonly AppDataRepository _appDataRepository;

	public override string ProcessName
	{
		get
		{
			if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
			{
				return "cms2";
			}
			return "cms2.exe";
		}
	}

	public override string ProcessFolderName => "client";

	public override string ProcessTitle => "Client";

	public override bool SupportCancelSignal => false;

	public bool IsScreenIdentity { get; set; }

	public ClientProcessRunner(IOptions<AppOptions> options, AppDataRepository appDataRepository, ILogger<ClientProcessRunner> logger)
		: base(logger)
	{
		_appOptions = options.Value;
		_appDataRepository = appDataRepository;
	}

	public void SetStartInfo(ServerStartOptions startOptions, SettingModel? model)
	{
		SetStartInfo((ProcessStartInfo startInfo) =>
		{
			startInfo.UseShellExecute = false;
			startInfo.CreateNoWindow = false;
			string value = (startOptions.HttpsEnabled ? $"https://localhost:{startOptions.HttpsPort}" : $"http://localhost:{startOptions.Port}");
			int shareAnalyzeData = (_appDataRepository.GetAnalyzeOptions().ShareAnalyzeData ? 1 : 0);
			startInfo.Arguments = $"--baseURL={value} --shareAnalyzeData={shareAnalyzeData}";
			if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) && Environment.UserName == "root")
			{
				Logger.LogInformation(ProcessTitle + " running as root");
				startInfo.Arguments = "--no-sandbox " + startInfo.Arguments;
			}
			if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows) && _appOptions.Mode == RunMode.Vision && model != null)
			{
				startInfo.Arguments += $" --screenType={model.ScreenSetting?.Type} --homeScreen={model.ScreenSetting?.HomeScreen?.Mode} --allScreen={model.ScreenSetting?.AllScreen?.Mode} --customScreen='{JsonSerializer.Serialize(model.ScreenSetting?.CustomScreen, new JsonSerializerOptions
				{
					PropertyNameCaseInsensitive = true,
					PropertyNamingPolicy = JsonNamingPolicy.CamelCase
				})}'";
			}
			if (_appOptions.Mode == RunMode.Vision)
			{
				startInfo.Arguments = (IsScreenIdentity ? (startInfo.Arguments + " --screenIdentify=true") : (startInfo.Arguments + " --mode=running --projectId=0"));
			}
		});
	}
}
