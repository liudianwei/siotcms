using System;

namespace CMS.Unit.DeviceStats.Models.Dtos;

/// <summary>
/// 更新状态记录类别及原因的DTO
/// </summary>
public class StateUpdateReasonDto
{
	/// <summary>
	/// 需要更新的记录ID列表
	/// </summary>
	public long[] Ids { get; set; }

	/// <summary>
	/// 停机原因ID
	/// </summary>
	public Guid ReasonId { get; set; }
}
