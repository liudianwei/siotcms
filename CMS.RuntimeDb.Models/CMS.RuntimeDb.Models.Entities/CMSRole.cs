using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace CMS.RuntimeDb.Models.Entities;

/// <summary>
/// 角色
/// </summary>
public sealed class CMSRole : IdentityRole<Guid>
{
	/// <summary>
	/// 主键
	/// </summary>
	[Key]
	public override Guid Id { get; set; }

	/// <summary>
	/// 角色名
	/// </summary>
	[StringLength(191)]
	public override string Name { get; set; }

	/// <summary>
	/// 备注
	/// </summary>
	[StringLength(255)]
	public string Remark { get; set; }

	/// <summary>
	/// 所属组织机构Id
	/// </summary>
	public Guid? OrganizationId { get; set; }

	/// <summary>
	/// 排序
	/// </summary>
	public int Sort { get; set; }

	/// <summary>
	/// 更新时间
	/// </summary>
	public DateTime UpdateTime { get; set; }

	/// <summary>
	/// 乐观锁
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
	/// 角色名字
	/// </summary>
	public override string? NormalizedName
	{
		get
		{
			return base.NormalizedName;
		}
		set
		{
			base.NormalizedName = value;
		}
	}
}
