using System;
using System.Collections.Generic;

namespace CMS.DataPersistence;

public class UpdateOptions
{
	public bool AddOrUpdate { get; set; }

	public IEnumerable<string> IgnoreUpdates { get; set; } = Array.Empty<string>();

	public IEnumerable<string> IgnoreComparer { get; set; } = Array.Empty<string>();

	public string[]? KeyColumns { get; set; }
}
