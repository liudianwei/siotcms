using System.Text.Json.Serialization;

namespace CMS.Plugin.Interaction.Models;

/// <summary>
/// 画面节点
/// </summary>
public class ViewNode
{
	/// <summary>
	/// 节点ID
	/// </summary>
	[JsonPropertyName("id")]
	public long Id { get; set; }

	/// <summary>
	/// 节点名
	/// </summary>
	[JsonPropertyName("name")]
	public string? Name { get; set; }

	/// <summary>
	/// 节点类型
	/// </summary>
	[JsonPropertyName("type")]
	public ViewNodeType Type { get; set; }

	/// <summary>
	/// 子节点
	/// </summary>
	[JsonPropertyName("child")]
	public ViewNode[]? Child { get; set; }
}
