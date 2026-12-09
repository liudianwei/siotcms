namespace CMS.Unit.Connection.Models.Enums;

/// <summary>
/// 数据库操作方式
/// </summary>
public enum DBOperatMode
{
	/// <summary>
	///
	/// </summary>
	None,
	/// <summary>
	/// 动态实体
	/// </summary>
	DynamicEntity,
	/// <summary>
	/// 表sql
	/// </summary>
	TableSql,
	/// <summary>
	/// 视图sql
	/// </summary>
	ViewSql
}
