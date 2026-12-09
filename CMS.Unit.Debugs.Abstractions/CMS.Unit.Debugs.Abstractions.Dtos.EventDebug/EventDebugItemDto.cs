using System;
using System.Collections.Generic;

namespace CMS.Unit.Debugs.Abstractions.Dtos.EventDebug;

/// <summary>
/// 事件调试明细.
/// </summary>
public class EventDebugItemDto
{
	/// <summary>
	/// 标题.
	/// </summary>
	public string Title { get; set; }

	/// <summary>
	/// 开始时间.
	/// </summary>
	public DateTime StartTime { get; set; }

	/// <summary>
	/// 结束时间.
	/// </summary>
	public DateTime EndTime { get; set; }

	/// <summary>
	/// 异常信息.
	/// </summary>
	public List<string>? Exception { get; set; }

	/// <summary>
	/// 输入
	/// </summary>
	public string? Input { get; set; }

	/// <summary>
	/// 输出.
	/// </summary>
	public string? Output { get; set; }

	/// <summary>
	/// 0-调用，1-判断
	/// </summary>
	public int Type { get; set; }

	/// <summary>
	/// 是否执行成功.
	/// </summary>
	public bool Successed { get; set; }

	/// <summary>
	/// 耗时（ms）
	/// </summary>
	public double Cost => (EndTime - StartTime).TotalMilliseconds;
}
