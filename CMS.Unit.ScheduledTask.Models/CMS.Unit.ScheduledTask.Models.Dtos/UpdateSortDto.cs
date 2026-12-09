using System;

namespace CMS.Unit.ScheduledTask.Models.Dtos;

/// <summary>
/// 更新排序DTO
/// </summary>
public class UpdateSortDto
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
	/// 新的排序号
	/// </summary>
	public int Sort { get; set; }
}
