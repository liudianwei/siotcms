using System;
using System.ComponentModel.DataAnnotations;
using CMS.RuntimeDb.Models.Enums;

namespace CMS.RuntimeDb.Models.Entities;

/// <summary>
/// 组织架构权限
/// </summary>
public class OrganizationClaim
{
	/// <summary>
	/// 主键
	/// </summary>
	[Key]
	public Guid Id { get; set; }

	/// <summary>
	/// 组织架构Id
	/// </summary>
	public Guid OrganizationId { get; set; }

	/// <summary>
	/// 权限类型
	/// </summary>
	[StringLength(191)]
	public string ClaimType { get; set; }

	/// <summary>
	/// 权限值
	/// </summary>
	public string ClaimValue { get; set; }

	/// <summary>
	/// 授权类型
	/// </summary>
	public RoleClaimType Type { get; set; }
}
