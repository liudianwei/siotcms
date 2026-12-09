using System;
using CMS.Framework.Diagnostics.Otel;
using Diagnostics.Traces.DuckDB;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace CMS.Framework.Diagnostics;

public readonly struct DefaultLocalOtelExporterResult(bool succeed, Action<OtelConfig, OpenTelemetryLoggerOptions>? logger, Action<OtelConfig, TracerProviderBuilder>? tracer, Action<OtelConfig, MeterProviderBuilder>? meter, DuckDBTraceHandler<string> handler)
{
	public bool Succeed { get; } = succeed;

	public Action<OtelConfig, OpenTelemetryLoggerOptions>? Logger { get; } = logger;

	public Action<OtelConfig, TracerProviderBuilder>? Tracer { get; } = tracer;

	public Action<OtelConfig, MeterProviderBuilder>? Meter { get; } = meter;

	public DuckDBTraceHandler<string> Handler { get; } = handler;
}
