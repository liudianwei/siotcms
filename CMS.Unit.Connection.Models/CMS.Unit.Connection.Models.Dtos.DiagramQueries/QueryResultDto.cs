using System.Collections.Generic;

namespace CMS.Unit.Connection.Models.Dtos.DiagramQueries;

/// <summary>
/// 查询结果
/// </summary>
public class QueryResultDto
{
	/// <summary>
	/// 总数
	/// </summary>
	public long? Total;

	/// <summary>
	/// 字段信息
	/// </summary>
	public IEnumerable<MappingDto> Mappings { get; set; }

	/// <summary>
	/// 查询结果集
	/// </summary>
	public IDictionary<string, object?> Values { get; set; }
}
