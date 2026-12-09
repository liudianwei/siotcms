namespace CMS.Unit.Formula.Models.Dtos.Runtimes;

/// <summary>
/// 运行配方创建
/// </summary>
public class RuntimeFormulaCreateDto
{
	/// <summary>
	/// 名称
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// 配方集Id
	/// </summary>
	public string FormulaSetId { get; set; } = string.Empty;
}
