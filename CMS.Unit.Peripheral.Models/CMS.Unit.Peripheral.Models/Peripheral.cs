using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CMS.Framework.Repository.Entities;

namespace CMS.Unit.Peripheral.Models;

public class Peripheral : TimeEntityBase
{
	[Key]
	[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
	public int Id { get; set; }

	[Required]
	[MaxLength(128)]
	public string HandlerId { get; set; }

	[Required]
	[MaxLength(128)]
	public string Name { get; set; }

	[DataType(DataType.Text)]
	public string? Paramters { get; set; }

	[Required]
	public bool Enable { get; set; }

	[Required]
	public bool ListenAll { get; set; }

	[Required]
	public int Sort { get; set; }
}
