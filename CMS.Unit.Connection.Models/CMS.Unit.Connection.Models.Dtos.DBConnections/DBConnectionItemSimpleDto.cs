namespace CMS.Unit.Connection.Models.Dtos.DBConnections;

/// <summary>
/// 数据库连接项目简单信息/数据表/数据查询
/// </summary>
public class DBConnectionItemSimpleDto
{
	/// <summary>
	/// id
	/// </summary>
	public long Id { get; set; }

	/// <summary>
	/// 所属数据库连接项ID
	/// </summary>
	public long ConnectionItemId { get; set; }

	/// <summary>
	/// 名称
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// 项目类型
	/// </summary>
	public DBConnectionItemType ItemType { get; set; }
}
