using System;
using System.Threading;

namespace CMS.Plugin.View.Services;

internal sealed class RealtimeStreamSession
{
	private readonly object switchTokenLock = new object();

	public string SessionId { get; }

	public int UserId { get; }

	public int ChannelId { get; }

	public int ActiveHandle { get; set; }

	public int ActiveCallbackId { get; set; }

	public uint ActiveStreamType { get; set; }

	public string OutputType { get; }

	public CHCHelper.WriterInfo OutputWriterInfo { get; }

	public SemaphoreSlim SwitchGate { get; } = new SemaphoreSlim(1, 1);

	public CancellationTokenSource? CurrentSwitchCts { get; private set; }

	public RealtimeStreamSession(RealtimeStreamSessionRegistration registration)
	{
		SessionId = registration.SessionId;
		UserId = registration.UserId;
		ChannelId = registration.ChannelId;
		ActiveHandle = registration.ActiveHandle;
		ActiveCallbackId = registration.ActiveCallbackId;
		ActiveStreamType = registration.ActiveStreamType;
		OutputType = registration.OutputType;
		OutputWriterInfo = registration.OutputWriterInfo ?? throw new ArgumentNullException("OutputWriterInfo");
	}

	public CancellationTokenSource? ReplaceSwitchCts(CancellationTokenSource? next)
	{
		lock (switchTokenLock)
		{
			CancellationTokenSource? currentSwitchCts = CurrentSwitchCts;
			CurrentSwitchCts = next;
			return currentSwitchCts;
		}
	}

	public bool IsCurrentSwitchCts(CancellationTokenSource cts)
	{
		lock (switchTokenLock)
		{
			return CurrentSwitchCts == cts;
		}
	}

	public void ClearSwitchCts(CancellationTokenSource cts)
	{
		lock (switchTokenLock)
		{
			if (CurrentSwitchCts == cts)
			{
				CurrentSwitchCts = null;
			}
		}
	}
}
