using System;
using CMS.Framework.Repository.Entities;

namespace CMS.Unit.Alarm.Models;

public class AlarmFolder : TimeEntityBase
{
	public Guid Id { get; set; }

	public string Name { get; set; }

	public Guid? ParentId { get; set; }

	public int Sort { get; set; }
}
