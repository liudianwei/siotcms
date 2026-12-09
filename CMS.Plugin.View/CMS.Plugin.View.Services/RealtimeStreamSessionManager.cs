using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Pipelines;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using NVRCsharpDemo;

namespace CMS.Plugin.View.Services;

public sealed class RealtimeStreamSessionManager
{
	private const int MainStreamType = 0;

	private const int SubStreamType = 1;

	private const int SwitchTimeoutSeconds = 10;

	private readonly ILogger<RealtimeStreamSessionManager> logger;

	private readonly ConcurrentDictionary<string, RealtimeStreamSession> sessions = new ConcurrentDictionary<string, RealtimeStreamSession>();

	private int callbackIdSeed = 1000000;

	public RealtimeStreamSessionManager(ILogger<RealtimeStreamSessionManager> logger)
	{
		this.logger = logger;
	}

	public int NextCallbackId()
	{
		return Interlocked.Increment(ref callbackIdSeed);
	}

	public void RegisterSession(RealtimeStreamSessionRegistration registration)
	{
		RealtimeStreamSession session = new RealtimeStreamSession(registration);
		sessions.AddOrUpdate(registration.SessionId, (string _) => session, (string _, RealtimeStreamSession current) =>
		{
			CancellationTokenSource cancellationTokenSource = current.ReplaceSwitchCts(null);
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				cancellationTokenSource.Dispose();
			}
			return session;
		});
	}

	public void RemoveSession(string sessionId, int callbackId)
	{
		if (sessions.TryGetValue(sessionId, out RealtimeStreamSession value) && value.ActiveCallbackId == callbackId && sessions.TryRemove(new KeyValuePair<string, RealtimeStreamSession>(sessionId, value)))
		{
			CancelCurrentSwitch(value);
		}
	}

	public bool TryRemoveSession(string sessionId, CHCHelper.WriterInfo outputWriterInfo, out int activeCallbackId, out int activeHandle)
	{
		activeCallbackId = -1;
		activeHandle = -1;
		if (!sessions.TryGetValue(sessionId, out RealtimeStreamSession value))
		{
			return false;
		}
		if (value.OutputWriterInfo != outputWriterInfo)
		{
			return false;
		}
		if (!sessions.TryRemove(new KeyValuePair<string, RealtimeStreamSession>(sessionId, value)))
		{
			return false;
		}
		activeCallbackId = value.ActiveCallbackId;
		activeHandle = value.ActiveHandle;
		CancelCurrentSwitch(value);
		return true;
	}

	public async Task<RealtimeStreamSwitchResult> SwitchAsync(string sessionId, uint targetStreamType, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (string.IsNullOrWhiteSpace(sessionId))
		{
			return new RealtimeStreamSwitchResult
			{
				SessionId = (sessionId ?? string.Empty),
				Status = RealtimeStreamSwitchStatus.Invalid,
				FromStreamType = 0u,
				ToStreamType = targetStreamType,
				Switched = false,
				Noop = false,
				SwitchCostMs = 0L,
				ErrorMessage = "streamSessionId 不能为空"
			};
		}
		if (targetStreamType != 0 && targetStreamType != 1)
		{
			return new RealtimeStreamSwitchResult
			{
				SessionId = sessionId,
				Status = RealtimeStreamSwitchStatus.Invalid,
				FromStreamType = 0u,
				ToStreamType = targetStreamType,
				Switched = false,
				Noop = false,
				SwitchCostMs = 0L,
				ErrorMessage = $"不支持的 streamType:{targetStreamType}"
			};
		}
		if (!sessions.TryGetValue(sessionId, out RealtimeStreamSession session))
		{
			return new RealtimeStreamSwitchResult
			{
				SessionId = sessionId,
				Status = RealtimeStreamSwitchStatus.NotFound,
				FromStreamType = 0u,
				ToStreamType = targetStreamType,
				Switched = false,
				Noop = false,
				SwitchCostMs = 0L,
				ErrorMessage = "会话不存在或已结束"
			};
		}
		using CancellationTokenSource switchCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		CancellationTokenSource cancellationTokenSource = session.ReplaceSwitchCts(switchCts);
		if (cancellationTokenSource != null)
		{
			cancellationTokenSource.Cancel();
			cancellationTokenSource.Dispose();
		}
		bool entered = false;
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			await session.SwitchGate.WaitAsync(cancellationToken);
			entered = true;
			if (!session.IsCurrentSwitchCts(switchCts))
			{
				return BuildResult(sessionId, RealtimeStreamSwitchStatus.Failed, session.ActiveStreamType, targetStreamType, switched: false, noop: false, stopwatch.ElapsedMilliseconds, null, "切换请求已被覆盖");
			}
			if (session.ActiveStreamType == targetStreamType)
			{
				return BuildResult(sessionId, RealtimeStreamSwitchStatus.Success, session.ActiveStreamType, targetStreamType, switched: false, noop: true, stopwatch.ElapsedMilliseconds, null, null);
			}
			return await SwitchCoreAsync(session, targetStreamType, stopwatch, switchCts.Token);
		}
		catch (OperationCanceledException exception)
		{
			logger.LogWarning(exception, "Switch realtime stream cancelled sessionId:{sessionId},target:{target}", sessionId, targetStreamType);
			return BuildResult(sessionId, RealtimeStreamSwitchStatus.Failed, session.ActiveStreamType, targetStreamType, switched: false, noop: false, stopwatch.ElapsedMilliseconds, null, "切换请求已取消");
		}
		finally
		{
			session.ClearSwitchCts(switchCts);
			if (entered)
			{
				session.SwitchGate.Release();
			}
		}
	}

	private async Task<RealtimeStreamSwitchResult> SwitchCoreAsync(RealtimeStreamSession session, uint targetStreamType, Stopwatch stopwatch, CancellationToken cancellationToken)
	{
		int oldHandle = session.ActiveHandle;
		int oldCallbackId = session.ActiveCallbackId;
		uint fromStreamType = session.ActiveStreamType;
		int preheatHandle = -1;
		int preheatCallbackId = -1;
		Pipe preheatPipe = null;
		CancellationTokenSource drainCts = null;
		Task drainTask = null;
		bool switched = false;
		RealtimeStreamSwitchResult result;
		try
		{
			int num = CHCHelper.InitDvrCallback(session.UserId, session.ChannelId, out preheatHandle, delegate(ref CHCNetSDK.NET_DVR_PREVIEWINFO reference)
			{
				reference.dwStreamType = targetStreamType;
			});
			if (num != 0)
			{
				logger.LogWarning("Switch realtime stream preheat init failed sessionId:{sessionId},channelId:{channelId},from:{from},to:{to},errorCode:{errorCode}", session.SessionId, session.ChannelId, fromStreamType, targetStreamType, num);
				result = BuildResult(session.SessionId, RealtimeStreamSwitchStatus.Failed, fromStreamType, targetStreamType, switched: false, noop: false, stopwatch.ElapsedMilliseconds, num, "预热码流失败");
			}
			else
			{
				preheatCallbackId = NextCallbackId();
				preheatPipe = new Pipe();
				TaskCompletionSource<bool> readySource = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
				CHCHelper.WriterInfo info = new CHCHelper.WriterInfo(() =>
				{
					readySource.TrySetResult(result: true);
				}, preheatPipe.Writer, logger);
				if (!CHCHelper.StartRealDataCallBack(preheatCallbackId, preheatHandle, info))
				{
					int num2 = (int)CHCNetSDK.NET_DVR_GetLastError();
					logger.LogWarning("Switch realtime stream preheat callback failed sessionId:{sessionId},channelId:{channelId},from:{from},to:{to},errorCode:{errorCode}", session.SessionId, session.ChannelId, fromStreamType, targetStreamType, num2);
					result = BuildResult(session.SessionId, RealtimeStreamSwitchStatus.Failed, fromStreamType, targetStreamType, switched: false, noop: false, stopwatch.ElapsedMilliseconds, num2, "预热回调注册失败");
				}
				else
				{
					drainCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
					drainTask = DrainPipeAsync(preheatPipe.Reader, drainCts.Token);
					MakeKeyFrame(session, targetStreamType);
					try
					{
						await readySource.Task.WaitAsync(TimeSpan.FromSeconds(10.0), cancellationToken);
					}
					catch (TimeoutException)
					{
						logger.LogWarning("Switch realtime stream timeout sessionId:{sessionId},channelId:{channelId},from:{from},to:{to},costMs:{costMs}", session.SessionId, session.ChannelId, fromStreamType, targetStreamType, stopwatch.ElapsedMilliseconds);
						result = BuildResult(session.SessionId, RealtimeStreamSwitchStatus.Timeout, fromStreamType, targetStreamType, switched: false, noop: false, stopwatch.ElapsedMilliseconds, null, "目标码流未在超时时间内就绪");
						goto end_IL_00b1;
					}
					CHCHelper.RemoveRealDataCallBack(oldCallbackId);
					CHCHelper.SetRealDataCallBackWriter(preheatCallbackId, session.OutputWriterInfo);
					if (!CHCHelper.StopRealPlay(oldCallbackId, oldHandle))
					{
						int num3 = (int)CHCNetSDK.NET_DVR_GetLastError();
						logger.LogWarning("Switch realtime stream stop old handle failed sessionId:{sessionId},channelId:{channelId},from:{from},to:{to},errorCode:{errorCode}", session.SessionId, session.ChannelId, fromStreamType, targetStreamType, num3);
					}
					session.ActiveHandle = preheatHandle;
					session.ActiveCallbackId = preheatCallbackId;
					session.ActiveStreamType = targetStreamType;
					switched = true;
					logger.LogInformation("Switch realtime stream success sessionId:{sessionId},channelId:{channelId},outputType:{outputType},from:{from},to:{to},switchCostMs:{switchCostMs}", session.SessionId, session.ChannelId, session.OutputType, fromStreamType, targetStreamType, stopwatch.ElapsedMilliseconds);
					result = BuildResult(session.SessionId, RealtimeStreamSwitchStatus.Success, fromStreamType, targetStreamType, switched: true, noop: false, stopwatch.ElapsedMilliseconds, null, null);
				}
			}
			end_IL_00b1:;
		}
		catch (OperationCanceledException exception)
		{
			logger.LogWarning(exception, "Switch realtime stream cancelled during switching sessionId:{sessionId},channelId:{channelId},from:{from},to:{to},costMs:{costMs}", session.SessionId, session.ChannelId, fromStreamType, targetStreamType, stopwatch.ElapsedMilliseconds);
			result = BuildResult(session.SessionId, RealtimeStreamSwitchStatus.Failed, fromStreamType, targetStreamType, switched: false, noop: false, stopwatch.ElapsedMilliseconds, null, "切换请求已取消");
		}
		catch (Exception ex2)
		{
			logger.LogError(ex2, "Switch realtime stream fail sessionId:{sessionId},channelId:{channelId},from:{from},to:{to},costMs:{costMs}", session.SessionId, session.ChannelId, fromStreamType, targetStreamType, stopwatch.ElapsedMilliseconds);
			result = BuildResult(session.SessionId, RealtimeStreamSwitchStatus.Failed, fromStreamType, targetStreamType, switched: false, noop: false, stopwatch.ElapsedMilliseconds, null, ex2.Message);
		}
		finally
		{
			if (!switched && preheatCallbackId > 0 && preheatHandle >= 0)
			{
				CHCHelper.StopRealPlay(preheatCallbackId, preheatHandle);
			}
			if (preheatPipe != null)
			{
				await preheatPipe.Writer.CompleteAsync();
			}
			if (drainCts != null)
			{
				drainCts.Cancel();
				drainCts.Dispose();
			}
			if (drainTask != null)
			{
				try
				{
					await drainTask;
				}
				catch (OperationCanceledException)
				{
				}
			}
		}
		return result;
	}

	private void MakeKeyFrame(RealtimeStreamSession session, uint targetStreamType)
	{
		if (!((targetStreamType == 0) ? CHCNetSDK.NET_DVR_MakeKeyFrame(session.UserId, session.ChannelId) : CHCNetSDK.NET_DVR_MakeKeyFrameSub(session.UserId, session.ChannelId)))
		{
			int num = (int)CHCNetSDK.NET_DVR_GetLastError();
			logger.LogDebug("Switch realtime stream request key frame failed sessionId:{sessionId},channelId:{channelId},streamType:{streamType},errorCode:{errorCode}", session.SessionId, session.ChannelId, targetStreamType, num);
		}
	}

	private static async Task DrainPipeAsync(PipeReader reader, CancellationToken cancellationToken)
	{
		try
		{
			ReadResult readResult;
			do
			{
				readResult = await reader.ReadAsync(cancellationToken);
				reader.AdvanceTo(readResult.Buffer.End);
			}
			while (!readResult.IsCompleted);
		}
		finally
		{
			await reader.CompleteAsync();
		}
	}

	private static RealtimeStreamSwitchResult BuildResult(string sessionId, RealtimeStreamSwitchStatus status, uint fromStreamType, uint toStreamType, bool switched, bool noop, long switchCostMs, int? errorCode, string? errorMessage)
	{
		return new RealtimeStreamSwitchResult
		{
			SessionId = sessionId,
			Status = status,
			FromStreamType = fromStreamType,
			ToStreamType = toStreamType,
			Switched = switched,
			Noop = noop,
			SwitchCostMs = switchCostMs,
			ErrorCode = errorCode,
			ErrorMessage = errorMessage
		};
	}

	private static void CancelCurrentSwitch(RealtimeStreamSession session)
	{
		CancellationTokenSource cancellationTokenSource = session.ReplaceSwitchCts(null);
		if (cancellationTokenSource != null)
		{
			cancellationTokenSource.Cancel();
			cancellationTokenSource.Dispose();
		}
	}
}
