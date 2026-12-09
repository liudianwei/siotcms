using System.Collections.Generic;

namespace CMS.Unit.Debugs.Abstractions.Dtos.EventDebug;

public class EventDebugPageDto
{
	/// <summary>
	/// 总数.
	/// </summary>
	public int Total { get; set; }

	/// <summary>
	/// 明细.
	/// </summary>
	public List<EventDebugDto> Data { get; set; }
}
