using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using CMS.Framework.Repository.Entities;

namespace CMS.Unit.Alarm.Models;

public class AlarmPoint : TimeEntityBase
{
	public Guid Id { get; set; }

	public Guid GroupID { get; set; }

	public string Name { get; set; }

	public string Content { get; set; }

	public string Expression { get; set; }

	public Guid LevelID { get; set; }

	public int Delay { get; set; }

	public string? Remark { get; set; }

	public virtual AlarmGroup? AlarmGroup { get; set; }

	public virtual AlarmLevel? AlarmLevel { get; set; }

	public virtual List<AlarmType> AlarmTypes { get; set; } = new List<AlarmType>();

	public virtual List<AlarmPoint_AlarmType> MidAlarmTypes { get; set; } = new List<AlarmPoint_AlarmType>();

	[NotMapped]
	public virtual List<AlarmPointProcessValueConfig> ProcessValueConfigs { get; set; } = new List<AlarmPointProcessValueConfig>();
}
