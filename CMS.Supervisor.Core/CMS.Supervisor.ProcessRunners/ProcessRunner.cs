using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using CMS.Supervisor.Utils;
using Microsoft.Extensions.Logging;

namespace CMS.Supervisor.ProcessRunners;

public abstract class ProcessRunner
{
	internal ILogger Logger { get; private set; }

	public virtual string ProcessRootFolderName => "ref-bin";

	public abstract string ProcessName { get; }

	public abstract string ProcessFolderName { get; }

	public abstract string ProcessTitle { get; }

	public abstract bool SupportCancelSignal { get; }

	public string ProcessFolderPath => Path.Combine(AppContext.BaseDirectory, ProcessRootFolderName, ProcessFolderName);

	public string ProcessPath => Path.Combine(ProcessFolderPath, ProcessName);

	public virtual string[] RelatedProcessNames => Array.Empty<string>();

	public ProcessStartInfo? ProcessStartInfo { get; protected set; }

	public Process? Process { get; protected set; }

	public ProcessRunnerState ProcessState { get; internal set; }

	public bool AutoRestart { get; set; }

	public event Action? ProcessExited;

	public event Action? ProcessStarted;

	public event Action? ProcessStopped;

	protected ProcessRunner(ILogger logger)
	{
		Logger = logger;
	}

	public void SetStartInfo(Action<ProcessStartInfo> configure)
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo
		{
			FileName = ProcessPath,
			WorkingDirectory = ProcessFolderPath
		};
		configure(processStartInfo);
		ProcessStartInfo = processStartInfo;
	}

	public virtual int Start(bool waitForExit = false)
	{
		if (ProcessStartInfo == null)
		{
			throw new ArgumentNullException("ProcessStartInfo");
		}
		if (Process != null)
		{
			Stop();
		}
		else
		{
			KillExistProcesses();
		}
		ProcessState = ProcessRunnerState.Waiting;
		Process = System.Diagnostics.Process.Start(ProcessStartInfo);
		if (Process == null)
		{
			throw new Exception("Process failed to start");
		}
		ProcessState = ProcessRunnerState.Started;
		ProcessStarted?.Invoke();
		int result = 0;
		if (waitForExit)
		{
			Process.WaitForExit();
			result = Process.ExitCode;
		}
		else
		{
			Process.EnableRaisingEvents = true;
			Process.Exited += OnProcessExited;
		}
		Logger.LogInformation(ProcessTitle + " started");
		return result;
	}

	public virtual void Stop()
	{
		try
		{
			if (Process != null)
			{
				Process.Exited -= OnProcessExited;
				if (!Process.HasExited)
				{
					ProcessState = ProcessRunnerState.Waiting;
					if (SupportCancelSignal)
					{
						if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
						{
							ProcessHelper.StopProcess(Process, TimeSpan.FromSeconds(30.0));
						}
					}
					else
					{
						Process.CloseMainWindow();
					}
				}
				Process?.Dispose();
				Process = null;
			}
		}
		catch (Exception exception)
		{
			Logger.LogWarning(exception, "Failed to stop " + ProcessTitle);
		}
		KillExistProcesses();
		ProcessState = ProcessRunnerState.Stopped;
		ProcessStopped?.Invoke();
		Logger.LogInformation(ProcessTitle + " stopped");
	}

	protected void KillExistProcesses()
	{
		KillProcesses(ProcessName);
		RelatedProcessNames.ToList().ForEach(KillProcesses);
	}

	protected void KillProcesses(string processName)
	{
		Logger.LogInformation("Find exist process " + processName);
		Process[] processesByName = System.Diagnostics.Process.GetProcessesByName(RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? Path.GetFileNameWithoutExtension(processName) : processName);
		foreach (Process process in processesByName)
		{
			try
			{
				if (!process.HasExited)
				{
					Logger.LogInformation("Kill " + process.ProcessName);
					process.Kill();
					process.WaitForExit();
				}
			}
			catch (Exception exception)
			{
				Logger.LogWarning(exception, "Failed to kill " + process.ProcessName);
			}
		}
	}

	protected void OnProcessExited(object? sender, EventArgs e)
	{
		if (AutoRestart && Process != null && Process.HasExited && Process.ExitCode != 0)
		{
			Process.Dispose();
			Process = null;
			Start();
		}
		else
		{
			ProcessState = ProcessRunnerState.Exited;
			ProcessExited?.Invoke();
		}
	}
}
