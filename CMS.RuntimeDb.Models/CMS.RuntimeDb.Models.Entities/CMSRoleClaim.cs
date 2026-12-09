using System;
using System.ComponentModel.DataAnnotations;
using CMS.RuntimeDb.Models.Enums;
using Microsoft.AspNetCore.Identity;

namespace CMS.RuntimeDb.Models.Entities;

/// <summary>
/// 角色权限
/// </summary>
public sealed class CMSRoleClaim : IdentityRoleClaim<Guid>
{
	/// <summary>
	/// 权限类型
	/// </summary>
	[StringLength(191)]
	public override string ClaimType { get; set; }

	/// <summary>
	/// 权限值
	/// </summary>
	public override string ClaimValue { get; set; }

	/// <summary>
	/// 授权类型
	/// </summary>
	public RoleClaimType Type { get; set; }
}
