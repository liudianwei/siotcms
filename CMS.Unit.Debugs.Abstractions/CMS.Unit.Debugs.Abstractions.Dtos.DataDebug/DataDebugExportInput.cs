using System;
using System.ComponentModel.DataAnnotations;

namespace CMS.Unit.Debugs.Abstractions.Dtos.DataDebug;

/// <summary>
/// 数据调试导出请求对象
/// </summary>
public class DataDebugExportInput
{
	/// <summary>
	/// 过滤条件
	/// </summary>
	public string? Filter { get; set; }

	/// <summary>
	/// 起始时间.
	/// </summary>
	[Required]
	public DateTime StartTime { get; set; }

	/// <summary>
	/// 结束时间.
	/// </summary>
	[Required]
	public DateTime EndTime { get; set; }
}
