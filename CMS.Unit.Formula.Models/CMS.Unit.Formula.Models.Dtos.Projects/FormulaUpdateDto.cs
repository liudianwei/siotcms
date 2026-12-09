using System;
using CMS.Framework.Models.Interfaces;

namespace CMS.Unit.Formula.Models.Dtos.Projects;

/// <summary>
/// 配方创建
/// </summary>
public class FormulaUpdateDto : IPrimaryKey<string>, IUpdaterId<string>, IUpdateTime
{
	/// <summary>
	/// Id
	/// </summary>
	public string Id { get; set; } = Guid.NewGuid().ToString();

	/// <summary>
	/// 配方集Id
	/// </summary>
	public string FormulaSetId { get; set; } = string.Empty;

	/// <summary>
	/// 配方成分Id
	/// </summary>
	public string FormulaIngredientId { get; set; } = string.Empty;

	/// <summary>
	/// 更新人id
	/// </summary>
	public string UpdaterId { get; set; } = string.Empty;

	/// <summary>
	/// 更新时间
	/// </summary>
	public DateTime UpdateTime { get; set; } = DateTime.Now;
}
