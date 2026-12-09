namespace CMS.Unit.Formula.Models.Dtos.Projects;

/// <summary>
/// 配方集更新
/// </summary>
public class FormulaSetUpdateDto
{
	/// <summary>
	/// 主键ID
	/// </summary>
	public string? Id { get; set; }

	/// <summary>
	/// 名称
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// 描述
	/// </summary>
	public string Remark { get; set; } = string.Empty;
}
