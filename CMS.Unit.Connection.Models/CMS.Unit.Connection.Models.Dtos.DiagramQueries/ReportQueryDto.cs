using System.Collections.Generic;

namespace CMS.Unit.Connection.Models.Dtos.DiagramQueries;

/// <summary>
/// 展示报表的查询参数DTO
/// </summary>
public class ReportQueryDto : DiagramQueryDto
{
	/// <summary>
	/// 跳过的行数
	/// </summary>
	public int? Skip { get; set; }

	public int? SubLimit { get; set; }

	/// <summary>
	/// 数据集别名
	/// </summary>
	public string DataSetAlias { get; set; }

	/// <summary>
	/// 主数据集别名
	/// </summary>
	public string MainAlias { get; set; }

	/// <summary>
	/// 外键关系
	/// </summary>
	public List<ForeignKeyDto> ForeignKeys { get; set; }

	/// <summary>
	/// 主数据集的查询结果
	/// </summary>
	public List<Dictionary<string, object>>? MainResult { get; set; }
}
