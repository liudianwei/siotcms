using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CMS.Unit.View.Models;

public class ViewContentEventBlock
{
	[JsonPropertyName("id")]
	public string? Id { get; set; }

	[JsonPropertyName("class")]
	public string? Class { get; set; }

	[JsonPropertyName("isEnable")]
	public bool IsEnable { get; set; }

	[JsonPropertyName("children")]
	public JsonElement? Children { get; set; }

	[JsonPropertyName("event")]
	public JsonElement? Event { get; set; }

	[JsonIgnore]
	public ViewContentCanvasNode? ParentNode { get; set; }

	[JsonIgnore]
	public List<string>? ExpressionValues { get; set; }
}
