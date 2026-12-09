using System;

namespace CMS.Unit.MultipleLanguage.Models;

/// <summary>
/// 分组
/// </summary>
public class Group
{
	/// <summary>
	/// 主键
	/// </summary>
	public long Id { get; set; }

	/// <summary>
	/// 命名
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 父节点id
	/// </summary>
	public long ParentId { get; set; }

	/// <summary>
	/// 深度
	/// </summary>
	public int Level { get; set; }

	/// <summary>
	/// 排序
	/// </summary>
	public int Sort { get; set; }

	/// <summary>
	/// 创建时间
	/// </summary>
	public DateTime CreateDateTime { get; set; }
}
