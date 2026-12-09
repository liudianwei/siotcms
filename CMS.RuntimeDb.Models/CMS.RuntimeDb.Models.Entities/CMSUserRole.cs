using System;
using Microsoft.AspNetCore.Identity;

namespace CMS.RuntimeDb.Models.Entities;

/// <summary>
/// 用户角色，一个用户有多个角色
/// </summary>
public sealed class CMSUserRole : IdentityUserRole<Guid>
{
	/// <summary>
	/// 角色id
	/// </summary>
	public override Guid RoleId
	{
		get
		{
			return base.RoleId;
		}
		set
		{
			base.RoleId = value;
		}
	}

	/// <summary>
	/// 用户id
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
