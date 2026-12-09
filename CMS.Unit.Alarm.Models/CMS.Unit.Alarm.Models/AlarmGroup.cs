using System;
using CMS.Framework.Repository.Entities;

namespace CMS.Unit.Alarm.Models;

public class AlarmGroup : TimeEntityBase
{
	public Guid Id { get; set; }

	public Guid? FolderID { get; set; }

	public string Name { get; set; }

	public int Sort { get; set; }
}
