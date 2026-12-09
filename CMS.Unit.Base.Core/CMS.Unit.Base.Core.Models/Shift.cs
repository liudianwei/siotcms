using System.ComponentModel.DataAnnotations;

namespace CMS.Unit.Base.Core.Models;

public class Shift : IShift
{
	[Key]
	public string Name { get; set; }

	public string StartTime { get; set; }

	public string EndTime { get; set; }
}
