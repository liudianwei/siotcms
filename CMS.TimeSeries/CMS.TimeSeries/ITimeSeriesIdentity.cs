using System.Collections.Generic;

namespace CMS.TimeSeries;

public interface ITimeSeriesIdentity
{
	IEnumerable<string> Keys { get; }

	object? Get(string key);
}
