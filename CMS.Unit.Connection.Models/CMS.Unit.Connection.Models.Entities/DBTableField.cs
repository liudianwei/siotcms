namespace CMS.Unit.Connection.Models.Entities;

/// <summary>
/// 表字段
/// </summary>
public class DBTableField
{
	/// <summary>
	/// 字段名称
	/// </summary>
	public string FieldName { get; set; } = string.Empty;

	/// <summary>
	/// 字段类型
	/// </summary>
	public string FieldType { get; set; } = string.Empty;

	/// <summary>
	/// 字段别名
	/// </summary>
	public string Alias { get; set; } = string.Empty;

	/// <summary>
	/// 是否为主键
	/// </summary>
	public bool IsPrimaryKey { get; set; }

	/// <summary>
	/// 排序序号
	/// </summary>
	public int Sort { get; set; }
}
