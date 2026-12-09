using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autofac;
using CMS.Core;
using CMS.Core.Helpers;
using CMS.Framework.Diagnostics;
using CMS.Framework.Diagnostics.Otel;
using McMaster.NETCore.Plugins;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Instrumentation.AspNetCore;
using OpenTelemetry.Instrumentation.EventCounters;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using SYC.Plugin;
using Structing.AspNetCore;
using Structing.Core;

namespace CMS.Host;

internal class HostStartup : AspNetCoreStartup
{
	private readonly PluginCollection _plugins;

	private readonly DiagnosticProviderManager diagnosticProviderManager;

	private readonly OtelConfig otelConfig;

	public HostStartup(WebHostBuilderContext context, PluginCollection plugins, DiagnosticProviderManager diagnosticProviderManager)
		: base(context, plugins)
	{
		_plugins = plugins;
		otelConfig = new OtelConfig();
		context.Configuration.GetSection("OTEL").Bind(otelConfig);
		this.diagnosticProviderManager = diagnosticProviderManager;
	}

	protected override void Configure(ReadyContext ctx)
	{
		ctx.Features[FeaturesKey.OtelCollectionKey] = otelConfig;
		base.Configure(ctx);
	}

	protected override void Configure(RegisteContext ctx)
	{
		ctx.Features[FeaturesKey.OtelCollectionKey] = otelConfig;
		ctx.Features[FeaturesKey.PluginCollectionKey] = _plugins;
		ctx.Features[FeaturesKey.DiagnosticProviderManagerKey] = diagnosticProviderManager;
		IEnumerable<IPluginEntry> collection = FindPlugins(Context.Configuration);
		_plugins.AddRange(collection);
		ctx.Services.AddSingleton(_plugins);
		ctx.Services.AddSingleton((IPluginEntry)_plugins);
		ctx.Services.AddSingleton(diagnosticProviderManager);
		base.Configure(ctx);
	}

	public void ConfigureContainer(ContainerBuilder builder)
	{
		_plugins.ConfigureContainer(builder);
	}

	protected override void OnConfigureServices(IServiceCollection services, RegisteContext ctx)
	{
		base.OnConfigureServices(services, ctx);
		if (!otelConfig.Enable)
		{
			return;
		}
		OpenTelemetryBuilder openTelemetryBuilder = services.AddOpenTelemetry();
		openTelemetryBuilder.ConfigureResource((ResourceBuilder resource) =>
		{
			resource.AddService("CMS");
		});
		if (otelConfig.EnableMetric)
		{
			openTelemetryBuilder.WithMetrics((MeterProviderBuilder metrics) =>
			{
				metrics.AddAspNetCoreInstrumentation().AddMeter("Microsoft.AspNetCore.Hosting").AddMeter("Microsoft.AspNetCore.Server.Kestrel")
					.AddHttpClientInstrumentation()
					.AddPrometheusExporter((PrometheusAspNetCoreOptions o) =>
					{
						o.DisableTotalNameSuffixForCounters = true;
					})
					.AddRuntimeInstrumentation()
					.AddEventCountersInstrumentation((EventCountersInstrumentationOptions options) =>
					{
						options.AddEventSources("System.Net.Http", "System.Net.Sockets");
					});
				foreach (DiagnosticProvider item in diagnosticProviderManager)
				{
					metrics.AddMeter(item.Meter.ToArray());
				}
				foreach (Action<OtelConfig, MeterProviderBuilder> item2 in GlobalDiagnostic.MeterConfiguration)
				{
					item2(otelConfig, metrics);
				}
			});
		}
		openTelemetryBuilder.WithTracing((TracerProviderBuilder tracing) =>
		{
			tracing.AddAspNetCoreInstrumentation((AspNetCoreTraceInstrumentationOptions opt) =>
			{
				PathString api = new PathString("/api");
				opt.Filter = (HttpContext x) => x.Request.Path.StartsWithSegments(api);
			});
			tracing.AddHttpClientInstrumentation();
			tracing.AddEntityFrameworkCoreInstrumentation();
			foreach (string item3 in diagnosticProviderManager.SelectMany((DiagnosticProvider x) => x.ActivitySource))
			{
				tracing.AddSource(item3);
			}
			if (otelConfig.Exporer.Type == OtelExporerTypes.OpenTelemetryProtocol)
			{
				tracing.AddOtlpExporter((OtlpExporterOptions otlpOptions) =>
				{
					otlpOptions.Endpoint = new Uri(otelConfig.Exporer.Url);
					otlpOptions.Headers = otelConfig.Exporer.Headers;
					otlpOptions.Protocol = otelConfig.Exporer.Protocol;
					otlpOptions.ExportProcessorType = otelConfig.Exporer.ExportProcessorType;
				});
			}
			foreach (Action<OtelConfig, TracerProviderBuilder> item4 in GlobalDiagnostic.TraceConfiguration)
			{
				item4(otelConfig, tracing);
			}
		});
	}

	internal static IEnumerable<IPluginEntry>? FindPlugins(IConfiguration configuration)
	{
		PluginFinder pluginFinder = ((Program.Logger == null) ? new PluginFinder() : new PluginFinder(Program.Logger));
		string text = configuration["PluginPath"];
		string text2 = Path.Combine(AppContext.BaseDirectory, text ?? string.Empty);
		UpgradeHelper.PluginMergeUpgradeMigrate(configuration);
		if (Directory.Exists(text2))
		{
			pluginFinder.AddPluginsFolder(text2, (PluginConfig config) =>
			{
				config.PreferSharedTypes = true;
			});
		}
		return pluginFinder.GetPluginCollection();
	}
}
