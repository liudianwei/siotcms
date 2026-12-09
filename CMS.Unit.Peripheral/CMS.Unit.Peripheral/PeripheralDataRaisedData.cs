namespace CMS.Unit.Peripheral;

public readonly struct PeripheralDataRaisedData(PeripheralRunner runner, PeripheralDataRaisedEventArgs eventArgs)
{
	public PeripheralRunner Runner { get; } = runner;

	public PeripheralDataRaisedEventArgs EventArgs { get; } = eventArgs;
}
