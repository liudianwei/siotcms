using System.Collections.Generic;

namespace CMS.Plugin.DataEvent.Hubs;

/// <summary>
/// 监视数据表变化请求.
/// </summary>
public class MonitorDataTableChangedRequest
{
	/// <summary>
	/// 监视的数据表Id.(设定后，则该表发现变化后，才通知)
	/// </summary>
	public string? TableId { get; set; }

	/// <summary>
	/// 监视的数据表Id列表.(设定后，则该表发现变化后，才通知)
	/// </summary>
	public List<string>? TableIds { get; set; }

	public bool Contains(string tableId)
	{
		if (tableId == null || TableIds == null)
		{
			return true;
		}
		if (!(TableId == tableId))
		{
			return TableIds.Contains(tableId);
		}
		return true;
	}
}
