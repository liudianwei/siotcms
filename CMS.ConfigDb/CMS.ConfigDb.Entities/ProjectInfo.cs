using System.ComponentModel.DataAnnotations;

namespace CMS.ConfigDb.Entities;

public class ProjectInfo
{
	[Key]
	public string Key { get; set; }

	public string Value { get; set; }
}
