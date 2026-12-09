using System;
using System.Collections.Generic;

namespace CMS.Unit.Alarm.Models;

public class AlarmStateCacheItem
{
	public string AlarmPointID { get; set; }

	public DateTime? AlarmTime { get; set; }

	public DateTime? ResumTime { get; set; }

	public AlarmTriggerState TriggerState { get; set; }

	public string AlarmGroupName { get; set; }

	public string AlarmName { get; set; }

	public string AlarmContent { get; set; }

	public string AlarmLevel { get; set; }

	public string? AlarmRemark { get; set; }

	public List<AlarmTypeGroupColumn> AlarmTypeGroupColumns { get; set; } = new List<AlarmTypeGroupColumn>();

	public Dictionary<string, object> LinkVariableValueMap { get; set; } = new Dictionary<string, object>();

	/// <summary>
	/// 过程值，Key为过程值配置名称，Value为过程值
	/// </summary>
	public Dictionary<string, object?> ProcessValueMap { get; set; } = new Dictionary<string, object>();
}
