namespace CMS.Plugin.DataConfig.Models;

/// <summary>
/// 归档表字段Excel导入导出DTO
/// </summary>
public class FilingTableFieldExcelDto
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
	/// 关联变量
	/// </summary>
	public string? AssociatedVariable { get; set; }

	/// <summary>
	/// 计算公式
	/// </summary>
	public string? Formula { get; set; }
}
