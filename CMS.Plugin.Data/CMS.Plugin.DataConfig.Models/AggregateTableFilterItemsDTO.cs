namespace CMS.Plugin.DataConfig.Models;

public class AggregateTableFilterItemsDTO
{
	/// <summary>
	/// 筛选字段Id
	/// </summary>
	public string? AggregateTableFieldId { get; set; }

	/// <summary>
	/// 条件
	/// Unknow = 0, Equal = 1, NotEqual = 2, LessThan = 3, LessThanOrEqual = 4, MoreThan = 5, MoreThanOrEqual = 6, 包含 = 7, 不包含 = 8, 为空 = 9, 不为空 = 10, 昨天 = 11,
	/// 今天 = 12, 近3天内 = 13, 上周 = 14, 本周 = 15, 上月 = 16, 本月 = 17, 自定义 = 18
	/// </summary>
	public int ConditionType { get; set; }

	/// <summary>
	/// 内容
	/// </summary>
	public string? Content { get; set; }

	/// <summary>
	/// 自定义(值)
	/// </summary>
	public int CustomValue { get; set; }

	/// <summary>
	/// 自定义(单位)
	/// Unknow = 0, 秒 = 1, 分 = 2, 时 = 3, 日 = 4, 月 = 5, 年 = 6
	/// </summary>
	public int CustomUnit { get; set; }

	/// <summary>
	/// 字段类型
	/// Unknow = 0, 数值 = 1, 文本 = 2, 日期 = 3
	/// </summary>
	public int FieldType { get; set; }
}
