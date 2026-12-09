using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.DataConfig.Models.Enums;
using CMS.Unit.Peripheral.Models;

namespace CMS.Unit.DataConfig.Models;

public class FilingTableTrigger
{
	public long Id { get; set; }

	[NotMapped]
	public bool IsEnable { get; set; } = true;

	public Guid FilingTableId { get; set; }

	public TriggerType TriggerType { get; set; }

	public DateTime EffectiveDateTime { get; set; }

	public int FrequencyValue { get; set; }

	public TimeUnit FrequencyUnit { get; set; }

	public bool MatchAll { get; set; }

	public string? Condition { get; set; }

	public ConditionDetail ConditionDetail { get; set; }

	public bool FrequencyCheck { get; set; }

	public ICollection<Guid>? AlarmPointIds { get; set; }

	public IList<string>? Variables { get; set; }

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
