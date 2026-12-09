using System;

namespace CMS.Unit.ScheduledTask.Models.Entities;

/// <summary>
/// 计划任务执行日志
/// </summary>
public class ScheduledLog
{
	/// <summary>
	/// 主键ID
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 任务ID
	/// </summary>
	public Guid ScheduledTaskId { get; set; }

	/// <summary>
	/// 开始时间
	/// </summary>
	public DateTime StartTime { get; set; }

	/// <summary>
	/// 结束时间
	/// </summary>
	public DateTime? EndTime { get; set; }

	/// <summary>
	/// 持续时长，单位毫秒
	/// </summary>
	public long Duration { get; set; }

	/// <summary>
	/// 是否成功执行
	/// </summary>
	public bool Success { get; set; }

	/// <summary>
	/// 是否触发后重复执行的
	/// </summary>
	public bool Frequent { get; set; }
}
