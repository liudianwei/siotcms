using CMS.Unit.DeviceStats.Models.Enums;

namespace CMS.Unit.DeviceStats.Models.Dtos;

/// <summary>
/// 设备统计设置Dto
/// </summary>
public class DeviceStatsSettingDto
{
	/// <summary>
	/// 启用 累计状态时长，永远启用
	/// </summary>
	public bool State { get; set; } = true;

	/// <summary>
	/// 启用 综合效率OEE
	/// </summary>
	public bool Oee { get; set; }

	/// <summary>
	/// 启用 状态原因分析
	/// </summary>
	public bool StateReason { get; set; }

	/// <summary>
	/// 实时范围表达式
	/// </summary>
	public string? RealTimeRange { get; set; }

	/// <summary>
	/// 数据清零表达式
	/// </summary>
	public string? DataClear { get; set; }

	/// <summary>
	/// 状态变量类型
	/// </summary>
	public StateVariableType StateVariableType { get; set; }
}
