using CMS.Unit.RuntimeValue.Models;

namespace CMS.Plugin.RuntimeVariable.Hubs;

public class VariableHubValue
{
	public string? Name { get; set; }

	public bool? CollectStatus { get; set; }

	public object? Value { get; set; }

	public DataQuality? DataQuality { get; set; }

	public string? UpdateTime { get; set; }
}
