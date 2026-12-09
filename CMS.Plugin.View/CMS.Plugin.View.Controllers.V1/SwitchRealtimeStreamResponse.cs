namespace CMS.Plugin.View.Controllers.V1;

public sealed class SwitchRealtimeStreamResponse
{
	public string SessionId { get; set; } = string.Empty;

	public CameraStreamType FromStreamType { get; set; }

	public CameraStreamType ToStreamType { get; set; }

	public bool Switched { get; set; }

	public bool Noop { get; set; }
}
