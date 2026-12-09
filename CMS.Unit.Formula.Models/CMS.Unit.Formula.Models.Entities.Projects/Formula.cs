using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using CMS.Framework.Models.Interfaces;

namespace CMS.Unit.Formula.Models.Entities.Projects;

/// <summary>
/// 配方
/// </summary>
public class Formula : IPrimaryKey<string>, IUpdaterId<string>, IUpdateTime
{
	/// <summary>
	/// 配方动态字段
	/// </summary>
	public List<FormulaDynamicFieldModel>? DynamicFields = new List<FormulaDynamicFieldModel>();

	/// <summary>
	/// Id
	/// </summary>
	[Key]
	public string Id { get; set; } = Guid.NewGuid().ToString();

	/// <summary>
	/// 名称
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// 配方集Id
	/// </summary>
	public string FormulaSetId { get; set; } = string.Empty;

	/// <summary>
	/// 排序编号
	/// </summary>
	public int Sort { get; set; }

	/// <summary>
	/// 更新人id
	/// </summary>
	public string UpdaterId { get; set; } = string.Empty;

	/// <summary>
	/// 更新时间
	/// </summary>
	public DateTime UpdateTime { get; set; } = DateTime.Now;
}
