using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace CMS.Supervisor.ProcessRunners;

public class FilebeatProcessRunner : ProcessRunner
{
	public override string ProcessName => "filebeat.exe";

	public override string ProcessFolderName => "filebeat";

	public override string ProcessTitle => "Filebeat";

	public string Arguments => "-e -c filebeat.yml";

	public override bool SupportCancelSignal => true;

	public FilebeatProcessRunner(ILogger<FilebeatProcessRunner> logger)
		: base(logger)
	{
	}

	public void SetStartInfo()
	{
		SetStartInfo((ProcessStartInfo startInfo) =>
		{
			startInfo.UseShellExecute = false;
			startInfo.CreateNoWindow = true;
			startInfo.Arguments = Arguments;
		});
	}
}
