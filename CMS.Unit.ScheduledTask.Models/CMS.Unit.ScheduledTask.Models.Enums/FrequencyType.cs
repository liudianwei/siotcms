namespace CMS.Unit.ScheduledTask.Models.Enums;

/// <summary>
/// 重复类型，Unknown = 0, 按次重复 = 1, 按频率重复 = 2
/// </summary>
public enum FrequencyType
{
	/// <summary>
	/// 未知
	/// </summary>
	Unknown,
	/// <summary>
	/// 按次重复
	/// </summary>
	按次重复,
	/// <summary>
	/// 按频率重复
	/// </summary>
	按频率重复
}
