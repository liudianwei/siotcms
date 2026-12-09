using CMS.Unit.View.Models;

namespace CMS.Explorer.Plugin.View.Models;

/// <summary>
/// 画面Model
/// </summary>
public class ViewNodeDTO
{
	/// <summary>
	/// 父节点ID
	/// </summary>
	public long? ParentId { get; set; }

	/// <summary>
	/// 节点名
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 节点类型
	/// </summary>
	public ViewNodeType Type { get; set; }

	/// <summary>
	/// 排序
	/// </summary>
	public int? Sort { get; set; }

	/// <summary>
	/// 复制来源
	/// </summary>
	public long? CopyFrom { get; set; }
}
