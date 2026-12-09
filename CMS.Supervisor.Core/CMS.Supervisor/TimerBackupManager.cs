using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Ao.Lang.Runtime;
using CMS.Supervisor.Models;
using Microsoft.Extensions.Logging;
using Quartz;
using Quartz.Impl;
using Quartz.Util;

namespace CMS.Supervisor;

public class TimerBackupManager
{
	[DisallowConcurrentExecution]
	private sealed class Job : IJob
	{
		public const string TimerBackupManagerKey = "TimerBackupManager";

		public const string VersionKey = "Version";

		public const string RetryCountKey = "RetryCount";

		public const string CurrentRetryCountKey = "CurrentRetryCount";

		private static Task<DateTimeOffset> ScheduleNextAsync(TimeSpan after, long version, int currentRetryCount, int retryCount, IJobExecutionContext context)
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Expected Obj, but got Unknown
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Expected Obj, but got Unknown
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected Obj, but got Unknown
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected Obj, but got Unknown
			//IL_007c: Expected Obj, but got Unknown
			ITrigger val = TriggerBuilder.Create().StartAt(DateTimeOffset.UtcNow.Add(after)).Build();
			JobBuilder val2 = JobBuilder.Create<Job>();
			JobDataMap val3 = new JobDataMap();
			((DirtyFlagMap<string, object>)val3)["Version"] = version;
			((DirtyFlagMap<string, object>)val3)["TimerBackupManager"] = ((DirtyFlagMap<string, object>)(object)context.MergedJobDataMap)["TimerBackupManager"];
			((DirtyFlagMap<string, object>)val3)["RetryCount"] = retryCount;
			((DirtyFlagMap<string, object>)val3)["CurrentRetryCount"] = currentRetryCount;
			IJobDetail val4 = val2.UsingJobData(val3).Build();
			return context.Scheduler.ScheduleJob(val4, val, default(CancellationToken));
		}

		public async Task Execute(IJobExecutionContext context)
		{
			TimerBackupManager timerBackupManager = (TimerBackupManager)((DirtyFlagMap<string, object>)(object)context.MergedJobDataMap).Get("TimerBackupManager");
			ILogger<TimerBackupManager> logger = timerBackupManager.logger;
			IBackupOperator backupOperator = timerBackupManager.backupOperator;
			ProjectInfo currentProject = timerBackupManager.backupOperator.GetCurrentProject();
			long num = ((StringKeyDirtyFlagMap)context.MergedJobDataMap).GetLong("Version");
			int num2 = (context.MergedJobDataMap.TryGetValue("RetryCount", out var retryObj) ? Convert.ToInt32(retryObj) : context.RefireCount);
			int num4 = (context.MergedJobDataMap.TryGetValue("CurrentRetryCount", out var curRetryObj) ? Convert.ToInt32(curRetryObj) : 0);
			if (currentProject == null)
			{
				logger.LogWarning("Skip because the current project info is null");
				return;
			}
			if (num != timerBackupManager.version)
			{
				logger.LogWarning("Skip because the version update");
				return;
			}
			BackupModel backupMode = timerBackupManager.GetBackupMode();
			if (!backupMode.Enable || backupMode.Backup == null)
			{
				logger.LogInformation("The backup no enable or Backup is null");
				return;
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(backupMode.LogPath);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			string path = Path.Combine(backupMode.LogPath, "backup.log");
			using FileStream logFs = File.Open(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Read);
			using StreamWriter sw = new StreamWriter(logFs, Encoding.UTF8);
			logFs.Seek(0L, SeekOrigin.End);
			try
			{
				if (num4 != 0)
				{
					sw.WriteLine($"[{DateTime.Now}]现在重试第{num4}次");
				}
				sw.WriteLine($"[{DateTime.Now}]开始备份, {JsonSerializer.Serialize(currentProject, new JsonSerializerOptions
				{
					Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
				})}");
				string? text = backupOperator.BackupAll();
				if (string.IsNullOrEmpty(text))
				{
					throw new InvalidOperationException("Backup fail");
				}
				IEnumerable<string> source = Directory.EnumerateFiles(backupMode.BackupPath, "*.cmsbak");
				int num6 = source.Count() + 1 - backupMode.KeepFile;
				directoryInfo = new DirectoryInfo(backupMode.BackupPath);
				if (!directoryInfo.Exists)
				{
					directoryInfo.Create();
				}
				string text2 = $"V{currentProject.Version}_{currentProject.Name}_{currentProject.Id}_{DateTime.Now:yyyy-MM-dd HH_mm_ss}.cmsbak";
				File.Copy(text, Path.Combine(backupMode.BackupPath, text2));
				if (num6 > 0)
				{
					foreach (string item in source.OrderBy(File.GetLastWriteTime).Take(num6))
					{
						File.Delete(item);
					}
				}
				logger.LogInformation("Complated backup");
				backupOperator.ShowToast(string.Empty, "[" + text2 + "] " + LanguageManager.Instance.Root["BackupPlanManager:OkToast", Array.Empty<object>()]);
				sw.WriteLine($"[{DateTime.Now}]备份成功");
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "When backup file");
				sw.WriteLine($"[{DateTime.Now}]备份失败");
				sw.WriteLine(ex.ToString());
				backupOperator.ShowToast(string.Empty, $"[{DateTime.Now}]{LanguageManager.Instance.Root["BackupManager:BackupFail", Array.Empty<object>()]}");
				if (num4 + 1 <= num2)
				{
					DateTimeOffset dateTimeOffset = await ScheduleNextAsync(TimeSpan.FromMinutes(backupMode.RetryMinutes), num, num4 + 1, num2, context);
					sw.WriteLine($"[{DateTime.Now}]下一次触发备份会在{dateTimeOffset.DateTime.ToLocalTime()}");
					logger.LogInformation("Next fire time will be {nextFireTime}", dateTimeOffset.DateTime.ToLocalTime());
				}
				else
				{
					logger.LogWarning("The retry is end");
				}
			}
		}
	}

	private IScheduler scheduler;

	private BackupModel? backupMode;

	private ITrigger? trigger;

	private JobKey? jobKey;

	private long version;

	private readonly IBackupOperator backupOperator;

	private readonly SemaphoreSlim locker = new SemaphoreSlim(1, 1);

	private readonly AppDataRepository appDataRepository;

	private readonly ILogger<TimerBackupManager> logger;

	public TimerBackupManager(AppDataRepository appDataRepository, IBackupOperator backupOperator, ILogger<TimerBackupManager> logger)
	{
		scheduler = StdSchedulerFactory.GetDefaultScheduler(default(CancellationToken)).GetAwaiter().GetResult();
		if (!scheduler.IsStarted)
		{
			scheduler.Start(default(CancellationToken)).GetAwaiter().GetResult();
		}
		this.appDataRepository = appDataRepository;
		this.backupOperator = backupOperator;
		this.logger = logger;
	}

	public static IEnumerable<DateTime> GetTimeLocalAfter(string cronExpression, int count)
	{
		return from x in GetTimeAfter(cronExpression, count)
			select x.DateTime.ToLocalTime();
	}

	public static IEnumerable<DateTimeOffset> GetTimeAfter(string cronExpression, int count)
	{
		return GetTimeAfter(cronExpression, DateTimeOffset.Now, count);
	}

	public static IEnumerable<DateTimeOffset> GetTimeAfter(string cronExpression, DateTimeOffset startTime, int count)
	{
		CronExpression exp;
		try
		{
			exp = new CronExpression(cronExpression);
		}
		catch (Exception)
		{
			yield break;
		}
		for (int i = 0; i < count; i++)
		{
			DateTimeOffset t = exp.GetNextValidTimeAfter(startTime).Value;
			yield return t;
			startTime = t;
		}
	}

	public async Task StopAsync()
	{
		if (jobKey != null)
		{
			await scheduler.DeleteJob(jobKey, default(CancellationToken));
			logger.LogInformation("Deleted job {jobGroup}.{jobKey}", ((Key<JobKey>)(object)jobKey).Group, ((Key<JobKey>)(object)jobKey).Name);
			jobKey = null;
			trigger = null;
			version++;
		}
	}

	public async Task StartAsync()
	{
		locker.Wait();
		try
		{
			await StopAsync();
			version++;
			backupMode = GetBackupMode();
			if (!backupMode.Enable)
			{
				return;
			}
			DateTime dateTime = DateTime.Now;
			if (backupMode.Backup.Type == TimerBackupType.PreDay)
			{
				dateTime = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, backupMode.Backup.StartTime.Hours, backupMode.Backup.StartTime.Minutes, backupMode.Backup.StartTime.Seconds);
			}
			string cronExp = backupMode.Backup.ToCron();
			if (!CronExpression.IsValidExpression(cronExp))
			{
				logger.LogWarning("{cron} is not a valid expression", cronExp);
				return;
			}
			if (dateTime <= DateTime.Now)
			{
				dateTime = dateTime.AddDays(1.0);
			}
			TriggerBuilder val = TriggerBuilder.Create();
			if (backupMode.Backup.Type == TimerBackupType.PreDay)
			{
				val = val.StartAt((DateTimeOffset)dateTime);
			}
			trigger = CronScheduleTriggerBuilderExtensions.WithCronSchedule(val, cronExp).Build();
			JobBuilder val2 = JobBuilder.Create<Job>();
			JobDataMap val3 = new JobDataMap();
			((DirtyFlagMap<string, object>)val3)["Version"] = version;
			((DirtyFlagMap<string, object>)val3)["TimerBackupManager"] = this;
			((DirtyFlagMap<string, object>)val3)["RetryCount"] = backupMode.RetryCount;
			IJobDetail detail = val2.UsingJobData(val3).Build();
			jobKey = detail.Key;
			DateTimeOffset dateTimeOffset = await scheduler.ScheduleJob(detail, trigger, default(CancellationToken));
			logger.LogInformation("{cron} start the next fire time is {nextFireTime} {jobGroup}.{jobName} [{version}]", cronExp, dateTimeOffset.DateTime.ToLocalTime(), ((Key<JobKey>)(object)detail.Key).Group, ((Key<JobKey>)(object)detail.Key).Name, version);
		}
		finally
		{
			locker.Release();
		}
	}

	public BackupModel GetBackupMode()
	{
		return appDataRepository.GetSetting<BackupModel>();
	}

	public void SetBackupMode(BackupModel mode)
	{
		appDataRepository.SaveSetting(mode);
		HandleAutoBackup();
	}

	public void HandleAutoBackup()
	{
		if (!GetBackupMode().Enable)
		{
			StopAsync().GetAwaiter().GetResult();
		}
		else
		{
			StartAsync().GetAwaiter().GetResult();
		}
	}
}
