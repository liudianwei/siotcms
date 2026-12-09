using System;
using CMS.Framework.Repository.Entities;

namespace CMS.Unit.Alarm.Models;

public class AlarmPoint_AlarmType : TimeEntityBase
{
	public Guid Id { get; set; }

	public Guid AlarmPointID { get; set; }

	public Guid AlarmTypeID { get; set; }
}
