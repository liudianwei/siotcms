using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace CMS.RuntimeDb.Models.Entities;

/// <summary>
/// 用户字段值
/// </summary>
public sealed class CMSUserClaim : IdentityUserClaim<Guid>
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
	/// 主键
	/// </summary>
	public override int Id
	{
		get
		{
			return base.Id;
		}
		set
		{
			base.Id = value;
		}
	}

	/// <summary>
	/// 对应的用户id
	/// </summary>
	public override Guid UserId
	{
		get
		{
			return base.UserId;
		}
		set
		{
			base.UserId = value;
		}
	}
}
