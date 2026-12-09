using System.Collections.Generic;

namespace CMS.Unit.Debugs.Abstractions.Dtos.DataDebug;

public class DataDebugPageDto
{
	/// <summary>
	/// 总数.
	/// </summary>
	public int Total { get; set; }

	/// <summary>
	/// 明细.
	/// </summary>
	public List<DataDebugDto> Data { get; set; }
}
