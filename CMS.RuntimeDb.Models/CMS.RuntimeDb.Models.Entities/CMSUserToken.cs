using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace CMS.RuntimeDb.Models.Entities;

/// <summary>
/// 用户token表
/// </summary>
public sealed class CMSUserToken : IdentityUserToken<Guid>
{
	/// <summary>
	/// 登录提供者
	/// </summary>
	public override string? LoginProvider
	{
		get
		{
			return base.LoginProvider;
		}
		set
		{
			base.LoginProvider = value;
		}
	}

	/// <summary>
	/// 用户id
	/// </summary>
	[Key]
	public override Guid UserId { get; set; }

	/// <summary>
	/// token名字
	/// </summary>
	public override string? Name
	{
		get
		{
			return base.Name;
		}
		set
		{
			base.Name = value;
		}
	}

	/// <summary>
	/// token值
	/// </summary>
	public override string? Value
	{
		get
		{
			return base.Value;
		}
		set
		{
			base.Value = value;
		}
	}
}
