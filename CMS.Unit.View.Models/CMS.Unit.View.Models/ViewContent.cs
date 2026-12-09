using System.Text.Json.Serialization;

namespace CMS.Unit.View.Models;

public class ViewContent
{
	[JsonPropertyName("body")]
	public ViewContentCanvasNode? Root { get; set; }
}
