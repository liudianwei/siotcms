using System.Collections.Generic;
using CMS.Unit.Formula.Models.Entities;

namespace CMS.Unit.Formula.Models.Dtos.Projects;

/// <summary>
/// 配方信息
/// </summary>
public class FormulaInfoDto
{
	/// <summary>
	/// 配方名称
	/// </summary>
	public string FormulaName = string.Empty;

	/// <summary>
	/// Id:如果是新添加的配方请传空或者null
	/// </summary>
	public string? FormulaId { get; set; }

	/// <summary>
	/// 排序编号
	/// </summary>
	public int Sort { get; set; }

	/// <summary>
	/// 配方动态字段：该属性的元素可以通过位置索引或者键与配方字段的键形成映射
	/// </summary>
	public List<FormulaDynamicFieldModel> DynamicFields { get; set; } = new List<FormulaDynamicFieldModel>();
}
