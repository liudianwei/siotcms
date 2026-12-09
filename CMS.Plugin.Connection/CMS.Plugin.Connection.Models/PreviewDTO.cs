namespace CMS.Plugin.Connection.Models;

public class PreviewDTO
{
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

	/// <summary>
	/// 预览行数
	/// </summary>
	public int Limited { get; set; }
}
