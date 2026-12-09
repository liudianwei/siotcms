using CMS.Unit.Peripheral.Models;

namespace CMS.Unit.Peripheral.Abstractions;

public class UpdateCapabilityOperator
{
	public UpdateCapabilityOperatorTypes Type { get; }

	public PeripheralCapability Capability { get; }

	public UpdateCapabilityOperator(UpdateCapabilityOperatorTypes type, PeripheralCapability capability)
	{
		Type = type;
		Capability = capability;
	}
}
