using System;

namespace CMS.Plugin.View.Services;

public class PlaybackStreamSessionRequest
{
	public string SessionId { get; init; } = string.Empty;

	public string CameraUserName { get; init; } = string.Empty;

	public string CameraIp { get; init; } = string.Empty;

	public ushort CameraPort { get; init; } = 8000;

	public uint ChannelId { get; init; }

	public DateTime StartTime { get; init; }

	public DateTime EndTime { get; init; }
}
