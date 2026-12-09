using System.ComponentModel.DataAnnotations;
using CMS.Framework.Repository.Entities;

namespace CMS.Unit.View.Models.Entities;

public class ViewNode : TimeEntityBase
{
	[Key]
	public long Id { get; set; }

	public long? ParentId { get; set; }

	public string Name { get; set; }

	public ViewNodeType Type { get; set; }

	public int Sort { get; set; }
}
