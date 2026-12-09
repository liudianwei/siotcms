using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CMS.Framework.Models.Interfaces;

namespace CMS.Unit.Debugs.Models.Entities;

/// <summary>
/// 事件调试
/// </summary>
[Table("debug_event")]
public class EventDebug : IPrimaryKey<int>
{
	/// <summary>
	/// 主键
	/// </summary>
	[Key]
	public int Id { get; set; }

	/// <summary>
	/// 任务Id.
	/// </summary>
	[Required]
	public Guid TaskId { get; set; }

	/// <summary>
	/// 标题.
	/// </summary>
	[Required]
	public string Title { get; set; } = string.Empty;

	/// <summary>
	/// 事件类型.
	/// </summary>
	[Required]
	public int Type { get; set; }

	/// <summary>
	/// 记录时间.
	/// </summary>
	[Required]
	public DateTime RecordTime { get; set; }

	/// <summary>
	/// 结果.
	/// </summary>
	public bool Successed { get; set; }

	/// <summary>
	/// 明细.
	/// </summary>
	public List<EventDebugItem>? Items { get; set; }
}
