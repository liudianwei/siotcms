using System.ComponentModel.DataAnnotations;
using CMS.Framework.Repository.Entities;

namespace CMS.Unit.Scripts.Models.Entities;

public class ScriptsSettings : TimeEntityBase
{
	[Key]
	public string Key { get; set; }

	public string Value { get; set; }
}
