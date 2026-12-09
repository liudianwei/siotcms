using System.ComponentModel.DataAnnotations;
using CMS.Framework.Repository.Entities;

namespace CMS.Unit.Variable.Models.Entities;

public class VarGroup : TimeEntityBase
{
	[Key]
	public int Id { get; set; }

	public int Sort { get; set; }

	public string Name { get; set; }

	public int TunnelId { get; set; }
}
