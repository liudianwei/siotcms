using System;
using System.ComponentModel.DataAnnotations;
using CMS.RuntimeDb.Models.Enums;

namespace CMS.RuntimeDb.Models.Entities;

public sealed class CMSUserClaimDefinition : RuntimeEntityBase
{
	/// <summary>
	/// 主键
	/// </summary>
	[Key]
	public Guid Id { get; set; }

	/// <summary>
	/// 字段名
	/// </summary>
	[StringLength(191)]
	public string Name { get; set; }

	/// <summary>
	/// 字段类型
	/// </summary>
	public UserClaimType Type { get; set; }

	/// <summary>
	/// Options类型的选项
	/// </summary>
	[StringLength(65535)]
	public string OptionsValue { get; set; }

	/// <summary>
	/// 提示
	/// </summary>
	[StringLength(255)]
	public string Tips { get; set; }

	/// <summary>
	/// 排序
	/// </summary>
	public int Sort { get; set; }
}
