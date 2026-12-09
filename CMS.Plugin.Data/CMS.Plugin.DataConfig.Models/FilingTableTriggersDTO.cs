using System;
using System.Collections.Generic;
using CMS.Unit.Peripheral.Models;

namespace CMS.Plugin.DataConfig.Models;

public class FilingTableTriggersDTO
{
	/// <summary>
	/// 触发类型
	/// Unknow = 0, 定时触发 = 1, 变量触发 = 2, 字段触发 = 3, 实时触发 = 4, 报警触发 = 5, 变化触发 = 6
	/// </summary>
	public int TriggerType { get; set; }

	/// <summary>
	/// 触发时间
	/// </summary>
	public string? EffectiveDateTime { get; set; }

	/// <summary>
	/// 重复频率(值)
	/// </summary>
	public int FrequencyValue { get; set; }

	/// <summary>
	/// 重复频率(单位)
	/// Unknow = 0, 秒 = 1, 分 = 2, 时 = 3, 日 = 4, 月 = 5
	/// </summary>
	public int FrequencyUnit { get; set; }

	/// <summary>
	/// 同时满足条件
	/// </summary>
	public bool MatchAll { get; set; }

	/// <summary>
	/// 触发动作
	/// </summary>
	public string? Condition { get; set; }

	/// <summary>
	/// 触发动作细节
	/// Unknow = 0, 变真 = 1, 变假 = 2, 变化 = 3
	/// </summary>
	public int ConditionDetail { get; set; }

	/// <summary>
	/// 重复频率勾选框
	/// </summary>
	public bool FrequencyCheck { get; set; }

	/// <summary>
	/// 报警点
	/// </summary>
	public IEnumerable<Guid>? AlarmPointIds { get; set; }

	/// <summary>
	/// 变化触发的变量点
	/// </summary>
	public IList<string>? Variables { get; set; }

	public List<PeripheralForceRequest>? DeviceData { get; set; }
}
