using System;
using System.ComponentModel.DataAnnotations;
using CMS.Framework.Models.Interfaces;

namespace CMS.Unit.Formula.Models.Entities.Projects;

/// <summary>
/// 配方集(即产品)
/// </summary>
public class FormulaSet : IPrimaryKey<string>, IUpdaterId<string>, IUpdateTime
{
	/// <summary>
	/// 主键ID
	/// </summary>
	[Key]
	public string Id { get; set; } = Guid.NewGuid().ToString();

	/// <summary>
	/// 名称
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// 描述
	/// </summary>
	public string Remark { get; set; } = string.Empty;

	/// <summary>
	/// 更新人id
	/// </summary>
	public string UpdaterId { get; set; } = string.Empty;

	/// <summary>
	/// 更新时间
	/// </summary>
	public DateTime UpdateTime { get; set; } = DateTime.Now;

	/// <summary>
	/// 是否创建参数表
	/// </summary>
	public bool IsCreateParameterTable { get; set; }
}
