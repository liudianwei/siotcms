using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace CMS.Supervisor.ProcessRunners;

public class RedisProcessRunner : ProcessRunner
{
	public override string ProcessName => "redis-server.exe";

	public override string ProcessFolderName => "redis";

	public string Arguments => ".\\redis.windows.conf";

	public override string ProcessTitle => "Redis";

	public override bool SupportCancelSignal => true;

	public RedisProcessRunner(ILogger<RedisProcessRunner> logger)
		: base(logger)
	{
	}

	public void SetStartInfo(bool hidden = true)
	{
		SetStartInfo((ProcessStartInfo startInfo) =>
		{
			startInfo.UseShellExecute = false;
			startInfo.CreateNoWindow = hidden;
			startInfo.Arguments = Arguments;
		});
	}
}
