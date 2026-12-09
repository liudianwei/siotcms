using System;
using CMS.Unit.ScheduledTask.Models.Entities;

namespace CMS.Unit.ScheduledTask.Models.Dtos;

/// <summary>
/// 更新配置DTO
/// </summary>
public class UpdateConfigDto
{
	/// <summary>
	/// 主键ID
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 触发规则
	/// </summary>
	public ScheduledTrigger Trigger { get; set; }

	/// <summary>
	/// 动作DSL
	/// </summary>
	public string ActionDsl { get; set; }
}
