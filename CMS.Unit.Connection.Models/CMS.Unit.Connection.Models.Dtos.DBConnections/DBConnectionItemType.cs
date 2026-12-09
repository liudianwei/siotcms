namespace CMS.Unit.Connection.Models.Dtos.DBConnections;

/// <summary>
/// 项目类型:0-用于查询全部,1-数据表,2-数据查询
/// </summary>
public enum DBConnectionItemType
{
	/// <summary>
	/// 无效，可以用于查询全部
	/// </summary>
	None,
	/// <summary>
	/// 数据表
	/// </summary>
	DataTable,
	/// <summary>
	/// 数据查询
	/// </summary>
	DataQuery
}
