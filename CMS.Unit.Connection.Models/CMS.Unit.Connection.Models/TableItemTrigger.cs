using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.Connection.Models.Enums;
using CMS.Unit.Peripheral.Models;

namespace CMS.Unit.Connection.Models;

public class TableItemTrigger
{
	public long Id { get; set; }

	public long TableItemId { get; set; }

	/// <summary>
	/// 触发类型
	/// </summary>
	public TriggerType TriggerType { get; set; }

	/// <summary>
	/// 触发时间
	/// </summary>
	public DateTime? EffectiveDateTime { get; set; }

	/// <summary>
	/// 重复频率(值)
	/// </summary>
	public int FrequencyValue { get; set; }

	/// <summary>
	/// 重复频率(单位)
	/// </summary>
	public TimeUnit FrequencyUnit { get; set; }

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
	/// </summary>
	public ConditionDetail ConditionDetail { get; set; }

	/// <summary>
	/// 重复频率勾选框
	/// </summary>
	public bool FrequencyCheck { get; set; }

	/// <summary>
	/// 报警点
	/// </summary>
	public ICollection<Guid>? AlarmPointIds { get; set; }

	/// <summary>
	/// 外设
	/// </summary>
	[NotMapped]
	public List<PeripheralForceRequest>? DeviceData
	{
		get
		{
			if (string.IsNullOrWhiteSpace(DeviceDataJson))
			{
				return null;
			}
			return JsonSerializer.Deserialize<List<PeripheralForceRequest>>(DeviceDataJson);
		}
		set
		{
			DeviceDataJson = JsonSerializer.Serialize(value);
		}
	}

	public string? DeviceDataJson { get; set; }
}
