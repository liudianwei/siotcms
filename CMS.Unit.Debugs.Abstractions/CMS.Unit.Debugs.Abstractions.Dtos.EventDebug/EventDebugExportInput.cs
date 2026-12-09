using System;

namespace CMS.Unit.Debugs.Abstractions.Dtos.EventDebug;

/// <summary>
/// 事件导出请求对象
/// </summary>
public class EventDebugExportInput
{
	/// <summary>
	/// 过滤条件
	/// </summary>
	public string? Filter { get; set; }

	/// <summary>
	/// 起始时间.
	/// </summary>
	public DateTime StartTime { get; set; }

	/// <summary>
	/// 结束时间.
	/// </summary>
	public DateTime EndTime { get; set; }

	/// <summary>
	/// 状态
	/// </summary>
	public bool? Successed { get; set; }

	/// <summary>
	/// 状态, 定时器 = 1, 定时计划 = 2, 变量变化 = 3, 报警事件 = 4, 外设事件 = 5, 服务启动 = 6, 服务退出 = 7
	/// </summary>
	public int? Type { get; set; }
}
