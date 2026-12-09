using System;
using System.Collections.Generic;

namespace CMS.Unit.Authority.Models;

/// <summary>
/// 组织架构（获取）
/// </summary>
public class OrganizationGetDTO
{
	/// <summary>
	/// id
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 上级部门id
	/// </summary>
	public Guid ParentId { get; set; }

	/// <summary>
	/// 名称
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 显示的全路径名称
	/// </summary>
	public string DisplayName { get; set; }

	/// <summary>
	/// 备注
	/// </summary>
	public string Description { get; set; }

	/// <summary>
	/// 关联的角色id，未关联时为空id：00000000-0000-0000-0000-000000000000
	/// </summary>
	public Guid RoleId { get; set; }

	/// <summary>
	/// 角色显示的名称
	/// </summary>
	public string RolesDisplayName { get; set; }

	/// <summary>
	/// 子组织架构节点
	/// </summary>
	public List<OrganizationGetDTO> Children { get; set; }
}
