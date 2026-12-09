namespace CMS.Plugin.DataConfig.Models;

/// <summary>
/// 聚合表字段Excel导入导出DTO
/// </summary>
public class AggregateTableFieldExcelDto
{
	/// <summary>
	/// 字段名称
	/// </summary>
	public string? FieldName { get; set; }

	/// <summary>
	/// 字段类型
	/// Unknow = 0, 数值 = 1, 文本 = 2, 日期 = 3
	/// </summary>
	public string? FieldType { get; set; }

	/// <summary>
	/// 长度
	/// </summary>
	public string? Length { get; set; }

	/// <summary>
	/// 关联字段名称
	/// </summary>
	public string? RelativeFieldName { get; set; }

	/// <summary>
	/// 分组/汇总
	/// </summary>
	public string? GroupType { get; set; }

	/// <summary>
	/// 处理方式
	/// </summary>
	public string? HandleType { get; set; }

	/// <summary>
	/// 计算公式
	/// </summary>
	public string? Formula { get; set; }
}
