using CMS.Unit.Connection.Models.Enums.DiagramQueries;

namespace CMS.Unit.Connection.Models.Dtos.DiagramQueries;

/// <summary>
/// 字段映射DTO
/// </summary>
public class MappingDto
{
	/// <summary>
	/// 字段id
	/// </summary>
	public string Id { get; set; }

	/// <summary>
	/// 字段名字
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// 别名
	/// </summary>
	public string AliasName { get; set; } = string.Empty;

	/// <summary>
	/// 字段名
	/// </summary>
	public string FieldName { get; set; } = string.Empty;

	/// <summary>
	/// 字段方法
	/// </summary>
	public AggregationMode Method { get; set; }
}
