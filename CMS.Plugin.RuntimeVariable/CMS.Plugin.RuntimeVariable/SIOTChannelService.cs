using System;
using System.Threading.Tasks;
using CMS.SIOT;
using CMS.Unit.RuntimeValue.Abstractions;
using Grpc.Core;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.RuntimeVariable;

public class SIOTChannelService : SIOTChannel.SIOTChannelBase
{
	internal readonly IVariableTypeDeterminer determiner;

	internal readonly ILogger<SIOTChannelService> logger;

	internal readonly SIOTBenchmarkLogger benchmarkLogger;

	internal readonly IVariableDataCache cache;

	internal readonly ILoggerFactory loggerFactory;

	public SIOTChannelService(IVariableTypeDeterminer determiner, ILogger<SIOTChannelService> logger, SIOTBenchmarkLogger benchmarkLogger, ILoggerFactory loggerFactory)
	{
		this.determiner = determiner;
		this.logger = logger;
		this.benchmarkLogger = benchmarkLogger;
		cache = determiner.Cache;
		this.loggerFactory = loggerFactory;
	}

	public override async Task Changed(IAsyncStreamReader<SIOTChangeRequest> requestStream, IServerStreamWriter<SIOTChannelResponse> responseStream, ServerCallContext context)
	{
		using (ProcessSiotManager mgr = new ProcessSiotManager(this, loggerFactory.CreateLogger<ProcessSiotManager>()))
		{
			while (!context.CancellationToken.IsCancellationRequested)
			{
				SIOTChangeRequest request;
				try
				{
					if (!(await requestStream.MoveNext(context.CancellationToken)))
					{
						break;
					}
					request = requestStream.Current;
					goto IL_00f8;
				}
				catch (OperationCanceledException)
				{
				}
				catch (Exception exception)
				{
					logger.LogError(exception, "SIOT Changed stream MoveNext failed");
				}
				break;
				IL_00f8:
				try
				{
					string traceId = request.TraceId;
					if (logger.IsEnabled(LogLevel.Information))
					{
						logger.LogInformation("SIOT Changed received, traceId={traceId}, adapterReady={adapterReady}, tagCount={tagCount}, timestamp={timestamp}, peer={peer}, queueCount={queueCount}, request={request}", traceId, mgr.IsAdapterReady, request.TagData.Count, request.Timestamp, context.Peer, mgr.Count, request);
					}
					if (!string.IsNullOrEmpty(traceId) && !SIOTTraceHelper.traceLru.TryAdd(traceId))
					{
						logger.LogInformation("SIOT Changed has been skipped, traceId={traceId}", traceId);
						await responseStream.WriteAsync(new SIOTChannelResponse
						{
							TraceId = traceId,
							Code = SIOTChannelResponseCode.DuplicateTraceId
						});
						continue;
					}
					DateTime now = DateTime.Now;
					if (context.CancellationToken.IsCancellationRequested)
					{
						await responseStream.WriteAsync(new SIOTChannelResponse
						{
							TraceId = traceId,
							Code = SIOTChannelResponseCode.RequestCancel
						});
					}
					else
					{
						await mgr.ChannelWriter.WriteAsync(new ProcessSiotWorkItem(traceId, request, now), context.CancellationToken);
						await responseStream.WriteAsync(new SIOTChannelResponse
						{
							TraceId = traceId
						});
						SiotCollectState.Set();
					}
				}
				catch (OperationCanceledException) when (context.CancellationToken.IsCancellationRequested)
				{
					break;
				}
				catch (Exception ex3)
				{
					logger.LogError(ex3, "SIOT Changed handle request failed, traceId={traceId}", request.TraceId);
					try
					{
						await responseStream.WriteAsync(new SIOTChannelResponse
						{
							TraceId = request.TraceId,
							Code = SIOTChannelResponseCode.Unknow,
							Msg = ex3.Message
						});
					}
					catch (Exception exception2)
					{
						logger.LogWarning(exception2, "SIOT Changed write error response failed, traceId={traceId}", request.TraceId);
					}
				}
			}
		}
		logger.LogError("SIOT Changed processing has been terminated.");
	}
}
