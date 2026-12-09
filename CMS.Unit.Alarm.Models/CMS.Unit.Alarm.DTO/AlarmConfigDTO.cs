namespace CMS.Unit.Alarm.DTO;

/// <summary>
/// 报警配置DTO
/// </summary>
public class AlarmConfigDTO
{
	/// <summary>
	/// 保存频率，单位为秒
	/// </summary>
	public int Frequency { get; set; } = 1;

	/// <summary>
	/// 持续时长分钟的小数位数
	/// </summary>
	public int DurationMinuteDecimals { get; set; } = 2;

	/// <summary>
	/// 持续时长小时的小数位数
	/// </summary>
	public int DurationHourDecimals { get; set; } = 2;
}
