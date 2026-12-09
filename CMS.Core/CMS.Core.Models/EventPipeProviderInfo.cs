using System.Collections.Generic;
using System.Diagnostics.Tracing;
using Microsoft.Diagnostics.NETCore.Client;

namespace CMS.Core.Models;

public class EventPipeProviderInfo
{
	public string? Name { get; set; }

	public EventLevel Level { get; set; }

	public long Keyword { get; set; }

	public IDictionary<string, string>? Args { get; set; }

	public EventPipeProviderInfo()
	{
	}

	public EventPipeProviderInfo(string name, EventLevel level, long keyword)
	{
		Name = name;
		Level = level;
		Keyword = keyword;
	}

	public EventPipeProvider As()
	{
		return new EventPipeProvider(Name, Level, Keyword, Args);
	}
}
