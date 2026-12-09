namespace CMS.Unit.Peripheral;

public readonly struct PeripheralBuiltData(PeripheralDataRaisedData data, string? handlerData, bool isRestore, bool anyTrigger, bool allRestore)
{
	public PeripheralDataRaisedData Data { get; } = data;

	public string? HandlerData { get; } = handlerData;

	public bool IsRestore { get; } = isRestore;

	public bool AnyTrigger { get; } = anyTrigger;

	public bool AllRestore { get; } = allRestore;
}
