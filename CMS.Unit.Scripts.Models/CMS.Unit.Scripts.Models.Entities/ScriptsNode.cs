using System.ComponentModel.DataAnnotations;
using CMS.Framework.Repository.Entities;

namespace CMS.Unit.Scripts.Models.Entities;

public class ScriptsNode : TimeEntityBase
{
	[Key]
	public long Id { get; set; }

	public long? ParentId { get; set; }

	public string Name { get; set; }

	public ScriptsNodeType Type { get; set; }

	public int Sort { get; set; }
}
