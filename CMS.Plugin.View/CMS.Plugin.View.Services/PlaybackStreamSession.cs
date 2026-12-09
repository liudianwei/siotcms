using System;
using System.Threading;

namespace CMS.Plugin.View.Services;

internal sealed class PlaybackStreamSession
{
	public string SessionId { get; }

	public string CameraUserName { get; }

	public string CameraIp { get; }

	public ushort CameraPort { get; }

	public uint ChannelId { get; }

	public DateTime StartTime { get; }

	public DateTime EndTime { get; }

	public DateTime NextPlaybackStartTime { get; private set; }

	public DateTime CreatedUtc { get; }

	public DateTime LastAccessedUtc { get; private set; }

	public SemaphoreSlim Gate { get; } = new SemaphoreSlim(1, 1);

	public PlaybackStreamSession(PlaybackStreamSessionRequest request)
	{
		SessionId = request.SessionId;
		CameraUserName = request.CameraUserName;
		CameraIp = request.CameraIp;
		CameraPort = request.CameraPort;
		ChannelId = request.ChannelId;
		StartTime = request.StartTime;
		EndTime = request.EndTime;
		NextPlaybackStartTime = request.StartTime;
		CreatedUtc = DateTime.UtcNow;
		LastAccessedUtc = CreatedUtc;
	}

	public void Touch()
	{
		LastAccessedUtc = DateTime.UtcNow;
	}

	public void MarkProgress(DateTime playbackTime)
	{
		NextPlaybackStartTime = NormalizePlaybackTime(playbackTime);
		LastAccessedUtc = DateTime.UtcNow;
	}

	public string? Validate(PlaybackStreamSessionRequest request)
	{
		if (!string.Equals(CameraUserName, request.CameraUserName, StringComparison.Ordinal) || !string.Equals(CameraIp, request.CameraIp, StringComparison.OrdinalIgnoreCase) || CameraPort != request.CameraPort)
		{
			return "streamSessionId 对应的摄像头连接参数不一致";
		}
		if (ChannelId != request.ChannelId)
		{
			return "streamSessionId 对应的 channelId 不一致";
		}
		if (StartTime != request.StartTime || EndTime != request.EndTime)
		{
			return "streamSessionId 对应的回放时间范围不一致";
		}
		return null;
	}

	private DateTime NormalizePlaybackTime(DateTime playbackTime)
	{
		if (playbackTime < StartTime)
		{
			return StartTime;
		}
		if (playbackTime > EndTime)
		{
			return EndTime;
		}
		return playbackTime;
	}
}
