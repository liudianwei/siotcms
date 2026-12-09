using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using CMS.Framework.Diagnostics.Otel;
using Diagnostics.Helpers;
using Diagnostics.Helpers.Models;
using Diagnostics.Traces;
using Diagnostics.Traces.DuckDB;
using Diagnostics.Traces.Stores;
using Microsoft.Diagnostics.Runtime;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenTelemetry;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace CMS.Framework.Diagnostics;

public static class GlobalDiagnostic
{
	private class ThreadStackArgs
	{
		public readonly IBytesStore BytesStore;

		public readonly TimeSpan Delay;

		public readonly ILogger Logger;

		public readonly IOptions<OtelConfig> Config;

		public ThreadStackArgs(IBytesStore bytesStore, TimeSpan delay, ILogger logger, IOptions<OtelConfig> config)
		{
			BytesStore = bytesStore;
			Delay = delay;
			Logger = logger;
			Config = config;
		}
	}

	public static IList<DuckDBTraceHandler<string>> DefaultTraces { get; } = new List<DuckDBTraceHandler<string>>();

	public static IList<Action<OtelConfig, OpenTelemetryLoggerOptions>> LoggerConfiguration { get; } = new List<Action<OtelConfig, OpenTelemetryLoggerOptions>>();

	public static IList<Action<OtelConfig, TracerProviderBuilder>> TraceConfiguration { get; } = new List<Action<OtelConfig, TracerProviderBuilder>>();

	public static IList<Action<OtelConfig, MeterProviderBuilder>> MeterConfiguration { get; } = new List<Action<OtelConfig, MeterProviderBuilder>>();

	public static DefaultLocalOtelExporterResult AddDefault(IUndefinedDatabaseSelector<DuckDBDatabaseCreatedResult> databaseSelector, string savePath, string serviceName, string? tagName, bool ignoreLog = false)
	{
		DefaultLocalOtelExporterResult result = CreateDefault(databaseSelector, savePath, serviceName, tagName, ignoreLog);
		if (!result.Succeed)
		{
			return result;
		}
		if (result.Logger != null)
		{
			LoggerConfiguration.Add(result.Logger);
		}
		if (result.Tracer != null)
		{
			TraceConfiguration.Add(result.Tracer);
		}
		return result;
	}

	public static Thread StartThreadStackCaptcher(IBytesStore bytesStore, TimeSpan delay, ILogger logger, IOptions<OtelConfig> options)
	{
		Thread thread = new Thread((object? state) =>
		{
			ThreadStackArgs threadStackArgs = (ThreadStackArgs)state;
			JsonSerializerOptions jsonSerializerOptions = new JsonSerializerOptions
			{
				TypeInfoResolverChain = 
				{
					(IJsonTypeInfoResolver)RuntimeSnapshotJson.Default,
					(IJsonTypeInfoResolver)ThreadUserTimesJson.Default,
					(IJsonTypeInfoResolver)ProcessSnapShotJson.Default
				},
				PropertyNameCaseInsensitive = true,
				PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
				Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
			};
			ThreadCpuCaptcher threadCpuCaptcher = new ThreadCpuCaptcher(Process.GetCurrentProcess());
			threadCpuCaptcher.Update();
			jsonSerializerOptions.MakeReadOnly();
			while (true)
			{
				try
				{
					OtelConfig value = threadStackArgs.Config.Value;
					if (value.Enable && value.EnableThreadStack)
					{
						if (logger.IsEnabled(LogLevel.Trace))
						{
							logger.LogTrace("Start thread stack captching");
						}
						long timestamp = Stopwatch.GetTimestamp();
						using (StackSnapshotCollection stackSnapshotCollection = StackHelper.GetStackSnapshots())
						{
							threadCpuCaptcher.Update();
							using ClrRuntime runtime = stackSnapshotCollection.Stacks[0].ClrInfo.CreateRuntime();
							RuntimeSnapshot runtimeSnapshot = RuntimeSnapshot.Create(runtime);
							string value2 = JsonSerializer.Serialize(new ProcessSnapShot
							{
								CpuUsaged = threadCpuCaptcher.CurrentCPUUsaged,
								RuntimeSnapshot = runtimeSnapshot,
								ThreadUserTime = threadCpuCaptcher.LastUserTime.ToDictionary((KeyValuePair<int, IThreadUserTime> x) => x.Key.ToString(), (KeyValuePair<int, IThreadUserTime> x) => x.Value.LastCpuUsaged)
							}, jsonSerializerOptions);
							bytesStore.InsertGzip(value2);
						}
						long timestamp2 = Stopwatch.GetTimestamp();
						if (logger.IsEnabled(LogLevel.Trace))
						{
							logger.LogTrace("Complated round thread stack captcher used {used}ms", new TimeSpan(timestamp2 - timestamp).TotalMilliseconds);
						}
					}
				}
				catch (Exception exception)
				{
					logger.LogError(exception, "When execute thread stack capthcer");
				}
				finally
				{
					Thread.Sleep(threadStackArgs.Delay);
				}
			}
		});
		thread.Name = "Thread stack captcher";
		thread.Start(new ThreadStackArgs(bytesStore, delay, logger, options));
		return thread;
	}

	public static DefaultLocalOtelExporterResult CreateDefault(IUndefinedDatabaseSelector<DuckDBDatabaseCreatedResult> databaseSelector, string savePath, string serviceName, string? tagName, bool ignoreLog = false)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(savePath);
		if (!directoryInfo.Exists)
		{
			directoryInfo.Create();
		}
		IIdentityProvider<string, Activity> identityProvider = null;
		IIdentityProvider<string, LogRecord> identityProvider2 = null;
		IIdentityProvider<string, Metric> metricIdentityProvider = null;
		GetIdentityResult<string> succeedResult = new GetIdentityResult<string>(string.Empty);
		if (!string.IsNullOrEmpty(tagName))
		{
			identityProvider = IdentityProviderHelper.ActivityByTagObjects(tagName);
			if (!ignoreLog)
			{
				identityProvider2 = IdentityProviderHelper.LogByAttribute(tagName);
			}
			metricIdentityProvider = IdentityProviderHelper.MetricByTags(tagName);
		}
		else if (identityProvider == null)
		{
			identityProvider = new DelegateIdentityProvider<string, Activity>((Activity a) => a.Tags.Any((KeyValuePair<string, string> x) => x.Key == "http.long_running" && x.Value == "true") ? GetIdentityResult<string>.Fail : succeedResult);
		}
		if (identityProvider2 == null)
		{
			identityProvider2 = new DelegateIdentityProvider<string, LogRecord>((LogRecord x) => x.TraceId.Equals(default) ? GetIdentityResult<string>.Fail : succeedResult);
		}
		DuckDBTraceHandler<string> mgr = new DuckDBTraceHandler<string>(databaseSelector, identityProvider, identityProvider2, metricIdentityProvider);
		if (string.IsNullOrEmpty(serviceName))
		{
			new ExceptionMonitor(mgr);
		}
		DefaultTraces.Add(mgr);
		Action<OtelConfig, OpenTelemetryLoggerOptions> logger = (ignoreLog ? null : ((Action<OtelConfig, OpenTelemetryLoggerOptions>)((OtelConfig cfg, OpenTelemetryLoggerOptions builder) =>
		{
			builder.AddProcessor(new BatchLogRecordExportProcessor(new SimpleBatchTraceExporter<LogRecord>(mgr)));
		})));
		Action<OtelConfig, TracerProviderBuilder> tracer = (OtelConfig cfg, TracerProviderBuilder builder) =>
		{
			builder.AddProcessor(new BatchActivityExportProcessor(new SimpleBatchTraceExporter<Activity>(mgr)));
		};
		Action<OtelConfig, MeterProviderBuilder> meter = (OtelConfig cfg, MeterProviderBuilder builder) =>
		{
			builder.AddReader(new PeriodicExportingMetricReader(new SimpleBatchTraceExporter<Metric>(mgr))
			{
				TemporalityPreference = MetricReaderTemporalityPreference.Delta
			});
		};
		return new DefaultLocalOtelExporterResult(succeed: true, logger, tracer, meter, mgr);
	}
}
