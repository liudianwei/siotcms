using System;
using System.ComponentModel.DataAnnotations;

namespace CMS.RuntimeDb.Models.Entities;

/// <summary>
/// 组织架构
/// </summary>
public sealed class Organization : RuntimeEntityBase
{
	/// <summary>
	/// 主键
	/// </summary>
	[Key]
	public Guid Id { get; set; }

	/// <summary>
	/// 名称
	/// </summary>
	[StringLength(191)]
	public string Name { get; set; }

	/// <summary>
	/// 上级部门id
	/// </summary>
	public Guid ParentId { get; set; }

	/// <summary>
	/// 关联的角色id
	/// </summary>
	[Obsolete]
	public Guid RoleId { get; set; }

	/// <summary>
	/// 描述
	/// </summary>
	[StringLength(255)]
	public string Description { get; set; }

	/// <summary>
	/// 排序
	/// </summary>
	public int Sort { get; set; }
}
