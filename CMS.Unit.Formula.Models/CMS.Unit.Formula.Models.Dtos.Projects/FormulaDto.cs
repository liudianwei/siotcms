using System.Collections.Generic;
using CMS.Unit.Formula.Models.Entities;

namespace CMS.Unit.Formula.Models.Dtos.Projects;

/// <summary>
/// 配方dto
/// </summary>
public class FormulaDto
{
	/// <summary>
	/// 配方集Id
	/// </summary>
	public string FormulaSetId { get; set; } = string.Empty;

	/// <summary>
	/// 表头动态字段：该属性的元素可以通过位置索引或者键与表头动态字段的键形成映射
	/// </summary>
	public List<FormulaDynamicFieldModel> DynamicFields { get; set; } = new List<FormulaDynamicFieldModel>();

	/// <summary>
	/// 配方信息数据列表
	/// </summary>
	public List<FormulaInfoDto> FormulaInfos { get; set; } = new List<FormulaInfoDto>();
}
