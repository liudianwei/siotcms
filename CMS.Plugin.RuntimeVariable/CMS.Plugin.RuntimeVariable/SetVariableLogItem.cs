using CMS.Unit.RuntimeValue.Models;

namespace CMS.Plugin.RuntimeVariable;

public class SetVariableLogItem
{
	public string Variable { get; set; }

	public DataQuality? Quality { get; set; }

	public string Value { get; set; }

	public string PreValue { get; set; }
}
