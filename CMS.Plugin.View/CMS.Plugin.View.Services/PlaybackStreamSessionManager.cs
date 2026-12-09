using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.View.Services;

public sealed class PlaybackStreamSessionManager : IDisposable
{
	private static readonly TimeSpan SessionIdleTimeout = TimeSpan.FromMinutes(10.0);

	private static readonly TimeSpan CleanupInterval = TimeSpan.FromMinutes(1.0);

	private readonly ILogger<PlaybackStreamSessionManager> logger;

	private readonly ConcurrentDictionary<string, PlaybackStreamSession> sessions = new ConcurrentDictionary<string, PlaybackStreamSession>();

	private readonly CancellationTokenSource backgroundCts = new CancellationTokenSource();

	private readonly Task backgroundTask;

	public PlaybackStreamSessionManager(ILogger<PlaybackStreamSessionManager> logger)
	{
		this.logger = logger;
		backgroundTask = Task.Run(() => CleanupExpiredSessionsAsync(backgroundCts.Token));
	}

	internal bool TryGetOrAddSession(PlaybackStreamSessionRequest request, out PlaybackStreamSession? session, out bool createdNewSession, out string? validationError)
	{
		validationError = null;
		createdNewSession = false;
		if (sessions.TryGetValue(request.SessionId, out PlaybackStreamSession value))
		{
			validationError = value.Validate(request);
			if (validationError != null)
			{
				session = null;
				return false;
			}
			value.Touch();
			session = value;
			return true;
		}
		PlaybackStreamSession playbackStreamSession = new PlaybackStreamSession(request);
		if (sessions.TryAdd(request.SessionId, playbackStreamSession))
		{
			createdNewSession = true;
			session = playbackStreamSession;
			return true;
		}
		value = sessions[request.SessionId];
		validationError = value.Validate(request);
		if (validationError != null)
		{
			session = null;
			return false;
		}
		value.Touch();
		session = value;
		return true;
	}

	internal void MarkProgress(PlaybackStreamSession session, DateTime playbackTime)
	{
		session.MarkProgress(playbackTime);
	}

	internal void RemoveSession(PlaybackStreamSession session, string reason)
	{
		if (sessions.TryRemove(new KeyValuePair<string, PlaybackStreamSession>(session.SessionId, session)))
		{
			logger.LogInformation("History playback progress session removed sessionId:{sessionId}, channelId:{channelId}, nextPlaybackStartTime:{nextPlaybackStartTime}, reason:{reason}", session.SessionId, session.ChannelId, session.NextPlaybackStartTime, reason);
		}
	}

	private async Task CleanupExpiredSessionsAsync(CancellationToken cancellationToken)
	{
		using PeriodicTimer timer = new PeriodicTimer(CleanupInterval);
		_ = 1;
		try
		{
			while (await timer.WaitForNextTickAsync(cancellationToken))
			{
				foreach (KeyValuePair<string, PlaybackStreamSession> item in sessions)
				{
					PlaybackStreamSession session = item.Value;
					if (DateTime.UtcNow - session.LastAccessedUtc < SessionIdleTimeout || !(await session.Gate.WaitAsync(0, cancellationToken)))
					{
						continue;
					}
					try
					{
						if (sessions.TryGetValue(item.Key, out PlaybackStreamSession value) && value == session && DateTime.UtcNow - session.LastAccessedUtc >= SessionIdleTimeout)
						{
							RemoveSession(session, "idle_timeout");
						}
					}
					finally
					{
						session.Gate.Release();
					}
				}
			}
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
		}
	}

	public void Dispose()
	{
		backgroundCts.Cancel();
		try
		{
			backgroundTask.GetAwaiter().GetResult();
		}
		catch (OperationCanceledException)
		{
		}
		finally
		{
			backgroundCts.Dispose();
		}
	}
}
