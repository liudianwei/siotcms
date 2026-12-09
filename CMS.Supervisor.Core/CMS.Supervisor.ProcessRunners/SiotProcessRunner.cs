using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Logging;

namespace CMS.Supervisor.ProcessRunners;

public class SiotProcessRunner : ProcessRunner
{
	public override string ProcessName
	{
		get
		{
			if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
			{
				return "siot_watchdog";
			}
			return "siot_watchdog.exe";
		}
	}

	public override string ProcessFolderName => "siot";

	public override string[] RelatedProcessNames => new string[3] { "siot_labelbrowse_server", "siot_maintainserver", "SIOT" };

	public override string ProcessTitle => "SIOT";

	public override bool SupportCancelSignal => false;

	public SiotProcessRunner(ILogger<SiotProcessRunner> logger)
		: base(logger)
	{
	}

	public void SetStartInfo(bool hidden = true)
	{
		SetStartInfo((ProcessStartInfo startInfo) =>
		{
			if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
			{
				startInfo.UseShellExecute = false;
				startInfo.CreateNoWindow = hidden;
			}
			else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
			{
				startInfo.EnvironmentVariables["LD_LIBRARY_PATH"] = Path.Combine(ProcessFolderPath, "lib") + ":" + Path.Combine(ProcessFolderPath, "lib", "grpc");
			}
		});
	}
}
