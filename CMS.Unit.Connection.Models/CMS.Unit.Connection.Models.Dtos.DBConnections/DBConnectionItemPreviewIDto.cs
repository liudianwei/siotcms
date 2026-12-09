namespace CMS.Unit.Connection.Models.Dtos.DBConnections;

/// <summary>
/// 数据库连接项目预览
/// </summary>
public class DBConnectionItemPreviewIDto
{
	/// <summary>
	/// 互联项的id
	/// </summary>
	public long ConnectionItemId { get; set; }

	/// <summary>
	/// 数据库连接项目类型
	/// </summary>
	public DBConnectionItemType ItemType { get; set; }

	/// <summary>
	/// 数据库表名
	/// </summary>
	public string? DatabaseTableName { get; set; }

	/// <summary>
	/// 查询sql语句
	/// </summary>
	public string? QuerySql { get; set; }

	/// <summary>
	/// 预览行数
	/// </summary>
	public int Limited { get; set; }
}
