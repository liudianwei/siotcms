using System;

namespace CMS.RuntimeDb.Models.Entities;

/// <summary>
/// 组织架构角色关联
/// </summary>
public class OrganizationRole
{
	/// <summary>
	/// 组织架构Id
	/// </summary>
	public Guid OrganizationId { get; set; }

	/// <summary>
	/// 角色ID
	/// </summary>
	public Guid RoleId { get; set; }

	/// <summary>
	/// 排序号
	/// </summary>
	public int Sort { get; set; }
}
