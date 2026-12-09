using System.ComponentModel.DataAnnotations;
using CMS.Framework.Repository.Entities;

namespace CMS.Plugin.Scripts.Models;

public class ScriptsImage : TimeEntityBase
{
	[Key]
	[MaxLength(256)]
	public string Key { get; set; }

	public string? Group { get; set; }

	public string Name { get; set; }
}
