using CMS.Framework.Models.Interfaces;

namespace CMS.Unit.Formula.Models.Dtos.Runtimes;

/// <summary>
/// 运行配方
/// </summary>
public class RuntimeFormulaNameDto : IPrimaryKey<long>
{
	/// <summary>
	/// Id
	/// </summary>
	public long Id { get; set; }

	/// <summary>
	/// 名称
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// 配方集Id
	/// </summary>
	public string FormulaSetId { get; set; } = string.Empty;
}
