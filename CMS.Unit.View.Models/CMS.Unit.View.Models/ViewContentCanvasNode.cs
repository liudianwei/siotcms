using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CMS.Unit.View.Models;

public class ViewContentCanvasNode
{
	[JsonPropertyName("id")]
	public string? Id { get; set; }

	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("is")]
	public string? Is { get; set; }

	[JsonPropertyName("props")]
	public JsonElement? Props { get; set; }

	[JsonPropertyName("blocks")]
	public ViewContentEventBlock[]? Blocks { get; set; }

	[JsonPropertyName("childNodes")]
	public ViewContentCanvasNode[]? ChildNodes { get; set; }

	[JsonPropertyName("permission")]
	public bool Permission { get; set; }

	[JsonIgnore]
	public ViewContentCanvasNode? ParentNode { get; set; }

	[JsonIgnore]
	public List<string>? PropsValues { get; set; }
}
