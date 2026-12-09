using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Supervisor.Utils;

public static class TrackHelper
{
	public static readonly string TrackPath;

	public static readonly string OlfPath;

	private static readonly object olfLocker;

	private static Process? olfProcess;

	public static event EventHandler<bool>? OlfRunningChanged;

	static TrackHelper()
	{
		TrackPath = Path.Combine(AppContext.BaseDirectory, "ref-bin", "tracker", "Tracker.exe");
		OlfPath = Path.Combine(AppContext.BaseDirectory, "ref-bin", "olf", "OLF.exe");
		olfLocker = new object();
		Task.Factory.StartNew((Func<Task>)CheckOLFExists);
	}

	private static async Task CheckOLFExists()
	{
		while (true)
		{
			try
			{
				lock (olfLocker)
				{
					olfProcess = Process.GetProcessesByName("OLF").FirstOrDefault();
					if (olfProcess != null && !olfProcess.HasExited)
					{
						OlfRunningChanged?.Invoke(null, e: true);
					}
					else
					{
						OlfRunningChanged?.Invoke(null, e: false);
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				await Task.Delay(1000);
			}
		}
	}

	public static void StopOLF()
	{
		lock (olfLocker)
		{
			if (olfProcess != null && !olfProcess.HasExited)
			{
				olfProcess?.Kill();
				OlfRunningChanged?.Invoke(null, e: false);
			}
		}
	}

	public static void StartOLF()
	{
		lock (olfLocker)
		{
			if (olfProcess != null && !olfProcess.HasExited)
			{
				olfProcess?.Kill();
				OlfRunningChanged?.Invoke(null, e: false);
			}
			olfProcess = new Process
			{
				StartInfo = new ProcessStartInfo
				{
					FileName = OlfPath,
					WorkingDirectory = Path.GetDirectoryName(OlfPath),
					CreateNoWindow = false,
					ArgumentList = 
					{
						Path.Combine(AppContext.BaseDirectory, "host", "traces"),
						"--urls",
						"http://*:19988"
					}
				}
			};
			olfProcess.Start();
			OlfRunningChanged?.Invoke(null, e: true);
		}
	}

	public static void StartTrack(string? savePath = null, bool withDump = false, int? traceTimeS = null)
	{
		Process process = new Process();
		process.StartInfo = new ProcessStartInfo
		{
			FileName = TrackPath,
			ArgumentList = 
			{
				"CMS.Host",
				withDump ? "true" : "false",
				traceTimeS.GetValueOrDefault().ToString(),
				savePath ?? string.Empty
			},
			UseShellExecute = true
		};
		process.Start();
		process.WaitForExit();
	}
}
