using System;
using CMS.Framework.Repository.Entities;

namespace CMS.Unit.Alarm.Models;

public class AlarmRecordConfig : TimeEntityBase
{
	public Guid Id { get; set; }

	public Guid Fid { get; set; }

	public AlarmRecordConfigType Type { get; set; }

	public virtual AlarmPoint? AlarmPoint { get; set; }

	public virtual bool IsCheck { get; set; }
}
