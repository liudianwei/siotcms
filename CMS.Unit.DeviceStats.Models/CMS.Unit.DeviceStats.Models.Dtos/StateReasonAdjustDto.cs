using System;
using System.Collections.Generic;

namespace CMS.Unit.DeviceStats.Models.Dtos;

/// <summary>
/// 状态原因调整DTO
/// </summary>
public class StateReasonAdjustDto
{
	/// <summary>
	/// 被调整的原因ID
	/// </summary>
	public IEnumerable<Guid> OldIds { get; set; }

	/// <summary>
	/// 调整后的原因ID
	/// </summary>
	public Guid NewId { get; set; }
}
