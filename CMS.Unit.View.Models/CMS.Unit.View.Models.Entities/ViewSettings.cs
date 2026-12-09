using System.ComponentModel.DataAnnotations;
using CMS.Framework.Repository.Entities;

namespace CMS.Unit.View.Models.Entities;

public class ViewSettings : TimeEntityBase
{
	[Key]
	public string Key { get; set; }

	public string Value { get; set; }
}
