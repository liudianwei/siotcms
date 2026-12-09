using CMS.Unit.DataConfig.Models;

namespace CMS.Plugin.DataConfig.Models;

public class AggregateTableFieldsDTO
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
	/// 关联字段Id
	/// </summary>
	public string? FilingTableFieldId { get; set; }

	/// <summary>
	/// 计算公式
	/// </summary>
	public string? Formula { get; set; }

	/// <summary>
	/// 分组方式
	/// Unknow = 0, 分组 = 1, 汇总 = 2
	/// </summary>
	public int GroupType { get; set; }

	/// <summary>
	/// 处理方式
	/// Unknow = 0, 按年 = 1, 按季 = 2, 按月 = 3, 按周 = 4, 按日 = 5, 按时 = 6, 按分 = 7, 按秒 = 8, 相同值为一组 = 9, 自定义分组 = 10, 区间自动分组 = 11, 区间自定义分组 = 12,
	/// 去重计数 = 13, 记录个数 = 14, 最早时间 = 15, 最晚时间 = 16, 字符串拼接 = 17, 求和 = 18, 求平均 = 19, 最大值 = 20, 最小值 = 21, 第一个值 = 15, 最后一个值 = 16
	/// </summary>
	public int HandleType { get; set; }

	/// <summary>
	/// 字段类型
	/// Unknow = 0, 数值 = 1, 文本 = 2, 日期 = 3
	/// </summary>
	public int FieldType { get; set; }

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
