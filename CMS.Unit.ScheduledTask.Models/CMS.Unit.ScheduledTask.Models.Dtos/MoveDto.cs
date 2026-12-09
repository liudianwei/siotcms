using CMS.Unit.ScheduledTask.Models.Enums;

namespace CMS.Unit.ScheduledTask.Models.Dtos;

/// <summary>
/// 移动DTO，指移动到另一个触发类型下
/// </summary>
public class MoveDto : UpdateSortDto
{
	/// <summary>
	/// 触发类型
	/// </summary>
	public TriggerType TriggerType { get; set; }
}
