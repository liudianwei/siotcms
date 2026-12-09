using System.Collections.Generic;

namespace CMS.Unit.Formula.Models.Dtos.Projects;

/// <summary>
/// 配方保存
/// </summary>
public class FormulaSaveDto
{
	/// <summary>
	/// 配方集Id
	/// </summary>
	public string FormulaSetId { get; set; } = string.Empty;

	/// <summary>
	/// 配方信息列表
	/// </summary>
	public List<FormulaInfoDto> FormulaInfos { get; set; } = new List<FormulaInfoDto>();
}
