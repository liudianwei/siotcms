using System;
using CMS.Framework.Repository.Entities;

namespace CMS.Unit.Alarm.Models;

public class AlarmType : TimeEntityBase
{
	public Guid Id { get; set; }

	public Guid GroupID { get; set; }

	public string Name { get; set; }

	public virtual AlarmTypeGroup? AlarmTypeGroup { get; set; }
}
