using System.ComponentModel.DataAnnotations;
using CMS.Framework.Repository.Entities;

namespace CMS.Unit.View.Models.Entities;

public class ViewInfo : TimeEntityBase
{
	[Key]
	public long Id { get; set; }

	public string Content { get; set; }

	public string? Permissions { get; set; }

	public string? Statistics { get; set; }

	public bool? HasEvent { get; set; }
}
