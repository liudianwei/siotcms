namespace CMS.Unit.Formula.Models.Dtos.Runtimes;

/// <summary>
/// 配方信息
/// </summary>
public class RuntimeFormulaIngredientInfoDto
{
	/// <summary>
	/// 配方成分id
	/// </summary>
	public string? FormulaIngredientId { get; set; }

	/// <summary>
	/// 名称
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// 变量
	/// </summary>
	public string VariableName { get; set; } = string.Empty;

	/// <summary>
	/// 配方值
	/// </summary>
	public string Value { get; set; } = string.Empty;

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
}
