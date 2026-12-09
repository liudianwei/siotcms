namespace CMS.Unit.DeviceStats.Models.Dtos;

/// <summary>
/// 状态原因统计DTO
/// </summary>
public class StateReasonStatsDto
{
	/// <summary>
	/// 类别
	/// </summary>
	public string Type { get; set; } = string.Empty;

	/// <summary>
	/// 原因
	/// </summary>
	public string Reason { get; set; } = string.Empty;

	/// <summary>
	/// 计数
	/// </summary>
	public int Count { get; set; }
}
