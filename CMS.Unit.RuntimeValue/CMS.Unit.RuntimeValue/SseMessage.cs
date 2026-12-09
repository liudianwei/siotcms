namespace CMS.Unit.RuntimeValue;

public class SseMessage
{
	public const string KeepAliveEvent = "KeepAlive";

	public const string TagValuesEvent = "TagValues";

	public const string TagChangedEvent = "TagChanged";

	public string? Id { get; set; }

	public string? Event { get; set; }

	public string? Data { get; set; }

	public override string ToString()
	{
		return $"id: {Id}\nevent: {Event}\ndata: {Data}\n\n";
	}
}
