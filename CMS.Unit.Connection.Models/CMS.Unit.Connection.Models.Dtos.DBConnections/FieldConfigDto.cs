namespace CMS.Unit.Connection.Models.Dtos.DBConnections;

public class FieldConfigDto
{
	/// <summary>
	/// 字段名称
	/// </summary>
	public string FieldName { get; set; } = string.Empty;

	/// <summary>
	/// 映射字段名称
	/// </summary>
	public string MappingFieldName { get; set; } = string.Empty;

	/// <summary>
	/// 映射字段类型
	/// </summary>
	public string MappingFieldType { get; set; } = string.Empty;

	/// <summary>
	/// 是否为主键
	/// </summary>
	public bool IsPrimaryKey { get; set; }

	/// <summary>
	/// 排序序号
	/// </summary>
	public int Sort { get; set; }
}
