using System;

namespace CMS.Unit.Alarm.DTO;

public class AlarmTypeDTO
{
	/// <summary>
	/// 报警类别ID
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 报警类别组ID
	/// </summary>
	public Guid GroupID { get; set; }

	/// <summary>
	/// 报警类别名称
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 报警类别组名称
	/// </summary>
	public string? GroupName { get; set; }
}
