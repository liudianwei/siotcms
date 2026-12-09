using CMS.Unit.MultipleLanguage.Models.Enums;

namespace CMS.Plugin.MultipleLanguage.Models;

public class GroupNode
{
	public long Id { get; set; }

	public long ParentId { get; set; }

	public string? Name { get; set; }

	/// <summary>
	/// Unknow = 0, 分组 = 1, 页面 = 2
	/// </summary>
	public NodeType NodeType { get; set; }

	public GroupNode[]? Children { get; set; }

	public int Sort { get; set; }
}
