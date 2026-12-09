using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace CMS.Supervisor.ProcessRunners;

public class ScriptProcessRunner : ProcessRunner
{
	private string? port;

	public override string ProcessName => "Syc.ScriptExecuter.exe";

	public override string ProcessFolderName => "script";

	public override string ProcessTitle => "Script";

	public override bool SupportCancelSignal => true;

	public ScriptProcessRunner(ILogger<ScriptProcessRunner> logger)
		: base(logger)
	{
	}

	public void SetListenPort(string port, bool hidden = true)
	{
		this.port = port;
		SetStartInfo((ProcessStartInfo startInfo) =>
		{
			startInfo.UseShellExecute = false;
			startInfo.CreateNoWindow = hidden;
			startInfo.EnvironmentVariables.Add("CMS__Regist", "http://127.0.0.1:" + port + "/api/v1/scripts/discover/regist");
			startInfo.EnvironmentVariables.Add("CMS__Ping", "http://127.0.0.1:" + port + "/api/v1/scripts/discover/ping");
		});
	}
}
