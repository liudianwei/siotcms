using System;
using CMS.Unit.ScheduledTask.Models.Entities;
using CMS.Unit.ScheduledTask.Models.Enums;

namespace CMS.Unit.ScheduledTask.Models.Dtos;

/// <summary>
/// 计划任务DTO
/// </summary>
public class ScheduledTaskDto
{
	/// <summary>
	/// 主键ID
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 名称
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 触发规则
	/// </summary>
	public ScheduledTrigger? Trigger { get; set; }

	/// <summary>
	/// 动作DSL
	/// </summary>
	public string? ActionDsl { get; set; }

	/// <summary>
	/// 触发类型
	/// </summary>
	public TriggerType TriggerType { get; set; }
}
