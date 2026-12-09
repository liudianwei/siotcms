using CMS.Unit.RuntimeValue.Models;

namespace CMS.Unit.RuntimeValue;

public record SseTagValue
{
	public string? Value { get; set; }

	public DataQuality? Quality { get; set; }
}
