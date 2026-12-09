using System;

namespace CMS.Unit.Authority.Models;

/// <summary>
/// 组织架构（更新）
/// </summary>
public class OrganizationUpdateDTO
{
	/// <summary>
	/// 组织架构名称
	/// </summary>
	public string? Name { get; set; }

	/// <summary>
	/// 备注
	/// </summary>
	public string? Description { get; set; }

	/// <summary>
	/// 关联的角色id
	/// </summary>
	public Guid? RoleId { get; set; }

	/// <summary>
	/// 上级组织架构的id，若无上级组织架构，设空id：00000000-0000-0000-0000-000000000000
	/// </summary>
	public Guid? ParentId { get; set; }
}
