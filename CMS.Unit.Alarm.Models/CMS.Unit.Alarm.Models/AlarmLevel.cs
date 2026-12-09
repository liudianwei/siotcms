using System;
using CMS.Framework.Repository.Entities;

namespace CMS.Unit.Alarm.Models;

public class AlarmLevel : TimeEntityBase
{
	public Guid Id { get; set; }

	public string Name { get; set; }
}
