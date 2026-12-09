using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using Microsoft.Extensions.Logging;
using NLog;

namespace CMS.Core.Services;

public class LogManageService
{
	private readonly Timer _monitorTimer;

	private readonly Microsoft.Extensions.Logging.ILogger _logger;

	public LogManageService(ILogger<LogManageService> logger)
	{
		_monitorTimer = new Timer(MonitorTimerCallback, null, TimeSpan.Zero, TimeSpan.FromSeconds(60.0));
		_logger = logger;
	}

	private void MonitorTimerCallback(object state)
	{
		try
		{
			DeleteExpiredLog();
			DeleteLogsBeyondMaxStorage();
		}
		catch (Exception ex)
		{
			_logger.LogError("删除日志文件出现异常,详细信息：" + ex.ToString());
		}
	}

	private void DeleteExpiredLog()
	{
		int.TryParse(((object)LogManager.Configuration.Variables["MaxRetentionDays"]).ToString(), out var result);
		string path = ((object)LogManager.Configuration.Variables["Rootdir"]).ToString();
		string path2 = ((object)LogManager.Configuration.Variables["Logdir"]).ToString();
		string[] directories = Directory.GetDirectories(Path.Combine(AppContext.BaseDirectory, path, path2));
		foreach (string path3 in directories)
		{
			if (DateTime.TryParseExact(Path.GetFileName(path3), "yyyy-MM-dd", null, DateTimeStyles.None, out var result2) && result > 0 && DateTime.Now.AddDays(-result) > result2)
			{
				Directory.Delete(path3, recursive: true);
			}
		}
	}

	private void DeleteLogsBeyondMaxStorage()
	{
		long.TryParse(((object)LogManager.Configuration.Variables["MaxStorageCapacity"]).ToString(), out var result);
		string path = ((object)LogManager.Configuration.Variables["Rootdir"]).ToString();
		string path2 = ((object)LogManager.Configuration.Variables["Logdir"]).ToString();
		string text = Path.Combine(AppContext.BaseDirectory, path, path2);
		if (Directory.Exists(text) && GetFolderSize(text) > result * 1024 * 1024 * 1024)
		{
			var source = from subDir in new DirectoryInfo(text).GetDirectories()
				select new
				{
					FullName = subDir.FullName,
					FolderName = subDir.Name,
					CreationDate = subDir.CreationTime
				} into b
				orderby b.CreationDate
				select b;
			if (source.Count() > 1)
			{
				Directory.Delete(source.FirstOrDefault().FullName, recursive: true);
			}
		}
	}

	private long GetFolderSize(string folderPath)
	{
		return new DirectoryInfo(folderPath).EnumerateFiles("*.*", SearchOption.AllDirectories).Sum((FileInfo file) => file.Length);
	}
}
