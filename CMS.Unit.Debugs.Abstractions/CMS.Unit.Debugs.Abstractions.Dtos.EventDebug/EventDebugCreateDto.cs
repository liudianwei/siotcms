using System;
using System.Collections.Generic;
using CMS.Framework.Models.Interfaces;

namespace CMS.Unit.Debugs.Abstractions.Dtos.EventDebug;

public class EventDebugCreateDto : IPrimaryKey<int>
{
	/// <summary>
	/// 主键
	/// </summary>
	public int Id { get; set; }

	/// <summary>
	/// 任务Id.
	/// </summary>
	public Guid TaskId { get; set; }

	/// <summary>
	/// 事件类型.
	/// </summary>
	public int Type { get; set; }

	/// <summary>
	/// 标题.
	/// </summary>
	public string Title { get; set; } = string.Empty;

	/// <summary>
	/// 记录时间.
	/// </summary>
	public DateTime RecordTime { get; set; }

	/// <summary>
	/// 结果.
	/// </summary>
	public bool Successed { get; set; }

	/// <summary>
	/// 明细.
	/// </summary>
	public List<EventDebugItemDto>? Items { get; set; }
}
