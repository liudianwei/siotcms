using CMS.Unit.Scripts.Models;

namespace CMS.Plugin.Scripts.Models;

/// <summary>
/// 画面Model
/// </summary>
public class ScriptsNodeDTO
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
	public ScriptsNodeType Type { get; set; }

	/// <summary>
	/// 排序
	/// </summary>
	public int? Sort { get; set; }
}
