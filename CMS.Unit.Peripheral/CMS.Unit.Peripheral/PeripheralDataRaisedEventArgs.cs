using System;
using CMS.Unit.Peripheral.Abstractions;

namespace CMS.Unit.Peripheral;

public class PeripheralDataRaisedEventArgs : EventArgs
{
	public IPeripheralProcesserFactory ProcesserFactory { get; }

	public IPeripheralData Data { get; }

	public PeripheralDataRaisedEventArgs(IPeripheralData data, IPeripheralProcesserFactory processerFactory)
	{
		Data = data;
		ProcesserFactory = processerFactory;
	}
}
