using System;

namespace CMS.Unit.Authority.Models;

/// <summary>
/// 角色
/// </summary>
public class RoleGetDTO : RoleUpdateDTO
{
	/// <summary>
	/// id
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 排序号
	/// </summary>
	public int Sort { get; set; }

	/// <summary>
	/// 所属组织机构名称
	/// </summary>
	public string? OrganizationName { get; set; }
}
