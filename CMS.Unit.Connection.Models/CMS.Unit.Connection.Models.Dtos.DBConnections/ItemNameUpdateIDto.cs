namespace CMS.Unit.Connection.Models.Dtos.DBConnections;

/// <summary>
/// 项目更新：此处的项目代表数据库连接 类型互联项的子项目
/// </summary>
public class ItemNameUpdateIDto
{
	/// <summary>
	/// 项目id
	/// </summary>
	public long ItemId { get; set; }

	/// <summary>
	/// 项目名称
	/// </summary>
	public string ItemName { get; set; } = string.Empty;
}
