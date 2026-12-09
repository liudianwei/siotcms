using System;
using System.Text.Json;

namespace CMS.Framework.Variable;

public class VariableQueryInfo
{
	public int Id { get; set; }

	public string Name { get; set; }

	public int? Type { get; set; }

	public VariableRefTypeContent? TypeContent { get; set; }

	public VariableType TunnelType { get; set; }

	public JsonElement? Config { get; set; }

	[Obsolete]
	public int? DataType => Type;

	public VariableScopeType ScopeType { get; set; }

	public string? Description { get; set; }
}
