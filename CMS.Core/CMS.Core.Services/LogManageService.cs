using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using Microsoft.Extensions.Logging;
using NLog;

namespace CMS.Core.Services;

/// <summary>
/// 日志管理服务
/// </summary>
public class LogManageService : IDisposable
{
	private readonly Timer _monitorTimer;

	private readonly Microsoft.Extensions.Logging.ILogger _logger;

	private long _maxRetentionDays = 30L;

	private long _maxStorageCapacity = 10L;

	private string _logPath = Path.Combine(AppContext.BaseDirectory, "logs");

	public LogManageService(ILogger<LogManageService> logger)
	{
		_monitorTimer = new Timer(MonitorTimerCallback, null, TimeSpan.Zero, TimeSpan.FromSeconds(60.0));
		_logger = logger;
		InitSettings();
	}

	private void InitSettings()
	{
		if (LogManager.Configuration.Variables.TryGetValue("MaxRetentionDays", out var value) && long.TryParse(value.ToString(), out var result))
		{
			_maxRetentionDays = result;
		}
		if (LogManager.Configuration.Variables.TryGetValue("MaxStorageCapacity", out var value2) && long.TryParse(value2.ToString(), out var result2))
		{
			_maxStorageCapacity = result2;
		}
		if (LogManager.Configuration.Variables.TryGetValue("Rootdir", out var value3) && LogManager.Configuration.Variables.TryGetValue("Logdir", out var value4))
		{
			_logPath = Path.Combine(AppContext.BaseDirectory, value3.ToString() ?? string.Empty, value4.ToString() ?? string.Empty);
		}
	}

	/// <summary>
	/// 监测时钟回调
	/// </summary>
	/// <param name="state"></param>
	private void MonitorTimerCallback(object? state)
	{
		try
		{
			DeleteExpiredLog();
			DeleteLogsBeyondMaxStorage();
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "删除日志文件出现异常");
		}
	}

	/// <summary>
	/// 删除过期的日志
	/// </summary>
	private void DeleteExpiredLog()
	{
		if (!Directory.Exists(_logPath))
		{
			return;
		}
		string[] directories = Directory.GetDirectories(_logPath);
		foreach (string path in directories)
		{
			if (DateTime.TryParseExact(Path.GetFileName(path), "yyyy-MM-dd", null, DateTimeStyles.None, out var result) && _maxRetentionDays > 0 && DateTime.Now.AddDays(-_maxRetentionDays) > result)
			{
				Directory.Delete(path, recursive: true);
			}
		}
	}

	/// <summary>
	/// 如果日志大小超界，按日期顺序排序删除第一天日志
	/// </summary>
	private void DeleteLogsBeyondMaxStorage()
	{
		if (!Directory.Exists(_logPath) || GetFolderSize(_logPath) <= _maxStorageCapacity * 1024 * 1024 * 1024)
		{
			return;
		}
		IOrderedEnumerable<DirectoryInfo> orderedEnumerable = from a in new DirectoryInfo(_logPath).GetDirectories()
			orderby a.CreationTime
			select a;
		string text = string.Empty;
		foreach (DirectoryInfo item in orderedEnumerable)
		{
			if (DateTime.TryParseExact(Path.GetFileName(item.FullName), "yyyy-MM-dd", null, DateTimeStyles.None, out var _))
			{
				text = item.FullName;
				break;
			}
		}
		if (!string.IsNullOrWhiteSpace(text))
		{
			Directory.Delete(text, recursive: true);
		}
	}

	private long GetFolderSize(string folderPath)
	{
		return new DirectoryInfo(folderPath).EnumerateFiles("*.*", SearchOption.AllDirectories).Sum((FileInfo file) => file.Length);
	}

	public void Dispose()
	{
		_monitorTimer?.Dispose();
	}
}
