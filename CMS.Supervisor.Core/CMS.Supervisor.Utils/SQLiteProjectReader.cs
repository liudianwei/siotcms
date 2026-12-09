using System;
using System.Data.Common;
using CMS.Supervisor.Models;
using Microsoft.Data.Sqlite;

namespace CMS.Supervisor.Utils;

public static class SQLiteProjectReader
{
	public static ProjectInfo ReadInfo(string projectFilePath)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		try
		{
			ProjectInfo projectInfo = new ProjectInfo(projectFilePath);
			SqliteConnection val = new SqliteConnection("Data Source=" + projectFilePath + ";Pooling=False;");
			try
			{
				((DbConnection)(object)val).Open();
				SqliteCommand val2 = val.CreateCommand();
				((DbCommand)(object)val2).CommandText = "SELECT key, value FROM project_infos;";
				SqliteDataReader val3 = val2.ExecuteReader();
				try
				{
					while (((DbDataReader)(object)val3).Read())
					{
						string key = ((DbDataReader)(object)val3).GetString(0);
						string value = ((DbDataReader)(object)val3).GetString(1);
						projectInfo.SetDbValue(key, value);
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			return projectInfo;
		}
		catch (Exception)
		{
			return new ProjectInfo();
		}
	}

	public static bool UpdateInfo(string projectFilePath, string key, string value)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		try
		{
			SqliteConnection val = new SqliteConnection("Data Source=" + projectFilePath + ";Pooling=False;");
			try
			{
				((DbConnection)(object)val).Open();
				SqliteCommand val2 = val.CreateCommand();
				((DbCommand)(object)val2).CommandText = $"UPDATE project_infos SET value='{value}' WHERE key='{key}';";
				if (((DbCommand)(object)val2).ExecuteNonQuery() > 0)
				{
					return true;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception)
		{
			return false;
		}
		return false;
	}
}
