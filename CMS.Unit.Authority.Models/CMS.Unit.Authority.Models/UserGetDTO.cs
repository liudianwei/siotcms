using System;
using System.Collections.Generic;
using CMS.Framework.Models.ObjectExtending;

namespace CMS.Unit.Authority.Models;

/// <summary>
/// 用户（获取）
/// </summary>
public class UserGetDTO : IHasCMSExtraProperties
{
	/// <summary>
	/// id
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 用户名
	/// </summary>
	public string UserName { get; set; }

	/// <summary>
	/// 姓名
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 关联的角色id集合，未关联时为空集合
	/// </summary>
	public List<Guid> RoleIds { get; set; }

	/// <summary>
	/// 关联的角色全名称，未关联时为空字符串
	/// </summary>
	public string RolesDisplay { get; set; }

	/// <summary>
	/// 关联的组织架构id，未关联时为空id：00000000-0000-0000-0000-000000000000
	/// </summary>
	public Guid OrganizationId { get; set; }

	/// <summary>
	/// 关联的组织架构名称id全路径，为关联时为空字符串
	/// </summary>
	public string OrganizationDisplayName { get; set; }

	/// <summary>
	/// 是否锁定
	/// </summary>
	public bool Locked { get; set; }

	/// <summary>
	/// 扩展属性.
	/// </summary>
	public CMSExtraPropertyDictionary? ExtraProperties { get; set; }

	/// <summary>
	/// 手机号
	/// </summary>
	public string? PhoneNumber { get; set; }

	/// <summary>
	/// 邮箱
	/// </summary>
	public string? Email { get; set; }

	/// <summary>
	/// 卡号
	/// </summary>
	public string? CardNumber { get; set; }
}
