using System.Text.Json;

namespace CMS.Framework.Variable;

public class VariableInfo
{
	public int Id { get; set; }

	public string Name { get; set; }

	public VariableType Type { get; set; }

	public JsonElement? Config { get; set; }

	public VariableDataType DataType { get; set; }

	public VariableScopeType ScopeType { get; set; }

	public string? Description { get; set; }
}
