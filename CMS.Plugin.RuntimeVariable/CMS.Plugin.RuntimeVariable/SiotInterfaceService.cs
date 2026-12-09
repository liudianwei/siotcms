using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using CMS.Unit.RuntimeValue;
using CMS.Unit.RuntimeValue.Internals;
using Grpc.Core;
using Grpc.Net.Client;
using Microsoft.Extensions.Logging;
using SIOT.API;
using SYC.SIOT.Client;
using SYC.SIOT.Client.Model;

namespace CMS.Plugin.RuntimeVariable;

public class SiotInterfaceService : IDisposable, ISiotRemote
{
	internal readonly struct SIOTRequestBox<TRequest, TResponse>(TraceInfo<TResponse> traceInfo, TRequest request, Activity? activity)
	{
		public TraceInfo<TResponse> TraceInfo { get; } = traceInfo;

		public TRequest Request { get; } = request;

		public Activity? Activity { get; } = activity;
	}

	private readonly TraceIdAsyncMachine<string, SIOTWriteResponse> writeMachine;

	private readonly TraceIdAsyncMachine<string, SIOTReadResponse> readMachine;

	private readonly TraceIdAsyncMachine<string, SIOTReadextResponse> readextMachine;

	private CancellationTokenSource tokenSource;

	private AsyncDuplexStreamingCall<SIOTWriteRequest, SIOTWriteResponse> writeStream;

	private AsyncDuplexStreamingCall<SIOTReadRequest, SIOTReadResponse> readStream;

	private AsyncDuplexStreamingCall<SIOTReadextRequest, SIOTReadextResponse> readextStream;

	private readonly Channel<SIOTRequestBox<SIOTWriteRequest, SIOTWriteResponse>> writeChannel;

	private readonly Channel<SIOTRequestBox<SIOTReadRequest, SIOTReadResponse>> readChannel;

	private readonly Channel<SIOTRequestBox<SIOTReadextRequest, SIOTReadextResponse>> readextChannel;

	private int isInited;

	public GrpcChannel Channel { get; }

	public ILogger<SiotInterfaceService> Logger { get; }

	public SIOTInterface.SIOTInterfaceClient Client { get; }

	public TimeSpan Timeout { get; set; } = TimeSpan.FromMinutes(1.0);

	public SiotInterfaceService(GrpcChannel channel, ILogger<SiotInterfaceService> logger)
	{
		Channel = channel;
		Logger = logger;
		Client = new SIOTInterface.SIOTInterfaceClient(channel);
		writeMachine = new TraceIdAsyncMachine<string, SIOTWriteResponse>();
		readMachine = new TraceIdAsyncMachine<string, SIOTReadResponse>();
		readextMachine = new TraceIdAsyncMachine<string, SIOTReadextResponse>();
		writeChannel = System.Threading.Channels.Channel.CreateUnbounded<SIOTRequestBox<SIOTWriteRequest, SIOTWriteResponse>>(new UnboundedChannelOptions
		{
			SingleReader = true
		});
		readChannel = System.Threading.Channels.Channel.CreateUnbounded<SIOTRequestBox<SIOTReadRequest, SIOTReadResponse>>(new UnboundedChannelOptions
		{
			SingleReader = true
		});
		readextChannel = System.Threading.Channels.Channel.CreateUnbounded<SIOTRequestBox<SIOTReadextRequest, SIOTReadextResponse>>(new UnboundedChannelOptions
		{
			SingleReader = true
		});
	}

	public async Task<SIOTWriteResponse> WriteAsync(SIOTWriteRequest request)
	{
		Activity activity = Activity.Current;
		Logger.LogTrace("Write is begin with traceId:{trace} data:{datas}", request.TraceId, request.TagDatas);
		using TraceInfo<SIOTWriteResponse> source = writeMachine.Add(request.TraceId, activity, Timeout);
		activity?.SetTag("timeoutMS", Timeout.TotalMilliseconds);
		await writeChannel.Writer.WriteAsync(new SIOTRequestBox<SIOTWriteRequest, SIOTWriteResponse>(source, request, activity));
		Logger.LogTrace("Read end write to stream traceId:{trace} data:{datas}", request.TraceId, request.TagDatas);
		try
		{
			return await source.ResultChannel.Reader.ReadAsync(source.CancellationTokenSource.Token);
		}
		catch (Exception ex)
		{
			if (activity != null)
			{
				ActivityTagsCollection tags = new ActivityTagsCollection(new KeyValuePair<string, object>[1]
				{
					new KeyValuePair<string, object>("exceptions", ex.ToString())
				});
				activity.AddEvent(new ActivityEvent("Fail", default, tags));
			}
			activity?.SetStatus(ActivityStatusCode.Error);
			RuntimeValueEventSource.Instance.IncrementTotalWriteFail(1L);
			Logger.LogWarning(ex, "Write is begin with traceId:{trace} data:{datas}", request.TraceId, request.TagDatas);
			throw;
		}
	}

	public async Task<SIOTReadResponse> ReadAsync(SIOTReadRequest request)
	{
		Activity current = Activity.Current;
		Logger.LogTrace("Read is begin with traceId:{trace} data:{datas}", request.TraceId, request.TagNames);
		using TraceInfo<SIOTReadResponse> source = readMachine.Add(request.TraceId, current, Timeout);
		current?.SetTag("timeoutMS", Timeout.TotalMilliseconds);
		await readChannel.Writer.WriteAsync(new SIOTRequestBox<SIOTReadRequest, SIOTReadResponse>(source, request, current));
		Logger.LogTrace("Read end write to stream traceId:{trace} data:{datas}", request.TraceId, request.TagNames);
		try
		{
			return await source.ResultChannel.Reader.ReadAsync(source.CancellationTokenSource.Token);
		}
		catch (Exception exception)
		{
			Logger.LogError(exception, "Read end write to stream traceId:{trace} data:{datas}", request.TraceId, request.TagNames);
			RuntimeValueEventSource.Instance.IncrementTotalReadFail(1L);
			throw;
		}
	}

	public async Task<SIOTReadextResponse> ReadextAsync(SIOTReadextRequest request)
	{
		using Activity activity = RuntimeValueActivitySource.ReadextTagSource.StartActivity("CMS.RuntimeVariable.Readext");
		activity?.SetTag("timeoutMS", Timeout.TotalMilliseconds);
		Logger.LogTrace("Readext is begin with traceId:{trace} sessionId:{sessionId} datas:{datas}", request.TraceId, request.Sessionid, request.TagNames);
		using TraceInfo<SIOTReadextResponse> source = readextMachine.Add(request.TraceId, activity, Timeout);
		await readextChannel.Writer.WriteAsync(new SIOTRequestBox<SIOTReadextRequest, SIOTReadextResponse>(source, request, activity));
		Logger.LogTrace("Readext end write to stream traceId:{trace} sessionId:{sessionId} datas:{datas}", request.TraceId, request.Sessionid, request.TagNames);
		try
		{
			return await source.ResultChannel.Reader.ReadAsync(source.CancellationTokenSource.Token);
		}
		catch (Exception exception)
		{
			Logger.LogWarning(exception, "Readext end write to stream traceId:{trace} sessionId:{sessionId} datas:{datas}", request.TraceId, request.Sessionid, request.TagNames);
			RuntimeValueEventSource.Instance.IncrementTotalReadExFail(1L);
			throw;
		}
	}

	private async Task LoopReadextAsync(object? state)
	{
		Logger.LogTrace("Begin readext loop");
		while (!tokenSource.IsCancellationRequested)
		{
			if (readextStream.ResponseHeadersAsync.IsCompleted)
			{
				readextStream = Client.Readext();
			}
			AsyncDuplexStreamingCall<SIOTReadextRequest, SIOTReadextResponse> stream = readextStream;
			try
			{
				if (Channel.State != ConnectivityState.Ready)
				{
					await Task.Delay(1000);
					continue;
				}
				Logger.LogTrace("Begin readext loop inner with state {state}", Channel.State);
				while (await stream.ResponseStream.MoveNext(tokenSource.Token))
				{
					SIOTReadextResponse current = stream.ResponseStream.Current;
					Logger.LogTrace("Receiving readext {data}", current.TraceId);
					bool flag = readextMachine.TryComplate(stream.ResponseStream.Current.TraceId, current);
					Logger.LogTrace("Received readext {data} {res} {count}", current, flag, readextMachine.MapCount);
				}
			}
			catch (Exception exception)
			{
				if (!tokenSource.IsCancellationRequested)
				{
					Logger.LogWarning(exception, "LoopReadextAsync");
				}
				readextMachine.SetAllCancel();
				readextMachine.Clear();
				await Task.Delay(500);
			}
		}
	}

	private async Task LoopReadAsync(object? state)
	{
		Logger.LogTrace("Begin read loop");
		while (!tokenSource.IsCancellationRequested)
		{
			if (readStream.ResponseHeadersAsync.IsCompleted)
			{
				readStream = Client.Read();
			}
			AsyncDuplexStreamingCall<SIOTReadRequest, SIOTReadResponse> stream = readStream;
			try
			{
				if (Channel.State != ConnectivityState.Ready)
				{
					await Task.Delay(1000);
					continue;
				}
				Logger.LogTrace("Begin read loop inner with state {state}", Channel.State);
				while (await stream.ResponseStream.MoveNext(tokenSource.Token))
				{
					SIOTReadResponse current = stream.ResponseStream.Current;
					Logger.LogTrace("Receiving read {data}", current.TraceId);
					bool flag = readMachine.TryComplate(current.TraceId, current);
					Logger.LogTrace("Received read {data} {res} less {count}", current, flag, readMachine.MapCount);
				}
			}
			catch (Exception exception)
			{
				if (!tokenSource.IsCancellationRequested)
				{
					Logger.LogWarning(exception, "LoopReadAsync");
				}
				readMachine.SetAllCancel();
				readMachine.Clear();
				await Task.Delay(500);
			}
		}
	}

	private async Task LoopWriteAsync(object? state)
	{
		Logger.LogTrace("Begin write loop");
		while (!tokenSource.IsCancellationRequested)
		{
			if (writeStream.ResponseHeadersAsync.IsCompleted)
			{
				writeStream = Client.Write();
			}
			AsyncDuplexStreamingCall<SIOTWriteRequest, SIOTWriteResponse> stream = writeStream;
			try
			{
				if (Channel.State != ConnectivityState.Ready)
				{
					await Task.Delay(1000);
					continue;
				}
				Logger.LogTrace("Begin write loop inner with state {state}", Channel.State);
				while (await stream.ResponseStream.MoveNext(tokenSource.Token))
				{
					SIOTWriteResponse current = stream.ResponseStream.Current;
					Logger.LogTrace("Receiving writed {data}", current.TraceId);
					bool flag = writeMachine.TryComplate(current.TraceId, current);
					Logger.LogTrace("Received writed {data} result {res} {count}", current, flag, writeMachine.MapCount);
				}
			}
			catch (Exception exception)
			{
				if (!tokenSource.IsCancellationRequested)
				{
					Logger.LogWarning(exception, "LoopWriteAsync");
				}
				writeMachine.SetAllCancel();
				writeMachine.Clear();
				await Task.Delay(500);
			}
		}
	}

	private async Task LoopCheckStateAsync(object? state)
	{
		while (!tokenSource.IsCancellationRequested)
		{
			try
			{
				await Channel.WaitForStateChangedAsync(Channel.State, tokenSource.Token);
				if (Channel.State != ConnectivityState.Connecting && Channel.State != ConnectivityState.Ready)
				{
					Logger.LogInformation("The Connect state was {state} try to reconnecting", Channel.State);
				}
			}
			catch (Exception exception)
			{
				if (!tokenSource.IsCancellationRequested)
				{
					Logger.LogWarning(exception, "LoopCheckStateAsync");
				}
				await Task.Delay(1000);
			}
		}
	}

	protected async Task ResetStateAsync()
	{
		await DeInitAsync();
		tokenSource = new CancellationTokenSource();
		if (Channel.State != ConnectivityState.Connecting && Channel.State != ConnectivityState.Ready)
		{
			await Channel.ConnectAsync(tokenSource.Token);
		}
		writeMachine.SetAllCancel();
		writeMachine.Clear();
		writeStream = Client.Write();
		readMachine.SetAllCancel();
		readMachine.Clear();
		readStream = Client.Read();
		readextMachine.SetAllCancel();
		readextMachine.Clear();
		readextStream = Client.Readext();
	}

	private async Task LoopReadextSendAsync(object? state)
	{
		CancellationTokenSource tks = tokenSource;
		while (!tks.IsCancellationRequested)
		{
			if (Channel.State != ConnectivityState.Ready)
			{
				await Task.Delay(500);
				continue;
			}
			try
			{
				while (true)
				{
					SIOTRequestBox<SIOTReadextRequest, SIOTReadextResponse> sIOTRequestBox = await readextChannel.Reader.ReadAsync();
					await readextStream.RequestStream.WriteAsync(sIOTRequestBox.Request, tks.Token);
				}
			}
			catch (Exception ex)
			{
				if (!tks.IsCancellationRequested)
				{
					Logger.LogError(ex.ToString());
				}
			}
		}
	}

	private async Task LoopReadSendAsync(object? state)
	{
		CancellationTokenSource tks = tokenSource;
		_ = Timeout;
		while (!tks.IsCancellationRequested)
		{
			if (Channel.State != ConnectivityState.Ready)
			{
				await Task.Delay(500);
				continue;
			}
			try
			{
				while (true)
				{
					SIOTRequestBox<SIOTReadRequest, SIOTReadResponse> sIOTRequestBox = await readChannel.Reader.ReadAsync();
					await readStream.RequestStream.WriteAsync(sIOTRequestBox.Request, tks.Token);
				}
			}
			catch (Exception ex)
			{
				if (!tks.IsCancellationRequested)
				{
					Logger.LogError(ex.ToString());
				}
			}
		}
	}

	private async Task LoopWriteSendAsync(object? state)
	{
		CancellationTokenSource tks = tokenSource;
		while (!tks.IsCancellationRequested)
		{
			if (Channel.State != ConnectivityState.Ready)
			{
				await Task.Delay(500);
				continue;
			}
			SIOTRequestBox<SIOTWriteRequest, SIOTWriteResponse>? req = null;
			try
			{
				while (true)
				{
					req = await writeChannel.Reader.ReadAsync();
					await writeStream.RequestStream.WriteAsync(req.Value.Request, tks.Token);
				}
			}
			catch (Exception ex)
			{
				if (tks.IsCancellationRequested)
				{
					continue;
				}
				Logger.LogWarning(ex, "LoopWriteSendAsync");
				if (req.HasValue)
				{
					req.Value.Activity?.SetStatus(ActivityStatusCode.Error);
					Activity? activity = req.Value.Activity;
					if (activity != null)
					{
						ActivityTagsCollection tags = new ActivityTagsCollection { ["exception"] = ex.ToString() };
						activity.AddEvent(new ActivityEvent("Fail", default, tags));
					}
				}
			}
		}
	}

	public async Task InitAsync()
	{
		await ResetStateAsync();
		Task.Factory.StartNew((Func<object?, Task>)LoopReadAsync, (object?)this, TaskCreationOptions.LongRunning);
		Task.Factory.StartNew((Func<object?, Task>)LoopWriteAsync, (object?)this, TaskCreationOptions.LongRunning);
		Task.Factory.StartNew((Func<object?, Task>)LoopReadextAsync, (object?)this, TaskCreationOptions.LongRunning);
		Task.Factory.StartNew((Func<object?, Task>)LoopCheckStateAsync, (object?)this, TaskCreationOptions.LongRunning);
		Task.Factory.StartNew((Func<object?, Task>)LoopWriteSendAsync, (object?)this, TaskCreationOptions.LongRunning);
		Task.Factory.StartNew((Func<object?, Task>)LoopReadSendAsync, (object?)this, TaskCreationOptions.LongRunning);
		Task.Factory.StartNew((Func<object?, Task>)LoopReadextSendAsync, (object?)this, TaskCreationOptions.LongRunning);
	}

	public async Task DeInitAsync()
	{
		tokenSource?.Cancel();
		if (Channel.State == ConnectivityState.Ready)
		{
			await Channel.ShutdownAsync();
		}
		await Task.Yield();
	}

	public void Dispose()
	{
		tokenSource.Cancel();
		Channel.Dispose();
		DeInitAsync().GetAwaiter().GetResult();
	}

	public async Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagDataQuality>>> WriteTagsAsync(IReadOnlyDictionary<string, string> tagValues, Guid traceId)
	{
		SIOTWriteRequest sIOTWriteRequest = new SIOTWriteRequest
		{
			TraceId = traceId.ToString()
		};
		foreach (KeyValuePair<string, string> tagValue in tagValues)
		{
			sIOTWriteRequest.TagDatas.Add(tagValue.Key, tagValue.Value);
		}
		SIOTWriteResponse sIOTWriteResponse = await WriteAsync(sIOTWriteRequest);
		return new SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagDataQuality>>
		{
			Code = (SiotReadWriteCodeResult)sIOTWriteResponse.Code,
			Content = sIOTWriteResponse.TagResults.ToDictionary((KeyValuePair<string, int> x) => x.Key, (KeyValuePair<string, int> x) => (SiotTagDataQuality)x.Value)
		};
	}

	public async Task<SiotReadWriteResult<IReadOnlyDictionary<string, CMS.Unit.RuntimeValue.SiotTagValue>>> ReadTagsAsync(IReadOnlyList<string> tags, SiotTagReadTagMode mode, Guid traceId)
	{
		SIOTReadextRequest sIOTReadextRequest = new SIOTReadextRequest
		{
			Sessionid = traceId.ToString(),
			TraceId = traceId.ToString()
		};
		sIOTReadextRequest.TagNames.AddRange(tags);
		SIOTReadextResponse sIOTReadextResponse = await ReadextAsync(sIOTReadextRequest);
		return new SiotReadWriteResult<IReadOnlyDictionary<string, CMS.Unit.RuntimeValue.SiotTagValue>>
		{
			Code = (SiotReadWriteCodeResult)sIOTReadextResponse.Code,
			Content = sIOTReadextResponse.TagData.ToDictionary((SIOTReadTagDataItem x) => x.Name, (SIOTReadTagDataItem x) => new CMS.Unit.RuntimeValue.SiotTagValue
			{
				Data = x.Data,
				Quality = (SiotTagDataQuality)x.Quality
			})
		};
	}
}
