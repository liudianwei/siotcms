namespace CMS.Unit.Formula.Models.Entities;

/// <summary>
/// 配方动态字段模型
/// </summary>
public class FormulaDynamicFieldModel
{
	/// <summary>
	/// 键：配方的id
	/// </summary>
	public string Key { get; set; } = string.Empty;

	/// <summary>
	/// 值
	/// </summary>
	public string Value { get; set; } = string.Empty;
}
