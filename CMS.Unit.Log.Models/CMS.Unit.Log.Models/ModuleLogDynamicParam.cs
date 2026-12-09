namespace CMS.Unit.Log.Models;

public class ModuleLogDynamicParam
{
	public string? Key { get; set; }

	public string?[]? KeyArgs { get; set; }

	public string?[]? OldValues { get; set; }

	public string?[]? NewValues { get; set; }
}
