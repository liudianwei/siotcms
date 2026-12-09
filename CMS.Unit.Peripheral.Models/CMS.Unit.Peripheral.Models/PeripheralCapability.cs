using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CMS.Framework.Repository.Entities;

namespace CMS.Unit.Peripheral.Models;

public class PeripheralCapability : TimeEntityBase
{
	[Key]
	[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
	public int Id { get; set; }

	public int PeripheralId { get; set; }

	[Required]
	[MaxLength(128)]
	public string CapabilityId { get; set; }

	[Required]
	[MaxLength(128)]
	public string CapabilityName { get; set; }

	[Required]
	public int Sort { get; set; }

	[Required]
	public bool Listen { get; set; }

	[DataType(DataType.Text)]
	public string? Addition { get; set; }

	public PeripheralCapability Copy()
	{
		return new PeripheralCapability
		{
			Sort = Sort,
			CapabilityName = CapabilityName,
			CapabilityId = CapabilityId,
			CreateTime = CreateTime,
			Id = Id,
			Listen = Listen,
			PeripheralId = PeripheralId,
			UpdateTime = UpdateTime
		};
	}
}
