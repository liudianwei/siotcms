using CMS.Unit.RuntimeValue.Models;

namespace CMS.Unit.RuntimeValue.Adapters;

public class WriteVariableResultItem
{
	public object? Value { get; set; }

	public DataQuality? Quality { get; set; }

	public string? ErrorMsg { get; set; }
}
