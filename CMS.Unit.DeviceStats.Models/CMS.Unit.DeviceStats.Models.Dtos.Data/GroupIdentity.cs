using System;

namespace CMS.Unit.DeviceStats.Models.Dtos.Data;

/// <summary>
/// 分组标识
/// </summary>
public class GroupIdentity
{
	/// <summary>
	/// 设备ID
	/// </summary>
	public Guid DeviceId { get; set; }

	/// <summary>
	/// 设备名称
	/// </summary>
	public string DeviceName { get; set; }

	/// <summary>
	/// 状态
	/// </summary>
	public string State { get; set; } = string.Empty;

	/// <summary>
	/// 班次
	/// </summary>
	public string? Shift { get; set; }

	/// <summary>
	/// 班次日期
	/// </summary>
	public DateTime? ShiftDate { get; set; }
}
