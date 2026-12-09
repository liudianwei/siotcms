using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using CMS.Supervisor.Models;
using CMS.Supervisor.RemoteServices.Interfaces;
using Microsoft.Extensions.Logging;

namespace CMS.Supervisor.ProcessRunners;

public class RemoteProcessRunner : ProcessRunner
{
	private readonly ISiotVpnProxyService _siotApi;

	private readonly AppDataRepository _appRepository;

	public override string ProcessName => "siot_vpn_proxy.exe";

	public override string ProcessFolderName => Path.Combine("siot", "vpn_proxy");

	public override string ProcessTitle => "Remote";

	public override bool SupportCancelSignal => false;

	public RemoteProcessRunner(ILogger<FilebeatProcessRunner> logger, ISiotVpnProxyService siotApi, AppDataRepository appRepository)
		: base(logger)
	{
		_siotApi = siotApi;
		_appRepository = appRepository;
	}

	public void SetStartInfo(bool hidden = true)
	{
		SetStartInfo((ProcessStartInfo startInfo) =>
		{
			startInfo.UseShellExecute = false;
			startInfo.CreateNoWindow = hidden;
		});
	}

	public override int Start(bool waitForExit = false)
	{
		return StartAsync(waitForExit).GetAwaiter().GetResult().Item1;
	}

	public async Task<(int, string?)> StartAsync(bool waitForExit = false)
	{
		int num = base.Start(waitForExit);
		if (num != 0)
		{
			return (num, null);
		}
		if (!(await _siotApi.UpdateRemoteStatusAsync(status: true)))
		{
			return (1, null);
		}
		RemoteStartOptions remoteStartOptions = _appRepository.GetRemoteStartOptions();
		(bool, string) tuple = await _siotApi.UpdateRemoteConfigAsync(enable: true, remoteStartOptions);
		return ((!tuple.Item1) ? 1 : 0, tuple.Item2);
	}

	public override void Stop()
	{
		if (Process != null && !Process.HasExited)
		{
			_siotApi.UpdateRemoteConfigAsync(enable: false).GetAwaiter().GetResult();
		}
		base.Stop();
	}

	public Task<bool> GetConnectStatusAsync()
	{
		return _siotApi.GetConnectStatusAsync();
	}
}
