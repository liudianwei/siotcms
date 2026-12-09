using System.ComponentModel.DataAnnotations;

namespace CMS.Unit.View.Models.Entities;

public class EventStore
{
	[Key]
	public string? Key { get; set; }

	public string? Value { get; set; }
}
