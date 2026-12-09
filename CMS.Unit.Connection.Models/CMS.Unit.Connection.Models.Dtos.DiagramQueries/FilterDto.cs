using System.Collections.Generic;
using CMS.Unit.Connection.Models.Enums;
using CMS.Unit.Connection.Models.Enums.DiagramQueries;

namespace CMS.Unit.Connection.Models.Dtos.DiagramQueries;

/// <summary>
/// 筛选条件DTO
/// </summary>
public class FilterDto
{
	/// <summary>
	/// 过滤类型
	/// </summary>
	public OperatorType Control { get; set; }

	/// <summary>
	/// 合并类型
	/// </summary>
	public CombineType Combine { get; set; }

	/// <summary>
	/// 具体值
	/// </summary>
	public List<object?> Values { get; set; } = new List<object>();

	/// <summary>
	/// 字段名字
	/// </summary>
	public string FieldName { get; set; }
}
