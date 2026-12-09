namespace CMS.Plugin.View.Services;

public sealed class RealtimeStreamSessionRegistration
{
	public string SessionId { get; init; } = string.Empty;

	public int UserId { get; init; }

	public int ChannelId { get; init; }

	public int ActiveHandle { get; init; }

	public int ActiveCallbackId { get; init; }

	public uint ActiveStreamType { get; init; }

	public string OutputType { get; init; } = string.Empty;

	public CHCHelper.WriterInfo? OutputWriterInfo { get; init; }
}
