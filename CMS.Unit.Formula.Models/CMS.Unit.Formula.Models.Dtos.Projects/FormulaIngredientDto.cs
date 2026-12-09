namespace CMS.Unit.Formula.Models.Dtos.Projects;

/// <summary>
/// 配方成分
/// </summary>
public class FormulaIngredientDto
{
	/// <summary>
	/// 配方成分Id:如果是新添加的配方请传空或者null
	/// </summary>
	public string? FormulaIngredientId { get; set; }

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
}
