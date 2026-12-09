using CMS.Unit.DataConfig.Models;

namespace CMS.Plugin.DataConfig.Models;

public class FilingTableFieldsDTO
{
	/// <summary>
	/// 主键, 没有的话给空字符串
	/// </summary>
	public string? Id { get; set; }

	/// <summary>
	/// 字段名称
	/// </summary>
	public string? FieldName { get; set; }

	/// <summary>
	/// 字段类型
	/// Unknow = 0, 数值 = 1, 文本 = 2, 日期 = 3
	/// </summary>
	public int FieldType { get; set; }

	/// <summary>
	/// 关联变量
	/// </summary>
	public string? AssociatedVariable { get; set; }

	/// <summary>
	/// 计算公式
	/// </summary>
	public string? Formula { get; set; }

	/// <summary>
	/// 长度
	/// </summary>
	public int? Length { get; set; }

	/// <summary>
	/// 唯一性
	/// </summary>
	public bool? IsIndex { get; set; }

	/// <summary>
	/// 是否可空
	/// </summary>
	public bool? Nullable { get; set; }

	/// <summary>
	/// 默认值
	/// </summary>
	public string? DefaultValue { get; set; }

	/// <summary>
	/// 说明
	/// </summary>
	public string? Remark { get; set; }

	/// <summary>
	/// 索引排序
	/// </summary>
	public FieldOrder? Order { get; set; }
}
