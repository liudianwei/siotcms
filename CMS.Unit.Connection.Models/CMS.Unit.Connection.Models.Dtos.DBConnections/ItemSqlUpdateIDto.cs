namespace CMS.Unit.Connection.Models.Dtos.DBConnections;

/// <summary>
/// 更新数据查询SQL的DTO
/// </summary>
public class ItemSqlUpdateIDto
{
	/// <summary>
	/// 项目id
	/// </summary>
	public long ItemId { get; set; }

	/// <summary>
	/// 查询SQL
	/// </summary>
	public string QuerySql { get; set; } = string.Empty;
}
