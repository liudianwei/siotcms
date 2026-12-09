using System;

namespace CMS.Unit.Log.Models;

/// <summary>
/// 设备日志查询DTO
/// </summary>
public class DeviceLogQueryDTO
{
	/// <summary>
	/// 开始时间
	/// </summary>
	public DateTime StartTime { get; set; }

	/// <summary>
	/// 结束时间
	/// </summary>
	public DateTime StopTime { get; set; }

	/// <summary>
	/// 变量来源：外部变量、内部变量、共享变量
	/// </summary>
	public string? Source { get; set; }

	/// <summary>
	/// 设备
	/// </summary>
	public string[]? DeviceKeys { get; set; }

	/// <summary>
	/// 关键词
	/// </summary>
	public string? KeyWord { get; set; }

	/// <summary>
	/// 变量数据类型
	/// </summary>
	public int? TagDataType { get; set; }
}
