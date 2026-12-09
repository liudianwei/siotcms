using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace CMS.RuntimeDb.Models.Entities;

public sealed class CMSUserLogin : IdentityUserLogin<Guid>
{
	/// <summary>
	/// 用户id
	/// </summary>
	[Key]
	public override Guid UserId { get; set; }

	/// <summary>
	/// 提供者的键
	/// </summary>
	public override string ProviderKey
	{
		get
		{
			return base.ProviderKey;
		}
		set
		{
			base.ProviderKey = value;
		}
	}

	/// <summary>
	/// 登录提供者显示名字
	/// </summary>
	public override string ProviderDisplayName
	{
		get
		{
			return base.ProviderDisplayName;
		}
		set
		{
			base.ProviderDisplayName = value;
		}
	}

	/// <summary>
	/// 登录提供者
	/// </summary>
	public override string LoginProvider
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
}
