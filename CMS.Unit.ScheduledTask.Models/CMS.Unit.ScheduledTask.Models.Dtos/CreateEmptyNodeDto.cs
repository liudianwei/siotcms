using System;
using CMS.Unit.ScheduledTask.Models.Enums;

namespace CMS.Unit.ScheduledTask.Models.Dtos;

/// <summary>
/// 创建空节点DTO
/// </summary>
public class CreateEmptyNodeDto
{
	/// <summary>
	/// 父节点ID
	/// </summary>
	public Guid? ParentId { get; set; }

	/// <summary>
	/// 节点类型，目录 = 0, 内容 = 1
	/// </summary>
	public NodeType NodeType { get; set; }

	/// <summary>
	/// 触发类型，Unknown = 0, 定时触发 = 1, 变量触发 = 2, 字段触发 = 3, 实时触发 = 4, 报警触发 = 5, 变化触发 = 6, 外设触发 = 7
	/// </summary>
	public TriggerType TriggerType { get; set; }
}
