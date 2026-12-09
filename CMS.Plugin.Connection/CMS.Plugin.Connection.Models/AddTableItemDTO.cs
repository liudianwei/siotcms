namespace CMS.Plugin.Connection.Models;

public class AddTableItemDTO
{
	/// <summary>
	/// 命名
	/// </summary>
	public string? Name { get; set; }

	/// <summary>
	/// true = 基础, false = 高级
	/// </summary>
	public bool IsBasic { get; set; }

	/// <summary>
	/// 数据库表名
	/// </summary>
	public string? DatabaseTableName { get; set; }

	/// <summary>
	/// 查询sql语句
	/// </summary>
	public string? QuerySql { get; set; }
}
