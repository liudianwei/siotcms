using System;
using System.Collections.Generic;
using CMS.Unit.Peripheral.Models;

namespace CMS.Unit.Peripheral;

public class BeginPeripheralDataEventRequest
{
	public int PeripheralId { get; set; }

	public Dictionary<string, double>? DelayRecoveryTimeS { get; set; }

	public Dictionary<string, string?>? Properies { get; set; }

	public List<PeripheralForceRequest>? ForceRequests { get; set; }

	public bool ForceAll { get; set; }

	public bool UseCustom { get; set; }

	public T? GetProperty<T>(string key)
	{
		if (Properies == null || !Properies.TryGetValue(key, out string value) || string.IsNullOrEmpty(value))
		{
			return default;
		}
		return (T)Convert.ChangeType(value, typeof(T));
	}
}
