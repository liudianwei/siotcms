using System.Text.Json.Serialization;

namespace CMS.Plugin.Interaction.Models;

/// <summary>
/// 画面内容
/// </summary>
public class ViewContent
{
	/// <summary>
	/// 页面内容
	/// </summary>
	[JsonPropertyName("content")]
	public string? Content { get; set; }

	/// <summary>
	/// 权限内容
	/// </summary>
	[JsonPropertyName("permissions")]
	public string? Permissions { get; set; }

	/// <summary>
	/// 统计信息
	/// </summary>
	[JsonPropertyName("statistics")]
	public string? Statistics { get; set; }

	/// <summary>
	/// 是否存在事件
	/// </summary>
	[JsonPropertyName("hasEvent")]
	public bool? HasEvent { get; set; }
}
