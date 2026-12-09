using System;
using System.ComponentModel.DataAnnotations;
using CMS.Framework.Repository.Entities;

namespace CMS.Unit.Base.Core.Models;

public class ShiftTemplate : TimeEntityBase
{
	[Key]
	public Guid Id { get; set; }

	public string Name { get; set; }

	public string Description { get; set; } = string.Empty;

	public int Sort { get; set; }
}
