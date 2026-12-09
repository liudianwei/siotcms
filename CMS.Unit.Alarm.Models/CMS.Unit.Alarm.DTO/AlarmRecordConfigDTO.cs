using System;
using System.Collections.Generic;
using CMS.Unit.Alarm.Models;

namespace CMS.Unit.Alarm.DTO;

public class AlarmRecordConfigDTO
{
	/// <summary>
	/// 报警记录配置ID
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 报警点ID
	/// </summary>
	public Guid AlarmPointId { get; set; }

	/// <summary>
	/// 报警点名称
	/// </summary>
	public string? AlarmPointName { get; set; }

	/// <summary>
	/// 报警组ID
	/// </summary>
	public Guid? GroupID { get; set; }

	/// <summary>
	/// 报警组名称
	/// </summary>
	public string? GroupName { get; set; }

	/// <summary>
	/// 报警信息
	/// </summary>
	public string? Content { get; set; }

	/// <summary>
	/// 报警配置
	/// </summary>
	public string? Expression { get; set; }

	/// <summary>
	/// 报警级别ID
	/// </summary>
	public Guid? LevelID { get; set; }

	/// <summary>
	/// 报警级别名称
	/// </summary>
	public string? LevelName { get; set; }

	/// <summary>
	/// 报警持续时长，单位为秒
	/// </summary>
	public int Delay { get; set; }

	/// <summary>
	/// 备注
	/// </summary>
	public string? Remark { get; set; }

	/// <summary>
	/// 报警类别名称列表
	/// </summary>
	public List<string>? AlarmTypeNames { get; set; } = new List<string>();

	/// <summary>
	/// 报警类别列表
	/// </summary>
	public List<AlarmType>? AlarmTypes { get; set; } = new List<AlarmType>();

	/// <summary>
	/// 是否勾选
	/// </summary>
	public bool IsCheck { get; set; }
}
