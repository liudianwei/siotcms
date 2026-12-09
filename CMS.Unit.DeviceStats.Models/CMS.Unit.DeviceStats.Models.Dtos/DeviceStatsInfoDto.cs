using System;
using System.Collections.Generic;

namespace CMS.Unit.DeviceStats.Models.Dtos;

/// <summary>
/// 设备统计配置信息DTO
/// </summary>
public class DeviceStatsInfoDto
{
	/// <summary>
	/// 主键ID
	/// </summary>
	public Guid? Id { get; set; }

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
	/// 分类字段JSON，Key为设备分类名称
	/// </summary>
	public IDictionary<string, string> TypeItems { get; set; }

	/// <summary>
	/// 状态表达式
	/// 如果是整形状态变量，则Key为key；
	/// 如果是二进制状态变量，则Key为设备状态的状态名称；
	/// </summary>
	public IDictionary<string, string> States { get; set; }

	/// <summary>
	/// 状态时长变量，Key为设备状态的状态名称
	/// </summary>
	public IDictionary<string, string> StatePeriods { get; set; }

	/// <summary>
	/// 状态类别表达式
	/// </summary>
	public string? StateType { get; set; }

	/// <summary>
	/// 状态原因表达式
	/// </summary>
	public string? StateReason { get; set; }

	/// <summary>
	/// 排序号，小的在前
	/// </summary>
	public int SortOrder { get; set; }
}
