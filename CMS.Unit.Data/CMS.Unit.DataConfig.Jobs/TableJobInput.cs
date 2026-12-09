using System;
using System.IO;

namespace CMS.Unit.DataConfig.Jobs;

public class TableJobInput : TableJobInputIdentity
{
	public string? BasePath { get; set; }

	public DateTime StartAt { get; set; }

	public string? Cron { get; set; }

	public TimeSpan Interval { get; set; }

	public int? RepeatCount { get; set; }

	public string EnsureFolderCreate(string name)
	{
		if (string.IsNullOrEmpty(BasePath))
		{
			BasePath = Path.Combine(AppContext.BaseDirectory, "data", "backup");
		}
		string text = Path.Combine(BasePath, name);
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		else
		{
			foreach (string item in Directory.EnumerateFiles(text))
			{
				File.Delete(item);
			}
		}
		return text;
	}
}
