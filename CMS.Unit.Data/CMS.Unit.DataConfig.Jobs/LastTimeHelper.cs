using System;
using System.IO;
using System.Text;

namespace CMS.Unit.DataConfig.Jobs;

internal class LastTimeHelper
{
	public const string LastTimeFileName = "lastTimes";

	public static void SetLastBackupTime(string path, DateTime time, string tableName)
	{
		using FileStream fileStream = File.Open(Path.Combine(path, tableName + ".lastTimes"), FileMode.Create);
		byte[] bytes = Encoding.UTF8.GetBytes(time.ToString("yyyy-MM-dd HH:mm:ss.fffffff"));
		fileStream.Write(bytes);
	}

	public static DateTime? GetLastBackupTime(string path, string tableName)
	{
		string path2 = Path.Combine(path, tableName + ".lastTimes");
		if (File.Exists(path2))
		{
			return DateTime.Parse(File.ReadAllText(path2));
		}
		return null;
	}
}
