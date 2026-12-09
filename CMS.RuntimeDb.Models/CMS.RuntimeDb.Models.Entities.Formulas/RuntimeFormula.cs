using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS.RuntimeDb.Models.Entities.Formulas;

/// <summary>
/// 运行时配方实体
/// </summary>
[Table("formula")]
public class RuntimeFormula
{
	/// <summary>
	/// Id
	/// </summary>
	[Key]
	public long Id { get; set; }

	/// <summary>
	/// 名称
	/// </summary>
	[StringLength(255)]
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// 配方集Id
	/// </summary>
	[StringLength(255)]
	public string FormulaSetId { get; set; } = string.Empty;

	/// <summary>
	/// 配方动态字段
	/// </summary>
	public string DynamicFields { get; set; }

	/// <summary>
	/// 更新人id
	/// </summary>
	[StringLength(255)]
	public string UpdaterId { get; set; } = string.Empty;

	/// <summary>
	/// 更新时间
	/// </summary>
	public DateTime UpdateTime { get; set; } = DateTime.Now;
}
