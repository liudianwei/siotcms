using System.Collections.Generic;

namespace CMS.Unit.Formula.Models.Dtos.Runtimes;

/// <summary>
/// 运行时配方保存
/// </summary>
public class RuntimeFormulaIngredientSaveDto
{
	/// <summary>
	/// 配方Id
	/// </summary>
	public long Id { get; set; }

	/// <summary>
	/// 配方集id
	/// </summary>
	public string FormulaSetId { get; set; } = string.Empty;

	/// <summary>
	/// 配方成分信息
	/// </summary>
	public List<RuntimeFormulaIngredientInfoDto> FormulaIngredientInfos { get; set; } = new List<RuntimeFormulaIngredientInfoDto>();
}
