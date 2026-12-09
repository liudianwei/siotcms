using System;

namespace CMS.Unit.Authority.Models;

/// <summary>
/// 角色
/// </summary>
public class RoleUpdateDTO
{
	/// <summary>
	/// 名称
	/// </summary>
	public string? Name { get; set; }

	/// <summary>
	/// 组织机构Id
	/// </summary>
	public Guid? OrganizationId { get; set; }

	/// <summary>
	/// 备注
	/// </summary>
	public string? Remark { get; set; }
}
