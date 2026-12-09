using CMS.Unit.Connection.Models.Enums;

namespace CMS.Unit.Connection.Models.Dtos.DiagramQueries;

/// <summary>
/// 排序字段DTO
/// </summary>
public class SortDto
{
	/// <summary>
	/// 字段名字
	/// </summary>
	public string FieldName { get; set; }

	/// <summary>
	/// 排序方式
	/// </summary>
	public SortType Sort { get; set; }
}
