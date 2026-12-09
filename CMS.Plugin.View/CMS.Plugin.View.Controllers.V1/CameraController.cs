using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Pipelines;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using CMS.Plugin.View.Services;
using FFMpegCore;
using FFMpegCore.Pipes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NVRCsharpDemo;

namespace CMS.Plugin.View.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/view/[controller]")]
[ApiVersion("1.0")]
public class CameraController : ControllerBase
{
	private const string FfmpegPsPipeInputArgs = "-f mpeg -analyzeduration 100000 -probesize 50000 -fflags nobuffer  -use_wallclock_as_timestamps 1";

	private const string FfmpegPlaybackPipeInputArgs = "-f mpeg -analyzeduration 100000 -probesize 50000 -fflags nobuffer";

	private const double DefaultPlaybackMaxBitrateMbps = 20.0;

	private const uint MinPlaybackRateLimitKbps = 256u;

	private static readonly TimeSpan PlaybackKeepAliveInterval;

	private static readonly TimeSpan PlaybackStatusPollInterval;

	private static readonly PipeOptions PlaybackPipeOptions;

	private readonly ILogger<CameraController> logger;

	private readonly RealtimeStreamSessionManager realtimeStreamSessionManager;

	private readonly PlaybackStreamSessionManager playbackStreamSessionManager;

	private static readonly ConcurrentDictionary<string, HttpClient> clientMap;

	static CameraController()
	{
		PlaybackKeepAliveInterval = TimeSpan.FromSeconds(2.0);
		PlaybackStatusPollInterval = TimeSpan.FromMilliseconds(500.0);
		PlaybackPipeOptions = new PipeOptions(null, null, null, 262144L, 131072L, 16384, useSynchronizationContext: false);
		clientMap = new ConcurrentDictionary<string, HttpClient>();
		GlobalFFOptions.Configure((FFOptions opt) =>
		{
			opt.BinaryFolder = Path.GetDirectoryName(typeof(CameraController).Assembly.Location);
		});
	}

	public CameraController(ILogger<CameraController> logger, RealtimeStreamSessionManager realtimeStreamSessionManager, PlaybackStreamSessionManager playbackStreamSessionManager)
	{
		this.logger = logger;
		this.realtimeStreamSessionManager = realtimeStreamSessionManager;
		this.playbackStreamSessionManager = playbackStreamSessionManager;
	}

	private void ParsePar(out string? userName, out string? password, out string? ip, out ushort? port)
	{
		userName = (Request.Headers.TryGetValue("camera-username", out var value) ? value.ToString() : null);
		password = (Request.Headers.TryGetValue("camera-password", out var value2) ? value2.ToString() : null);
		ip = (Request.Headers.TryGetValue("camera-ip", out var value3) ? value3.ToString() : null);
		port = (ushort.TryParse(Request.Headers["camera-port"], out var result) ? new ushort?(result) : ((ushort?)null));
		if (Request.Query.TryGetValue("camera-username", out var value4))
		{
			userName = value4;
		}
		if (Request.Query.TryGetValue("camera-password", out var value5))
		{
			password = value5;
		}
		if (Request.Query.TryGetValue("camera-ip", out var value6))
		{
			ip = value6;
		}
		if (Request.Query.TryGetValue("camera-port", out var value7) && ushort.TryParse(value7, out var result2))
		{
			port = result2;
		}
	}

	private static (string ContentType, string OutputFormat) GetStreamOutput(RealtimeStreamType type)
	{
		return type switch
		{
			RealtimeStreamType.MpegTs => (ContentType: "video/mp2t", OutputFormat: "mpegts"), 
			RealtimeStreamType.Flv => (ContentType: "video/flv", OutputFormat: "flv"), 
			_ => throw new NotSupportedException(type.ToString()), 
		};
	}

	private Task StartRemuxFromPsPipe(Pipe psPipe, RealtimeStreamType type, bool usePlaybackPacing = false, TimeSpan? outputTimestampOffset = null)
	{
		var (contentType, text) = GetStreamOutput(type);
		ConfigureStreamingResponse(contentType);
		string inputArgs = (usePlaybackPacing ? "-f mpeg -analyzeduration 100000 -probesize 50000 -fflags nobuffer" : "-f mpeg -analyzeduration 100000 -probesize 50000 -fflags nobuffer  -use_wallclock_as_timestamps 1");
		TimeSpan timeSpan = outputTimestampOffset.GetValueOrDefault();
		if (timeSpan < TimeSpan.Zero)
		{
			timeSpan = TimeSpan.Zero;
		}
		string outputArgs = "-c copy -f " + text + " -muxdelay 0 -muxpreload 0 -flush_packets 1 -tune zerolatency -output_ts_offset " + timeSpan.TotalSeconds.ToString("0.###", CultureInfo.InvariantCulture);
		return FFMpegArguments.FromPipeInput(new StreamPipeSource(psPipe.Reader.AsStream()), (FFMpegArgumentOptions options) =>
		{
			options.WithCustomArgument(inputArgs);
		}).OutputToPipe(new StreamPipeSink(Response.Body), (FFMpegArgumentOptions options) =>
		{
			options.WithCustomArgument(outputArgs);
		}).CancellableThrough(HttpContext.RequestAborted)
			.ProcessAsynchronously();
	}

	private void ConfigureStreamingResponse(string contentType)
	{
		Response.ContentType = contentType;
		Response.Headers.CacheControl = "no-store, no-cache, max-age=0, no-transform";
		Response.Headers.Pragma = "no-cache";
		Response.Headers.Expires = "0";
		Response.Headers["X-Accel-Buffering"] = "no";
	}

	private static Pipe CreatePlaybackPipe()
	{
		return new Pipe(PlaybackPipeOptions);
	}

	private static bool TryResolvePlaybackBitrate(double? maxBitrateMbps, out double resolvedBitrateMbps, out uint resolvedBitrateKbps, out string? validationError)
	{
		resolvedBitrateMbps = maxBitrateMbps ?? 20.0;
		resolvedBitrateKbps = 0u;
		validationError = null;
		if (!double.IsFinite(resolvedBitrateMbps) || resolvedBitrateMbps <= 0.0)
		{
			validationError = "maxBitrateMbps 必须是大于 0 的有限数值";
			return false;
		}
		double num = Math.Round(resolvedBitrateMbps * 1000.0, MidpointRounding.AwayFromZero);
		if (num < 256.0)
		{
			validationError = $"maxBitrateMbps 换算后的速率不能低于 {256u} kbps";
			return false;
		}
		if (num > 2147483647.0)
		{
			validationError = "maxBitrateMbps 换算后的速率超出支持范围";
			return false;
		}
		resolvedBitrateKbps = (uint)num;
		return true;
	}

	private async Task<PlaybackStreamStopReason> WaitForPlaybackToFinishAsync(int handle, DateTime endTime, string? streamSessionId, Task ffmpegTask)
	{
		DateTime nextKeepAliveAtUtc = DateTime.UtcNow + PlaybackKeepAliveInterval;
		int? lastObservedPlaybackPos = null;
		while (!HttpContext.RequestAborted.IsCancellationRequested && !ffmpegTask.IsCompleted)
		{
			DateTime utcNow = DateTime.UtcNow;
			if (utcNow >= nextKeepAliveAtUtc)
			{
				uint num = CHCHelper.KeepPlayBackAlive(handle);
				if (num != 0)
				{
					logger.LogDebug("Keep playback alive failed handle:{handle},errorCode:{errorCode}", handle, num);
				}
				nextKeepAliveAtUtc = utcNow + PlaybackKeepAliveInterval;
			}
			if (CHCHelper.TryGetPlayBackException(handle, out var exceptionInfo))
			{
				logger.LogWarning("History playback stopping, reason:sdk_exception, sessionId:{sessionId}, handle:{handle}, exceptionType:{exceptionType}, errorCode:{errorCode}, playbackPos:{playbackPos}, endTime:{endTime}", streamSessionId, handle, exceptionInfo.ExceptionType, exceptionInfo.ErrorCode, lastObservedPlaybackPos, endTime);
				throw new Exception($"Playback exception, type={exceptionInfo.ExceptionType}, error code={exceptionInfo.ErrorCode}");
			}
			if (CHCHelper.TryGetPlayBackPos(handle, out var pos) == 0)
			{
				lastObservedPlaybackPos = pos;
				if (pos == 200)
				{
					logger.LogWarning("History playback stopping, reason:playback_pos_error, handle:{handle}, playbackPos:{playbackPos}, endTime:{endTime}", handle, pos, endTime);
					throw new Exception("Playback position reported an error state");
				}
				if (pos >= 100)
				{
					logger.LogInformation("History playback stopping, reason:playback_pos_completed, sessionId:{sessionId}, handle:{handle}, playbackPos:{playbackPos}, endTime:{endTime}", streamSessionId, handle, pos, endTime);
					return PlaybackStreamStopReason.PlaybackCompleted;
				}
			}
			try
			{
				await Task.Delay(PlaybackStatusPollInterval, HttpContext.RequestAborted);
			}
			catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
			{
				return PlaybackStreamStopReason.RequestAborted;
			}
		}
		if (HttpContext.RequestAborted.IsCancellationRequested)
		{
			return PlaybackStreamStopReason.RequestAborted;
		}
		logger.LogInformation("History playback stopping, reason:ffmpeg_completed, sessionId:{sessionId}, handle:{handle}, playbackPos:{playbackPos}, endTime:{endTime}, ffmpegTaskStatus:{ffmpegTaskStatus}", streamSessionId, handle, lastObservedPlaybackPos, endTime, ffmpegTask.Status);
		return PlaybackStreamStopReason.FfmpegCompleted;
	}

	private void TrySavePlaybackProgress(PlaybackStreamSession? playbackSession, string? streamSessionId, uint channelId, int handle, RealtimeStreamType type)
	{
		if (playbackSession != null)
		{
			if (!CHCHelper.TryGetPlaybackFrameTime(handle, out var playbackTime))
			{
				logger.LogInformation("History playback progress unavailable sessionId:{sessionId}, channelId:{channelId}, handle:{handle}, outputType:{outputType}, reason:{reason}", streamSessionId, channelId, handle, type, "es_callback_not_ready");
			}
			else
			{
				playbackStreamSessionManager.MarkProgress(playbackSession, playbackTime);
				logger.LogInformation("History playback progress saved sessionId:{sessionId}, channelId:{channelId}, handle:{handle}, outputType:{outputType}, nextPlaybackStartTime:{nextPlaybackStartTime}, source:{source}", streamSessionId, channelId, handle, type, playbackTime, "es_callback");
			}
		}
	}

	private async Task ProcessPlaybackStream(RealtimeStreamType type, uint channelId, DateTime? startTime, DateTime? endTime, string? streamSessionId, double? maxBitrateMbps)
	{
		if (!startTime.HasValue || !endTime.HasValue)
		{
			Response.StatusCode = 400;
			await Response.WriteAsync("startTime 和 endTime 不能为空");
			return;
		}
		if (endTime.Value <= startTime.Value)
		{
			Response.StatusCode = 400;
			await Response.WriteAsync("endTime 必须大于 startTime");
			return;
		}
		if (!TryResolvePlaybackBitrate(maxBitrateMbps, out double requestedBitrateMbps, out uint requestedBitrateKbps, out string validationError))
		{
			Response.StatusCode = 400;
			await Response.WriteAsync(validationError ?? "maxBitrateMbps 无效");
			return;
		}
		ParsePar(out string userName, out string pwd, out string ip, out ushort? port);
		if (userName == null || ip == null)
		{
			Response.StatusCode = 400;
			await Response.WriteAsync("登录失败");
			return;
		}
		PlaybackStreamSession playbackSession = null;
		bool playbackSessionGateHeld = false;
		DateTime playbackStartTime = startTime.Value;
		bool createdNewPlaybackSession = false;
		if (!string.IsNullOrWhiteSpace(streamSessionId))
		{
			PlaybackStreamSessionRequest request = new PlaybackStreamSessionRequest
			{
				SessionId = streamSessionId,
				CameraUserName = userName,
				CameraIp = ip,
				CameraPort = (port ?? 8000),
				ChannelId = channelId,
				StartTime = startTime.Value,
				EndTime = endTime.Value
			};
			if (!playbackStreamSessionManager.TryGetOrAddSession(request, out playbackSession, out createdNewPlaybackSession, out string validationError2))
			{
				Response.StatusCode = 400;
				await Response.WriteAsync(validationError2 ?? "streamSessionId 无效");
				return;
			}
			try
			{
				await playbackSession.Gate.WaitAsync(HttpContext.RequestAborted);
				playbackSessionGateHeld = true;
			}
			catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
			{
				return;
			}
			playbackStartTime = playbackSession.NextPlaybackStartTime;
			logger.LogInformation("History playback progress session resolved sessionId:{sessionId}, channelId:{channelId}, requestStartTime:{requestStartTime}, playbackStartTime:{playbackStartTime}, endTime:{endTime}, sessionCreated:{sessionCreated}", streamSessionId, channelId, startTime, playbackStartTime, endTime, createdNewPlaybackSession);
		}
		int userId = -1;
		try
		{
			if (CHCHelper.Login(userName, out userId, out var _, pwd ?? string.Empty, ip, port ?? 8000) != 0)
			{
				Response.StatusCode = 400;
				await Response.WriteAsync("登录失败");
				return;
			}
			int handle;
			try
			{
				handle = CHCHelper.CreatePlayBackByTimeHandle(userId, channelId, playbackStartTime, endTime);
			}
			catch (Exception ex2)
			{
				logger.LogError(ex2, "Init playback fail sessionId:{sessionId}, channelId:{channelId}, playbackStartTime:{playbackStartTime}, endTime:{endTime}", streamSessionId, channelId, playbackStartTime, endTime);
				Response.StatusCode = 400;
				await Response.WriteAsync("设置回放流失败 " + ex2.Message);
				return;
			}
			Pipe playbackPsPipe = null;
			Task ffmpegTask = null;
			bool callbackRegistered = false;
			bool shouldPreservePlaybackProgress = false;
			bool shouldRemovePlaybackSession = false;
			string removePlaybackSessionReason = string.Empty;
			TimeSpan timeSpan = playbackStartTime - startTime.Value;
			if (timeSpan < TimeSpan.Zero)
			{
				timeSpan = TimeSpan.Zero;
			}
			try
			{
				try
				{
					logger.LogInformation("History playback request started sessionId:{sessionId}, userId:{userId}, channelId:{channelId}, handle:{handle}, outputType:{outputType}, requestStartTime:{requestStartTime}, playbackStartTime:{playbackStartTime}, endTime:{endTime}, timelineOffset:{timelineOffset}, sessionCreated:{sessionCreated}, requestedBitrateMbps:{requestedBitrateMbps}, requestedBitrateKbps:{requestedBitrateKbps}", streamSessionId, userId, channelId, handle, type, startTime, playbackStartTime, endTime, timeSpan, createdNewPlaybackSession, requestedBitrateMbps, requestedBitrateKbps);
					playbackPsPipe = CreatePlaybackPipe();
					if (!CHCHelper.StartPlaybackCallback(handle, new CHCHelper.WriterInfo(playbackPsPipe.Writer, logger)))
					{
						int num2 = (int)CHCNetSDK.NET_DVR_GetLastError();
						logger.LogWarning("History playback callback register failed sessionId:{sessionId}, userId:{userId}, channelId:{channelId}, handle:{handle}, outputType:{outputType}, errorCode:{errorCode}", streamSessionId, userId, channelId, handle, type, num2);
						Response.StatusCode = 400;
						await Response.WriteAsync("设置回放流失败");
						goto end_IL_07f2;
					}
					callbackRegistered = true;
					try
					{
						CHCHelper.StartPlayBack(handle);
					}
					catch (Exception ex3)
					{
						logger.LogError(ex3, "Start playback fail sessionId:{sessionId}, channelId:{channelId}, handle:{handle}, playbackStartTime:{playbackStartTime}, endTime:{endTime}", streamSessionId, channelId, handle, playbackStartTime, endTime);
						Response.StatusCode = 400;
						await Response.WriteAsync("启动回放流失败 " + ex3.Message);
						goto end_IL_07f2;
					}
					if (CHCHelper.TrySetPlayBackSpeedKbps(handle, requestedBitrateKbps, out var errorCode))
					{
						logger.LogInformation("History playback rate limit applied sessionId:{sessionId}, userId:{userId}, channelId:{channelId}, handle:{handle}, outputType:{outputType}, requestedBitrateMbps:{requestedBitrateMbps}, requestedBitrateKbps:{requestedBitrateKbps}, rateLimitApplied:{rateLimitApplied}", streamSessionId, userId, channelId, handle, type, requestedBitrateMbps, requestedBitrateKbps, true);
					}
					else
					{
						logger.LogWarning("History playback rate limit apply failed sessionId:{sessionId}, userId:{userId}, channelId:{channelId}, handle:{handle}, outputType:{outputType}, requestedBitrateMbps:{requestedBitrateMbps}, requestedBitrateKbps:{requestedBitrateKbps}, rateLimitApplied:{rateLimitApplied}, errorCode:{errorCode}", streamSessionId, userId, channelId, handle, type, requestedBitrateMbps, requestedBitrateKbps, false, errorCode);
					}
					ffmpegTask = StartRemuxFromPsPipe(playbackPsPipe, type, usePlaybackPacing: true, timeSpan);
					switch (await WaitForPlaybackToFinishAsync(handle, endTime.Value, streamSessionId, ffmpegTask))
					{
					case PlaybackStreamStopReason.RequestAborted:
						shouldPreservePlaybackProgress = playbackSession != null;
						logger.LogInformation("History playback stopping, reason:request_aborted, sessionId:{sessionId}, userId:{userId}, channelId:{channelId}, handle:{handle}, outputType:{outputType}, requestStartTime:{requestStartTime}, playbackStartTime:{playbackStartTime}, endTime:{endTime}", streamSessionId, userId, channelId, handle, type, startTime, playbackStartTime, endTime);
						break;
					case PlaybackStreamStopReason.PlaybackCompleted:
						shouldRemovePlaybackSession = playbackSession != null;
						removePlaybackSessionReason = "playback_completed";
						break;
					case PlaybackStreamStopReason.FfmpegCompleted:
						shouldPreservePlaybackProgress = playbackSession != null;
						break;
					}
					goto end_IL_07d7;
					end_IL_07f2:;
				}
				catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
				{
					shouldPreservePlaybackProgress = playbackSession != null;
					logger.LogInformation("History playback stopping, reason:request_aborted, sessionId:{sessionId}, userId:{userId}, channelId:{channelId}, handle:{handle}, outputType:{outputType}, requestStartTime:{requestStartTime}, playbackStartTime:{playbackStartTime}, endTime:{endTime}", streamSessionId, userId, channelId, handle, type, startTime, playbackStartTime, endTime);
					goto end_IL_07d7;
				}
				catch (Exception ex5)
				{
					shouldPreservePlaybackProgress = playbackSession != null;
					logger.LogError(ex5, "History playback stopping, reason:unexpected_failure, sessionId:{sessionId}, userId:{userId}, channelId:{channelId}, handle:{handle}, outputType:{outputType}, requestStartTime:{requestStartTime}, playbackStartTime:{playbackStartTime}, endTime:{endTime}, error:{error}", streamSessionId, userId, channelId, handle, type, startTime, playbackStartTime, endTime, ex5.Message);
					goto end_IL_07d7;
				}
				return;
				end_IL_07d7:;
			}
			finally
			{
				if (shouldRemovePlaybackSession)
				{
					playbackStreamSessionManager.RemoveSession(playbackSession, removePlaybackSessionReason);
				}
				else if (shouldPreservePlaybackProgress)
				{
					TrySavePlaybackProgress(playbackSession, streamSessionId, channelId, handle, type);
				}
				if (playbackPsPipe != null)
				{
					if (callbackRegistered)
					{
						CHCHelper.RemovePlaybackCallback(handle);
					}
					logger.LogInformation("History playback request cleanup sessionId:{sessionId}, userId:{userId}, channelId:{channelId}, handle:{handle}, outputType:{outputType}", streamSessionId, userId, channelId, handle, type);
					await playbackPsPipe.Writer.CompleteAsync();
				}
				if (ffmpegTask != null)
				{
					try
					{
						await ffmpegTask;
					}
					catch (OperationCanceledException)
					{
					}
					catch (ObjectDisposedException exception) when (HttpContext.RequestAborted.IsCancellationRequested)
					{
						logger.LogDebug(exception, "History playback ffmpeg cleanup after request aborted sessionId:{sessionId}, channelId:{channelId}, handle:{handle}, outputType:{outputType}", streamSessionId, channelId, handle, type);
					}
					catch (Exception ex7)
					{
						logger.LogError(ex7, "Error:{error}", ex7.Message);
					}
				}
				if (playbackPsPipe != null)
				{
					await playbackPsPipe.Reader.CompleteAsync();
				}
				if (!CHCHelper.FreePlayBack(userId, handle))
				{
					int num3 = (int)CHCNetSDK.NET_DVR_GetLastError();
					logger.LogWarning("History playback cleanup failed sessionId:{sessionId}, userId:{userId}, channelId:{channelId}, handle:{handle}, outputType:{outputType}, errorCode:{errorCode}", streamSessionId, userId, channelId, handle, type, num3);
				}
				logger.LogInformation("History playback request released sessionId:{sessionId}, userId:{userId}, channelId:{channelId}, handle:{handle}, outputType:{outputType}", streamSessionId, userId, channelId, handle, type);
			}
		}
		finally
		{
			if (userId >= 0)
			{
				CHCHelper.Logout(userId);
			}
			if (playbackSessionGateHeld)
			{
				playbackSession.Gate.Release();
			}
		}
	}

	[HttpGet("/api/v1/camera/isapi/proxy")]
	[HttpPost("/api/v1/camera/isapi/proxy")]
	[HttpPut("/api/v1/camera/isapi/proxy")]
	[HttpDelete("/api/v1/camera/isapi/proxy")]
	public async Task IsApiProxy([FromQuery] string url)
	{
		HttpContext ctx = HttpContext;
		string user = ctx.Request.Headers["camera-username"].ToString();
		string pwd = ctx.Request.Headers["camera-password"].ToString();
		HttpMethod httpMethod = new HttpMethod(ctx.Request.Method.ToUpper());
		string key = user + ":" + pwd;
		HttpClient client = clientMap.GetOrAdd(key, (string _) => CreateClient(new NetworkCredential(user, pwd)));
		using HttpRequestMessage msg = new HttpRequestMessage(httpMethod, url);
		if (httpMethod == HttpMethod.Post || httpMethod == HttpMethod.Put)
		{
			msg.Content = new StringContent(await new StreamReader(ctx.Request.Body).ReadToEndAsync());
		}
		using HttpResponseMessage response = await client.SendAsync(msg, HttpCompletionOption.ResponseHeadersRead);
		foreach (KeyValuePair<string, IEnumerable<string>> header in response.Headers)
		{
			ctx.Response.Headers[header.Key] = string.Join(",", header.Value);
		}
		ctx.Response.StatusCode = (int)response.StatusCode;
		await response.Content.CopyToAsync(ctx.Response.Body);
		await ctx.Response.Body.FlushAsync();
		await ctx.Response.CompleteAsync();
	}

	private static HttpClient CreateClient(ICredentials credentials)
	{
		return new HttpClient(new HttpClientHandler
		{
			ClientCertificateOptions = ClientCertificateOption.Manual,
			ServerCertificateCustomValidationCallback = (HttpRequestMessage httpRequestMessage, X509Certificate2? cert, X509Chain? certChain, SslPolicyErrors policyErrors) => true,
			AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate | DecompressionMethods.Brotli),
			Credentials = credentials
		});
	}

	[HttpGet("channelinfo")]
	public IActionResult GetChannelInfo()
	{
		ParsePar(out string userName, out string password, out string ip, out ushort? port);
		int num = CHCHelper.Login(userName, out var userId, out var dvrInfo, password ?? string.Empty, ip, port ?? 8000);
		if (num != 0)
		{
			return BadRequest($"登录失败 {num}");
		}
		try
		{
			CHCHelper.ChannelInfo channelInfo = CHCHelper.GetChannelInfo(userId, dvrInfo, out var _);
			return Ok(channelInfo);
		}
		finally
		{
			CHCHelper.Logout(userId);
		}
	}

	[HttpGet("searchbytime")]
	public async Task<IActionResult> SearchByTime([FromQuery] int channelId, [FromQuery] DateTime startTime, [FromQuery] DateTime endTime)
	{
		ParsePar(out string userName, out string password, out string ip, out ushort? port);
		int res = CHCHelper.Login(userName, out var userId, out var _, password ?? string.Empty, ip, port ?? 8000);
		if (res != 0)
		{
			await Response.WriteAsync("登录失败" + res);
			return BadRequest("登录失败" + res);
		}
		try
		{
			uint num = CHCHelper.SerachByTime(userId, channelId, startTime, endTime, out List<CHCHelper.VideoSearchResult> results);
			if (num != 0)
			{
				logger.LogError("Search result fail {0}", num);
				return Ok("搜索失败" + num);
			}
			return Ok(results);
		}
		finally
		{
			CHCHelper.Logout(userId);
		}
	}

	[HttpGet("stream/playbackbytimeflv")]
	[HttpGet("stream/historyflv")]
	public Task PlayBackByTimeFlv(uint channelId, [FromQuery] DateTime? startTime = null, [FromQuery] DateTime? endTime = null, [FromQuery] string? streamSessionId = null, [FromQuery] double? maxBitrateMbps = null)
	{
		return ProcessPlaybackStream(RealtimeStreamType.Flv, channelId, startTime, endTime, streamSessionId, maxBitrateMbps);
	}

	[HttpGet("stream/playbackbytimets")]
	[HttpGet("stream/historyts")]
	public Task PlayBackByTimeTs(uint channelId, [FromQuery] DateTime? startTime = null, [FromQuery] DateTime? endTime = null, [FromQuery] string? streamSessionId = null, [FromQuery] double? maxBitrateMbps = null)
	{
		return ProcessPlaybackStream(RealtimeStreamType.MpegTs, channelId, startTime, endTime, streamSessionId, maxBitrateMbps);
	}

	[HttpGet("stream/realtimets")]
	public Task RealtimeTs(int channelId, [FromQuery] CameraStreamType streamType = CameraStreamType.Sub, [FromQuery] string? streamSessionId = null)
	{
		return ProcessRealtimeStream(channelId, RealtimeStreamType.MpegTs, streamType, streamSessionId);
	}

	[HttpGet("stream/realtimeflv")]
	public Task RealtimeFlv(int channelId, [FromQuery] CameraStreamType streamType = CameraStreamType.Sub, [FromQuery] string? streamSessionId = null)
	{
		return ProcessRealtimeStream(channelId, RealtimeStreamType.Flv, streamType, streamSessionId);
	}

	[HttpPost("stream/realtime/switch")]
	public async Task<IActionResult> SwitchRealtimeStream([FromBody] SwitchRealtimeStreamRequest request)
	{
		if (request == null || string.IsNullOrWhiteSpace(request.StreamSessionId))
		{
			return BadRequest("streamSessionId 不能为空");
		}
		RealtimeStreamSwitchResult realtimeStreamSwitchResult = await realtimeStreamSessionManager.SwitchAsync(request.StreamSessionId, (uint)request.StreamType, HttpContext.RequestAborted);
		return realtimeStreamSwitchResult.Status switch
		{
			RealtimeStreamSwitchStatus.Success => (IActionResult)Ok(new SwitchRealtimeStreamResponse
			{
				SessionId = realtimeStreamSwitchResult.SessionId,
				FromStreamType = ConvertStreamType(realtimeStreamSwitchResult.FromStreamType),
				ToStreamType = ConvertStreamType(realtimeStreamSwitchResult.ToStreamType),
				Switched = realtimeStreamSwitchResult.Switched,
				Noop = realtimeStreamSwitchResult.Noop
			}), 
			RealtimeStreamSwitchStatus.NotFound => NotFound(realtimeStreamSwitchResult.ErrorMessage ?? "会话不存在或已结束"), 
			RealtimeStreamSwitchStatus.Timeout => StatusCode(504, realtimeStreamSwitchResult.ErrorMessage ?? "目标码流未就绪"), 
			RealtimeStreamSwitchStatus.Invalid => BadRequest(realtimeStreamSwitchResult.ErrorMessage ?? "参数错误"), 
			_ => BadRequest(realtimeStreamSwitchResult.ErrorMessage ?? "切换失败"), 
		};
	}

	private async Task ProcessRealtimeStream(int channelId, RealtimeStreamType type, CameraStreamType streamType, string? streamSessionId)
	{
		ParsePar(out string userName, out string password, out string ip, out ushort? port);
		if (userName == null || ip == null)
		{
			Response.StatusCode = 400;
			await Response.WriteAsync("登录失败");
			return;
		}
		if (CHCHelper.Login(userName, out var userId, out var _, password ?? string.Empty, ip, port ?? 8000) != 0)
		{
			Response.StatusCode = 400;
			await Response.WriteAsync("登录失败");
			return;
		}
		try
		{
			int num = CHCHelper.InitDvrCallback(userId, channelId, out var streamId, delegate(ref CHCNetSDK.NET_DVR_PREVIEWINFO info)
			{
				info.dwStreamType = (uint)streamType;
			});
			if (num != 0)
			{
				Response.StatusCode = 400;
				await Response.WriteAsync($"设置实时流失败 {num}");
				return;
			}
			int callbackId = realtimeStreamSessionManager.NextCallbackId();
			Pipe realtimePsPipe = new Pipe();
			CHCHelper.WriterInfo outputWriterInfo = new CHCHelper.WriterInfo(realtimePsPipe.Writer, logger);
			try
			{
				if (!CHCHelper.StartRealDataCallBack(callbackId, streamId, outputWriterInfo))
				{
					Response.StatusCode = 400;
					await Response.WriteAsync("设置实时流失败");
					return;
				}
				if (!string.IsNullOrWhiteSpace(streamSessionId))
				{
					realtimeStreamSessionManager.RegisterSession(new RealtimeStreamSessionRegistration
					{
						SessionId = streamSessionId,
						UserId = userId,
						ChannelId = channelId,
						ActiveHandle = streamId,
						ActiveCallbackId = callbackId,
						ActiveStreamType = (uint)streamType,
						OutputType = type.ToString(),
						OutputWriterInfo = outputWriterInfo
					});
				}
				try
				{
					await StartRemuxFromPsPipe(realtimePsPipe, type);
				}
				catch (OperationCanceledException)
				{
					logger.LogInformation("Cancel realtime stream");
				}
				catch (Exception ex2)
				{
					logger.LogError(ex2, "Error:{error}", ex2.Message);
				}
			}
			finally
			{
				int num2 = callbackId;
				int num3 = streamId;
				if (!string.IsNullOrWhiteSpace(streamSessionId))
				{
					if (realtimeStreamSessionManager.TryRemoveSession(streamSessionId, outputWriterInfo, out var activeCallbackId, out var activeHandle))
					{
						num2 = activeCallbackId;
						num3 = activeHandle;
					}
					else
					{
						realtimeStreamSessionManager.RemoveSession(streamSessionId, callbackId);
					}
				}
				CHCHelper.StopRealPlay(num2, num3);
				if (num2 != callbackId || num3 != streamId)
				{
					CHCHelper.StopRealPlay(callbackId, streamId);
				}
				await realtimePsPipe.Writer.CompleteAsync();
				await realtimePsPipe.Reader.CompleteAsync();
			}
		}
		finally
		{
			CHCHelper.Logout(userId);
		}
	}

	private static CameraStreamType ConvertStreamType(uint streamType)
	{
		if (streamType != 0)
		{
			return CameraStreamType.Sub;
		}
		return CameraStreamType.Main;
	}
}
