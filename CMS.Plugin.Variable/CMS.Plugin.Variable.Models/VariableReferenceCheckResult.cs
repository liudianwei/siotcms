using CMS.Unit.RuntimeValue.Models;

namespace CMS.Plugin.Variable.Models;

public class VariableReferenceCheckResult
{
	public string Name { get; set; }

	public VariableReferenceRecord[] Records { get; set; }

	public VariableReferenceCheckSuggestions Suggestions { get; set; }
}
