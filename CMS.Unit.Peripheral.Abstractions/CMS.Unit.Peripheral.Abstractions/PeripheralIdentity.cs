namespace CMS.Unit.Peripheral.Abstractions;

public readonly record struct PeripheralIdentity
{
	public int PeripheralId { get; }

	public int PeripheralCapabilityId { get; }

	public PeripheralIdentity(int peripheralId, int peripheralCapabilityId)
	{
		PeripheralId = peripheralId;
		PeripheralCapabilityId = peripheralCapabilityId;
	}
}
