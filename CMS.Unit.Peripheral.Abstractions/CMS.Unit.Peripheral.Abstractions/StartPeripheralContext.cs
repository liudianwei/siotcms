using System;
using System.Collections.Generic;
using System.Threading.Channels;
using CMS.Unit.Peripheral.Models;

namespace CMS.Unit.Peripheral.Abstractions;

public class StartPeripheralContext
{
	public CMS.Unit.Peripheral.Models.Peripheral Peripheral { get; }

	public string? Parameters { get; }

	public IReadOnlyList<PeripheralCapability> Capabilities { get; }

	public ChannelWriter<IPeripheralData> DataWriter { get; }

	public ChannelWriter<Exception>? ExceptionWriter { get; }

	public IServiceProvider Provider { get; }

	public IDictionary<string, string?>? Properies { get; set; }

	public StartPeripheralContext(CMS.Unit.Peripheral.Models.Peripheral peripheral, IReadOnlyList<PeripheralCapability> capabilities, ChannelWriter<IPeripheralData> dataWriter, IServiceProvider provider, ChannelWriter<Exception>? exceptionWriter)
	{
		Peripheral = peripheral;
		DataWriter = dataWriter;
		Provider = provider;
		ExceptionWriter = exceptionWriter;
		Capabilities = capabilities;
		Parameters = Peripheral.Paramters;
		Peripheral.Paramters = null;
	}

	public T? GetProperty<T>(string key)
	{
		if (Properies == null || !Properies.TryGetValue(key, out string value) || string.IsNullOrEmpty(value))
		{
			return default;
		}
		return (T)Convert.ChangeType(value, typeof(T));
	}
}
