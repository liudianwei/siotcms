using CMS.Unit.Connection.Models.Enums;

namespace CMS.Unit.Connection.Models.Dtos.Commons;

/// <summary>
/// 适配图表组件所用的字段DTO
/// </summary>
public class DataTableFieldDto
{
	/// <summary>
	/// 主键
	/// </summary>
	public string? Id { get; set; }

	/// <summary>
	/// 表id
	/// </summary>
	public string FilingTableId { get; set; }

	/// <summary>
	/// 字段名称
	/// </summary>
	public string FieldName { get; set; }

	/// <summary>
	/// 字段类型
	/// </summary>
	public FieldType FieldType { get; set; }

	/// <summary>
	/// 关联变量
	/// </summary>
	public string AssociatedVariable { get; set; } = string.Empty;

	/// <summary>
	/// 计算公式
	/// </summary>
	public string Formula { get; set; } = string.Empty;

	/// <summary>
	/// 排序
	/// </summary>
	public int Sort { get; set; }

	/// <summary>
	/// 长度
	/// </summary>
	public int? Length { get; set; }

	/// <summary>
	/// 是否索引
	/// </summary>
	public bool IsIndex { get; set; }

	/// <summary>
	/// 索引排序: 0=Asc,1=Desc
	/// </summary>
	public int Order { get; set; }

	/// <summary>
	/// 是否可以为空
	/// </summary>
	public bool Nullable { get; set; }

	/// <summary>
	/// 默认值
	/// </summary>
	public string? DefaultValue { get; set; }

	/// <summary>
	/// 备注
	/// </summary>
	public string? Remark { get; set; }
}
