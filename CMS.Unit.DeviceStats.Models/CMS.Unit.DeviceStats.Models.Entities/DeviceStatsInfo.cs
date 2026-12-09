using System;
using CMS.Framework.Models.Interfaces;

namespace CMS.Unit.DeviceStats.Models.Entities;

/// <summary>
/// 设备统计配置信息
/// </summary>
public class DeviceStatsInfo : IPrimaryKey<Guid>, ICreationTime, IUpdateTime, ISortOrder
{
	/// <summary>
	/// 主键ID
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 设备名称
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 产量表达式
	/// </summary>
	public string? Output { get; set; }

	/// <summary>
	/// 不良数表达式
	/// </summary>
	public string? Defect { get; set; }

	/// <summary>
	/// 理论节拍时间表达式
	/// </summary>
	public string? CycleTime { get; set; }

	/// <summary>
	/// 计划运行时间表达式
	/// </summary>
	public string? PlanRunningTime { get; set; }

	/// <summary>
	/// 计划产量表达式
	/// </summary>
	public string? PlanOutput { get; set; }

	/// <summary>
	/// 时间利用率变量
	/// </summary>
	public string? TimeUtilization { get; set; }

	/// <summary>
	/// 性能利用率变量
	/// </summary>
	public string? PerformanceUtilization { get; set; }

	/// <summary>
	/// 合格率变量
	/// </summary>
	public string? PassRate { get; set; }

	/// <summary>
	/// OEE变量
	/// </summary>
	public string? Oee { get; set; }

	/// <summary>
	/// 达成率变量
	/// </summary>
	public string? AchievingRate { get; set; }

	/// <summary>
	/// 分类字段JSON
	/// </summary>
	public string? TypeItems { get; set; }

	/// <summary>
	/// 状态表达式JSON
	///
	/// 二进制状态表达式的JSON中的Key为状态名称，示例如下：
	/// {
	///     "停机": "TJ1",
	///     "运行": "YX1",
	///     "报警": "BJ1"
	/// }
	///
	/// 整形状态表达式的JSON中只有一个键值对，Key为固定值key，示例如下：
	/// {
	///     "key": "State1"
	/// }
	/// </summary>
	public string? States { get; set; }

	/// <summary>
	/// 状态时长变量JSON
	/// JSON中的Key为状态名称，示例如下：
	/// {
	///     "停机": "TJSC1",
	///     "运行": "YXSC1",
	///     "报警": "BJSC1"
	/// }
	/// </summary>
	public string? StatePeriods { get; set; }

	/// <summary>
	/// 状态类别表达式
	/// </summary>
	public string? StateType { get; set; }

	/// <summary>
	/// 状态原因表达式
	/// </summary>
	public string? StateReason { get; set; }

	/// <summary>
	/// 创建时间
	/// </summary>
	public DateTime CreationTime { get; set; }

	/// <summary>
	/// 更新时间
	/// </summary>
	public DateTime UpdateTime { get; set; }

	/// <summary>
	/// 排序号，小的在前
	/// </summary>
	public int SortOrder { get; set; }
}
