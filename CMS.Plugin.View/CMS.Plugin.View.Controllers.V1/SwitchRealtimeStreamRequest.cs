namespace CMS.Plugin.View.Controllers.V1;

public sealed class SwitchRealtimeStreamRequest
{
	public string? StreamSessionId { get; set; }

	public CameraStreamType StreamType { get; set; }
}
