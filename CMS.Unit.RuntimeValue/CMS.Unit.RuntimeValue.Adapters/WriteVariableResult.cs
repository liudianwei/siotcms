using System.Collections.Generic;

namespace CMS.Unit.RuntimeValue.Adapters;

public class WriteVariableResult
{
	public bool AllSuccess { get; set; }

	public Dictionary<string, WriteVariableResultItem> Items { get; set; }

	public string? ActivityTraceId { get; set; }
}
