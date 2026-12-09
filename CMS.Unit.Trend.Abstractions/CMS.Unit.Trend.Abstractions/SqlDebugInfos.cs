using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS.Unit.Trend.Abstractions;

public class SqlDebugInfos : List<SqlDebugInfo>
{
	private object _lock = new object();

	public Guid Start(string? sql = null)
	{
		SqlDebugInfo sqlDebugInfo = new SqlDebugInfo(sql);
		lock (_lock)
		{
			Add(sqlDebugInfo);
		}
		return sqlDebugInfo.Start(sql);
	}

	public void Stop(Guid? translationId, string? sql = null, IReadOnlyDictionary<string, object> sqlArgs = null)
	{
		if (sql != null && sqlArgs != null)
		{
			foreach (KeyValuePair<string, object> sqlArg in sqlArgs)
			{
				sql = sql.Replace(sqlArg.Key, sqlArg.Value.ToString());
			}
		}
		lock (_lock)
		{
			this.FirstOrDefault((SqlDebugInfo e) =>
			{
				Guid translationId2 = e.TranslationId;
				Guid? guid = translationId;
				return translationId2 == guid;
			})?.Stop(sql);
		}
	}
}
