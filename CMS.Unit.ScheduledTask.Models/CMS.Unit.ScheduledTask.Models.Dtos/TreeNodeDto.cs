using System.Collections.Generic;
using CMS.Unit.ScheduledTask.Models.Enums;

namespace CMS.Unit.ScheduledTask.Models.Dtos;

/// <summary>
/// 树节点DTO
/// </summary>
public class TreeNodeDto
{
	/// <summary>
	/// 主键ID，当节点为任务时，值为GUID
	/// </summary>
	public string Id { get; set; }

	/// <summary>
	/// 名称
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 触发类型，Unknown = 0, 定时触发 = 1, 变量触发 = 2, 字段触发 = 3, 实时触发 = 4, 报警触发 = 5, 变化触发 = 6, 外设触发 = 7
	/// </summary>
	public TriggerType TriggerType { get; set; }

	/// <summary>
	/// 节点类型，目录 = 0, 内容 = 1
	/// </summary>
	public NodeType NodeType { get; set; }

	/// <summary>
	/// 是否启用
	/// </summary>
	public bool Enabled { get; set; }

	/// <summary>
	/// 排序号，小的在前
	/// </summary>
	public int Sort { get; set; }

	/// <summary>
	/// 子节点列表
	/// </summary>
	public IList<TreeNodeDto>? Children { get; set; }
}
