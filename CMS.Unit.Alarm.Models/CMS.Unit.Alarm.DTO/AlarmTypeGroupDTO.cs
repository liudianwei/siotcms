using System;

namespace CMS.Unit.Alarm.DTO;

public class AlarmTypeGroupDTO : ISorted
{
	/// <summary>
	/// 报警组ID
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 报警组名称
	/// </summary>
	public string? Name { get; set; }

	/// <summary>
	/// 报警组排序号
	/// </summary>
	public int Sort { get; set; }
}
