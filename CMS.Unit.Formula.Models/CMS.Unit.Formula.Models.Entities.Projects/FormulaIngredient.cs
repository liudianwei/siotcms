using System;
using System.ComponentModel.DataAnnotations;
using CMS.Framework.Models.Interfaces;

namespace CMS.Unit.Formula.Models.Entities.Projects;

/// <summary>
/// 配方成分
/// </summary>
public class FormulaIngredient : IPrimaryKey<string>, IUpdaterId<string>, IUpdateTime
{
	/// <summary>
	/// Id
	/// </summary>
	[Key]
	public string Id { get; set; } = Guid.NewGuid().ToString();

	/// <summary>
	/// 配方集Id
	/// </summary>
	public string FormulaSetId { get; set; } = string.Empty;

	/// <summary>
	/// 名称
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// 变量
	/// </summary>
	public string VariableName { get; set; } = string.Empty;

	/// <summary>
	/// 最大值
	/// </summary>
	public string MaxValue { get; set; } = string.Empty;

	/// <summary>
	/// 最小值
	/// </summary>
	public string MinValue { get; set; } = string.Empty;

	/// <summary>
	/// 描述
	/// </summary>
	public string Remark { get; set; } = string.Empty;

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
