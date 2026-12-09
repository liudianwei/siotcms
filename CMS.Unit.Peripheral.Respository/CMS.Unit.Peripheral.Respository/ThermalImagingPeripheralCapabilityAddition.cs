using System;
using System.Text.Json;

namespace CMS.Unit.Peripheral.Respository;

public class ThermalImagingPeripheralCapabilityAddition : IEquatable<ThermalImagingPeripheralCapabilityAddition>
{
	public static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true,
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase
	};

	public ThermalImagingPeripheralClassic.EventTypes Type { get; set; }

	public int Code { get; set; }

	public string? SubCode { get; set; }

	public override int GetHashCode()
	{
		return HashCode.Combine(Type, Code, SubCode);
	}

	public override bool Equals(object? obj)
	{
		return base.Equals(obj);
	}

	public static ThermalImagingPeripheralCapabilityAddition? From(string? json)
	{
		if (string.IsNullOrEmpty(json))
		{
			return null;
		}
		return JsonSerializer.Deserialize<ThermalImagingPeripheralCapabilityAddition>(json, JsonOptions);
	}

	public string ToJson()
	{
		return JsonSerializer.Serialize(this, JsonOptions);
	}

	public bool Equals(ThermalImagingPeripheralCapabilityAddition? other)
	{
		if (other == null)
		{
			return false;
		}
		if (Code == other.Code)
		{
			return (SubCode ?? string.Empty) == (other.SubCode ?? string.Empty);
		}
		return false;
	}
}
