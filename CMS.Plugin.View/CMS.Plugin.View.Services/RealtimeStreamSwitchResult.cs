namespace CMS.Plugin.View.Services;

public sealed class RealtimeStreamSwitchResult
{
	public string SessionId { get; init; } = string.Empty;

	public RealtimeStreamSwitchStatus Status { get; init; }

	public uint FromStreamType { get; init; }

	public uint ToStreamType { get; init; }

	public bool Switched { get; init; }

	public bool Noop { get; init; }

	public long SwitchCostMs { get; init; }

	public int? ErrorCode { get; init; }

	public string? ErrorMessage { get; init; }
}
