namespace CMS.Explorer.Plugin.View.Models;

/// <summary>
/// 画面内容Model
/// </summary>
public class ViewContentDTO
{
	/// <summary>
	/// 页面内容
	/// </summary>
	public string Content { get; set; }

	/// <summary>
	/// 权限内容
	/// </summary>
	public string? Permissions { get; set; }

	/// <summary>
	/// 统计信息
	/// </summary>
	public string? Statistics { get; set; }

	/// <summary>
	/// 是否存在事件
	/// </summary>
	public bool? HasEvent { get; set; }
}
