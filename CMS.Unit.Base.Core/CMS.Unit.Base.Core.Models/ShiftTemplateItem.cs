using System;
using System.ComponentModel.DataAnnotations;

namespace CMS.Unit.Base.Core.Models;

public class ShiftTemplateItem : IShift
{
	[Key]
	public Guid Id { get; set; }

	public Guid TemplateId { get; set; }

	public string Name { get; set; }

	public string StartTime { get; set; }

	public string EndTime { get; set; }
}
