namespace CMS.Plugin.DataConfig.Models;

/// <summary>
/// 基础表字段Excel导入导出DTO
/// </summary>
public class BusinessTableFieldExcelDto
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
	/// 是否唯一
	/// </summary>
	public string? IsIndex { get; set; }

	/// <summary>
	/// 是否可空
	/// </summary>
	public string? Nullable { get; set; }

	/// <summary>
	/// 默认值
	/// </summary>
	public string? DefaultValue { get; set; }

	/// <summary>
	/// 备注
	/// </summary>
	public string? Remark { get; set; }
}
