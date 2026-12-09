namespace CMS.Unit.Connection.Models.Dtos.Apis.ParameterAttributes;

/// <summary>
/// 参数属性导出导入DTO
/// </summary>
public class ParameterAttributeImportDto
{
	/// <summary>
	/// 参数名
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 表达式
	/// </summary>
	public string? Value { get; set; }
}
