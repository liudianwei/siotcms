using System.Text.Json;
using CMS.Framework.Variable;

namespace CMS.Unit.Variable.Models;

public class VarTunnelRootTreeItem : VarBaseTreeItem
{
	public override string TreeType => "tunnel";

	public int TunnelId { get; set; }

	public VariableType Type { get; set; }

	public string? TypeTag { get; set; }

	public JsonElement? Config { get; set; }

	public bool Enable { get; set; }

	public VarTunnelTreeItem[]? Childs { get; set; }
}
