using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS.RuntimeDb.Models.Entities.Formulas;

/// <summary>
/// 配方应用记录
/// </summary>
[Table("formula_apply_record")]
public class RuntimeFormulaApplyRecord
{
	/// <summary>
	/// Id
	/// </summary>
	[Key]
	public long Id { get; set; }

	/// <summary>
	/// 配方id
	/// </summary>
	public long FormulaId { get; set; }

	/// <summary>
	/// 配方名称
	/// </summary>
	public string FormulaName { get; set; } = string.Empty;
}
