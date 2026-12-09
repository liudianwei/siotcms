using CMS.Unit.Connection.Models.Enums;

namespace CMS.Unit.Connection.Models.Dtos.Commons;

/// <summary>
/// 提供给图表组件的节点DTO
/// </summary>
public class TreeNode
{
	public string Id { get; set; }

	public string ParentId { get; set; }

	public string? Name { get; set; }

	/// <summary>
	/// Unknow = 0, 文件夹 = 1, 归档表 = 2, 聚合表 = 3
	/// </summary>
	public NodeType NodeType { get; set; }

	public TreeNode[] Children { get; set; }

	public int Sort { get; set; }

	public bool Enable { get; set; }
}
