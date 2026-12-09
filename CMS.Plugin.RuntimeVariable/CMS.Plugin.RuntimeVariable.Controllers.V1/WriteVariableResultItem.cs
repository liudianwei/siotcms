using CMS.Unit.RuntimeValue.Models;

namespace CMS.Plugin.RuntimeVariable.Controllers.V1;

public struct WriteVariableResultItem
{
	public object? Value;

	public DataQuality? Quality;

	public string? ErrorMsg;
}
