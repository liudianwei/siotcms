using System;
using CMS.Framework.Repository.Entities;
using CMS.Unit.ScheduledTask.Models.Enums;

namespace CMS.Unit.ScheduledTask.Models.Entities;

/// <summary>
/// 计划任务
/// </summary>
public class ScheduledTask : TimeEntityBase
{
	/// <summary>
	/// 主键ID
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 上级ID
	/// </summary>
	public Guid? ParentId { get; set; }

	/// <summary>
	/// 名称
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 是否启用
	/// </summary>
	public bool Enabled { get; set; } = true;

	/// <summary>
	/// 节点类型
	/// </summary>
	public NodeType NodeType { get; set; }

	/// <summary>
	/// 触发类型
	/// </summary>
	public TriggerType TriggerType { get; set; }

	/// <summary>
	/// 触发规则
	/// </summary>
	public ScheduledTrigger? Trigger { get; set; }

	/// <summary>
	/// 动作DSL
	/// </summary>
	public string? ActionDsl { get; set; }

	/// <summary>
	/// 排序号，小的在前
	/// </summary>
	public int Sort { get; set; }
}
