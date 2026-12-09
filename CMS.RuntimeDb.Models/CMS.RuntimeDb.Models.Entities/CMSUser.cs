using System;
using System.ComponentModel.DataAnnotations;
using CMS.Framework.Models.ObjectExtending;
using Microsoft.AspNetCore.Identity;

namespace CMS.RuntimeDb.Models.Entities;

/// <summary>
/// 用户信息
/// </summary>
public sealed class CMSUser : IdentityUser<Guid>, IHasCMSExtraProperties
{
	/// <summary>
	/// 用户名
	/// </summary>
	[StringLength(191)]
	public override string UserName { get; set; }

	/// <summary>
	/// 姓名
	/// </summary>
	[StringLength(255)]
	public string Name { get; set; }

	/// <summary>
	/// 组织架构Id，一个用户只关联一个
	/// </summary>
	public Guid OrganizationId { get; set; }

	/// <summary>
	/// 排序
	/// </summary>
	public int Sort { get; set; }

	/// <summary>
	/// 更新时间
	/// </summary>
	public DateTime UpdateTime { get; set; }

	/// <summary>
	/// 密码更新时间，用于处理密码过期，创建用户或者修改密码时更新
	/// </summary>
	public DateTime? PasswordUpdateTime { get; set; }

	/// <summary>
	/// 是否已经更新密码，用于处理首次登录强制修改密码
	/// </summary>
	public bool HasUpdatePassword { get; set; }

	/// <summary>
	/// 是否锁定
	/// </summary>
	public bool Locked { get; set; }

	/// <summary>
	/// 锁定时间
	/// </summary>
	public DateTime? LockTime { get; set; }

	/// <summary>
	/// 卡号.
	/// </summary>
	public string? CardNumber { get; set; }

	/// <summary>
	/// 登录失败次数
	/// </summary>
	public override int AccessFailedCount
	{
		get
		{
			return base.AccessFailedCount;
		}
		set
		{
			base.AccessFailedCount = value;
		}
	}

	/// <summary>
	/// 并发乐观锁
	/// </summary>
	public override string? ConcurrencyStamp
	{
		get
		{
			return base.ConcurrencyStamp;
		}
		set
		{
			base.ConcurrencyStamp = value;
		}
	}

	/// <summary>
	/// 邮件
	/// </summary>
	public override string? Email
	{
		get
		{
			return base.Email;
		}
		set
		{
			base.Email = value;
		}
	}

	/// <summary>
	/// 邮件确认
	/// </summary>
	public override bool EmailConfirmed
	{
		get
		{
			return base.EmailConfirmed;
		}
		set
		{
			base.EmailConfirmed = value;
		}
	}

	/// <summary>
	/// 主键
	/// </summary>
	public override Guid Id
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
	/// 双因素工厂是否启用
	/// </summary>
	public override bool TwoFactorEnabled
	{
		get
		{
			return base.TwoFactorEnabled;
		}
		set
		{
			base.TwoFactorEnabled = value;
		}
	}

	/// <summary>
	/// 乐观锁
	/// </summary>
	public override string? SecurityStamp
	{
		get
		{
			return base.SecurityStamp;
		}
		set
		{
			base.SecurityStamp = value;
		}
	}

	/// <summary>
	/// 手机是否已确认
	/// </summary>
	public override bool PhoneNumberConfirmed
	{
		get
		{
			return base.PhoneNumberConfirmed;
		}
		set
		{
			base.PhoneNumberConfirmed = value;
		}
	}

	/// <summary>
	/// 手机号
	/// </summary>
	public override string? PhoneNumber
	{
		get
		{
			return base.PhoneNumber;
		}
		set
		{
			base.PhoneNumber = value;
		}
	}

	/// <summary>
	/// 密码的hash
	/// </summary>
	public override string? PasswordHash
	{
		get
		{
			return base.PasswordHash;
		}
		set
		{
			base.PasswordHash = value;
		}
	}

	/// <summary>
	/// 用户名
	/// </summary>
	public override string? NormalizedUserName
	{
		get
		{
			return base.NormalizedUserName;
		}
		set
		{
			base.NormalizedUserName = value;
		}
	}

	/// <summary>
	/// 邮箱地址
	/// </summary>
	public override string? NormalizedEmail
	{
		get
		{
			return base.NormalizedEmail;
		}
		set
		{
			base.NormalizedEmail = value;
		}
	}

	/// <summary>
	/// 锁住用户什么时候截至
	/// </summary>
	public override DateTimeOffset? LockoutEnd
	{
		get
		{
			return base.LockoutEnd;
		}
		set
		{
			base.LockoutEnd = value;
		}
	}

	/// <summary>
	/// 是否锁定用户
	/// </summary>
	public override bool LockoutEnabled
	{
		get
		{
			return base.LockoutEnabled;
		}
		set
		{
			base.LockoutEnabled = value;
		}
	}

	/// <summary>
	/// 扩展属性.
	/// </summary>
	public CMSExtraPropertyDictionary? ExtraProperties { get; set; }
}
