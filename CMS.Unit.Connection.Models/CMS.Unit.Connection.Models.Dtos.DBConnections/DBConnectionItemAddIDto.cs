using System.Collections.Generic;

namespace CMS.Unit.Connection.Models.Dtos.DBConnections;

/// <summary>
/// 数据库连接项目添加
/// </summary>
public class DBConnectionItemAddIDto
{
	/// <summary>
	/// 互联项的id
	/// </summary>
	public long ConnectionItemId { get; set; }

	/// <summary>
	/// 项目类型
	/// </summary>
	public DBConnectionItemType ItemType { get; set; }

	/// <summary>
	/// 项目名称：项目类型为数据查询时传递该参数
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// 表名称集合：项目类型为数据表时传递该参数，其他不传
	/// </summary>
	public List<string> TableNames { get; set; } = new List<string>();

	/// <summary>
	/// 查询的sql语句：项目类型为数据查询时传递该参数，其他不传
	/// </summary>
	public string QuerySql { get; set; } = string.Empty;
}
