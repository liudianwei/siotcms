using System;
using System.Collections.Generic;
using CMS.Framework.Models.ObjectExtending;

namespace CMS.Unit.Authority.Models;

/// <summary>
/// 用户（修改）
/// </summary>
public class UserUpdateDTO : IHasCMSExtraProperties
{
	/// <summary>
	/// 用户名
	/// </summary>
	public string? UserName { get; set; }

	/// <summary>
	/// 姓名
	/// </summary>
	public string? Name { get; set; }

	/// <summary>
	/// 关联的角色id集合，未关联时可设为null或空集合
	/// </summary>
	public List<Guid>? RoleIds { get; set; }

	/// <summary>
	/// 关联的组织架构id，未关联时可设为null或空id：00000000-0000-0000-0000-000000000000
	/// </summary>
	public Guid? OrganizationId { get; set; }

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
