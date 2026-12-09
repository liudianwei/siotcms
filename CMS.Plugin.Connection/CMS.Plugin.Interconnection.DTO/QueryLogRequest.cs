using System;

namespace CMS.Plugin.Interconnection.DTO;

public class QueryLogRequest
{
	public string? Method { get; set; }

	public bool? IsSuccess { get; set; }

	public string? BeginTime { get; set; }

	public string? EndTime { get; set; }

	public string? Keyword { get; set; }

	public DateTime? GetBeginTimeAsDateTime()
	{
		if (DateTime.TryParse(BeginTime, out var result))
		{
			return result;
		}
		return null;
	}

	public DateTime? GetEndTimeAsDateTime()
	{
		if (DateTime.TryParse(EndTime, out var result))
		{
			return result;
		}
		return null;
	}
}
