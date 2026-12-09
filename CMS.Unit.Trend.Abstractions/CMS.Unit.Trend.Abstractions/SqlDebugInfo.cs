using System;

namespace CMS.Unit.Trend.Abstractions;

public class SqlDebugInfo
{
	public Guid TranslationId { get; set; }

	public string? SQL { get; set; }

	public double Cost { get; set; }

	public DateTime ExecuteTime { get; set; }

	public SqlDebugInfo(string? sql = null)
	{
		Start(sql);
	}

	public Guid Start(string? sql)
	{
		ExecuteTime = DateTime.Now;
		TranslationId = Guid.NewGuid();
		if (sql != null)
		{
			SQL = sql;
		}
		return TranslationId;
	}

	public void Stop(string? sql)
	{
		Cost = (DateTime.Now - ExecuteTime).TotalMilliseconds;
		if (sql != null)
		{
			SQL = sql;
		}
	}
}
