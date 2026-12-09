using CMS.Unit.Connection.Models.Enums;

namespace CMS.Unit.Connection.Models.Dtos.DiagramQueries;

/// <summary>
/// 维度DTO
/// </summary>
public class DimensionDto
{
	/// <summary>
	/// 字段id
	/// </summary>
	public string Id { get; set; }

	/// <summary>
	/// 排序方式
	/// </summary>
	public SortType Sort { get; set; }

	/// <summary>
	/// 别名
	/// </summary>
	public string AliasName { get; set; } = string.Empty;

	/// <summary>
	/// 字段名字
	/// </summary>
	public string FieldName { get; set; } = string.Empty;

	/// <summary>
	/// 时间格式
	/// </summary>
	public string TimeFormat { get; set; } = string.Empty;

	/// <summary>
	/// 别名
	/// </summary>
	public string? ReplaceId { get; set; }
}
