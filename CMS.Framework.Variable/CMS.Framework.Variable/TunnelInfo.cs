using System.Text.Json;

namespace CMS.Framework.Variable;

public class TunnelInfo
{
	public int Id { get; set; }

	public string Name { get; set; }

	public VariableType Type { get; set; }

	public JsonElement? Config { get; set; }
}
