using System;
using System.IO;

namespace CMS.Unit.DataConfig.Jobs;

internal class BackupCleanLogger : IDisposable
{
	public TextWriter TextWriter { get; }

	public static BackupCleanLogger CreateFromFile(string path)
	{
		FileStream fileStream = File.Open(path, FileMode.OpenOrCreate);
		fileStream.Seek(0L, SeekOrigin.End);
		return new BackupCleanLogger(new StreamWriter(fileStream));
	}

	public BackupCleanLogger(TextWriter textWriter)
	{
		TextWriter = textWriter;
	}

	public void AppendAction(bool isBackup)
	{
		AppendLine("ActionType = " + (isBackup ? "Backup" : "Clear"));
	}

	public void AppendCurrentTime()
	{
		AppendLine("ActionTime = " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
	}

	public void AppendInfo(string projectId, string database, string table)
	{
		AppendLine("ProjectId = " + projectId);
		AppendLine("Database = " + database);
		AppendLine("Table = " + table);
	}

	public void AppendLine(string line)
	{
		TextWriter.WriteLine(line);
	}

	public void Append(string text)
	{
		TextWriter.Write(text);
	}

	public void Dispose()
	{
		TextWriter.Dispose();
		GC.SuppressFinalize(this);
	}
}
