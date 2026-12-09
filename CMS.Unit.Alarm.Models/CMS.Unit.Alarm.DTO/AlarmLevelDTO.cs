using System;

namespace CMS.Unit.Alarm.DTO;

public class AlarmLevelDTO
{
	/// <summary>
	/// 报警级别ID
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 报警级别名称
	/// </summary>
	public string Name { get; set; }
}
