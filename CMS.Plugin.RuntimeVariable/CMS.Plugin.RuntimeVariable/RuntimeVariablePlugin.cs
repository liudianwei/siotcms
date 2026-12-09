using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using CMS.Framework.AspNetCore.Models.SignalR;
using CMS.Framework.Diagnostics;
using CMS.Framework.Expression.Abstractions;
using CMS.Plugin.RuntimeVariable.Hubs;
using CMS.Project.Abstractions;
using CMS.RuntimeDB;
using CMS.Unit.RuntimeValue;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Internals;
using CMS.Unit.RuntimeValue.Repositories;
using CMS.Unit.RuntimeValue.SIOT;
using CMS.Unit.Variable.Abstractions;
using Grpc.AspNetCore.Server;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SYC.Plugin;
using SYC.SIOT.Client;
using SYC.SIOT.Client.Http;
using SYC.SIOT.Client.Http.RequestProvider;
using SYC.Unit.RuntimeValue;
using Structing.AspNetCore;
using Structing.Core;
using Structing.Web;

namespace CMS.Plugin.RuntimeVariable;

[EnableApplicationPart]
public class RuntimeVariablePlugin : PluginEntry
{
	public override async Task ReadyAsync(IReadyContext context)
	{
		SIOTRunner siotRunner = context.GetRequiredService<SIOTRunner>();
		(bool, string) tuple = await siotRunner.CheckSIOTAsync(1);
		if (tuple.Item1)
		{
			await siotRunner.SendAuth(tuple.Item2 ?? string.Empty);
		}
		context.Features.GetApplicationBuilder().UseEndpoints((IEndpointRouteBuilder builder) =>
		{
			builder.MapGrpcService<SIOTChannelService>();
			builder.MapGrpcReflectionService();
		});
		PressureMeasurementService requiredService = context.GetRequiredService<PressureMeasurementService>();
		if (context.Configuration.GetValue<bool>("RuntimeVariable:EnablePressure"))
		{
			requiredService.Init();
		}
		await base.ReadyAsync(context);
	}

	public override void Register(IRegisteContext context)
	{
		_ = RuntimeValueEventSource.Instance;
		_ = DelayMeter.writeDelay;
		base.Register(context);
		IConfiguration cfg = context.Features.GetConfiguration();
		context.Services.AddSingleton<PressureMeasurementService>();
		context.Services.AddHttpSiotClient();
		context.Services.AddSingleton<SetVariableLogStorage>();
		context.Services.AddSingleton<SIOTRunner>();
		context.Services.AddSingleton<IVariableTypeDeterminer, VariableTypeDeterminer>();
		context.Services.AddSingleton<IVariableDataCachePool, VariableDataCachePool>();
		context.Services.AddSingleton((IServiceProvider serviceProvider) => serviceProvider.GetRequiredService<IVariableDataCachePool>().Default);
		context.Services.AddSingleton((IVariableDataSnapshotCache)new VariableDataSnapshotCache(TimeSpan.FromDays(1.0), 1000));
		context.Services.AddSingleton<IExpressionFunctionProvider, SnapshotCacheFunctionProvider>();
		context.Services.AddSingleton((IServiceProvider p) => new SiotInterfaceServicePool(cfg["SIOT_gRPC:Address"], p.GetRequiredService<ILoggerFactory>(), cfg.GetValue<TimeSpan>("SIOT_gRPC:Timeout"), p)
		{
			MaximumRetained = cfg.GetValue<int>("SIOT_gRPC:Pool:MaximumRetained")
		});
		context.Services.AddSingleton(new EventCounterCreaterIdentity("CMS.RuntimeValue", RuntimeValueEventSampleCreator.Instance));
		context.AddTrace("RuntimeVariable", new List<string>(2) { "CMS.RuntimeValue", "CMS.RuntimeValue.Delay" }, new List<string>(6) { "CMS.RuntimeValue", "CMS.RuntimeValue.Convert", "CMS.RuntimeValue.ReadextTag", "CMS.RuntimeValue.ReadTag", "CMS.RuntimeValue.WriteTag", "CMS.RuntimeValue.Changed" }, new List<string>(1) { "CMS.RuntimeValue.Delay" });
		context.Services.AddSingleton((Func<IServiceProvider, ISiotRemote>)((IServiceProvider p) => p.GetRequiredService<SiotInterfaceServicePool>()));
		context.Services.Configure<HttpSiotClientOptions>(cfg.GetSection("SIOT"));
		context.Services.AddSingleton((Func<IServiceProvider, ISiotClient>)((IServiceProvider p) =>
		{
			HttpClient httpClient = p.GetRequiredService<IHttpClientFactory>().CreateClient("Http.Siot.Client");
			ILogger<HttpSiotClient> requiredService = p.GetRequiredService<ILogger<HttpSiotClient>>();
			IConfiguration requiredService2 = p.GetRequiredService<IConfiguration>();
			DotnetSiotClientLogger logger = new DotnetSiotClientLogger(requiredService);
			int value = requiredService2.GetValue<int>("SIOT:MaxReconnectCount");
			int value2 = requiredService2.GetValue<int>("SIOT:ReconnectTimeout");
			return new HttpSiotClient(SiotHttpApiVersion.V1_5, new DotnetHttpRequestProvider(httpClient, logger, value, value2), logger);
		}));
		context.Services.AddSingleton(new SignalREntrity(typeof(VariablesHub), "/hubs/v1/variables"));
		context.Services.AddSingleton(new SignalREntrity(typeof(VariablesHub), "/hubs/v1/canvas"));
		context.Services.AddSingleton<VarLogCreator>();
		context.Services.AddSingleton<SystemTagValueService>();
		context.Services.AddSingleton<SendVariableChangedCache>();
		context.Services.AddSingleton<SendVariableChangedService>();
		context.Services.AddSingleton<ClientInfoService>();
		context.Services.AddSingleton<SendVariableChangedSseClientService>();
		context.Services.AddSingleton<HeartbeatService>();
		context.Services.AddSingleton<IProjectService, VariableProjectService>();
		string presslogPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "presslog");
		context.Services.AddSingleton((IServiceProvider p) =>
		{
			IConfiguration requiredService = p.GetRequiredService<IConfiguration>();
			ILogger<SIOTBenchmarkLogger> requiredService2 = p.GetRequiredService<ILogger<SIOTBenchmarkLogger>>();
			int value = requiredService.GetValue<int>("SIOT:Benchmark:MaxDays");
			int value2 = requiredService.GetValue<int>("SIOT:Benchmark:FileMaxRow");
			long maxSize = requiredService.GetValue<long?>("SIOT:Benchmark:FileMaxSize") ?? long.MaxValue;
			TimeSpan value3 = requiredService.GetValue<TimeSpan>("SIOT:Benchmark:DeleteCheckTime");
			bool value4 = requiredService.GetValue<bool>("SIOT:Benchmark:Enable");
			SIOTBenchmarkLogger sIOTBenchmarkLogger = new SIOTBenchmarkLogger(value, value2, maxSize, presslogPath, requiredService2)
			{
				DeleteCheckTime = value3
			};
			if (value4)
			{
				sIOTBenchmarkLogger.Start();
				sIOTBenchmarkLogger.DeleteStart();
			}
			return sIOTBenchmarkLogger;
		});
		context.Services.AddScoped<IVarDataRepository, VarDataRepository<RuntimeDbContext>>();
		context.Services.AddGrpc((GrpcServiceOptions opt) =>
		{
			opt.EnableDetailedErrors = true;
			opt.MaxReceiveMessageSize = 104857600;
		});
		context.Services.AddGrpcReflection();
		context.Services.AddSingleton<IVariableEventsPublisher, VariableEventsPublisher>();
		context.Services.AddSingleton((Func<IServiceProvider, IVariableServiceEvents>)((IServiceProvider sp) => (VariableEventsPublisher)sp.GetRequiredService<IVariableEventsPublisher>()));
		context.Services.AddSingleton<IVariableSessionService, VariableSessionService>();
	}

	public override async Task StopAsync(IServiceProvider provider)
	{
		await provider.GetRequiredService<SIOTRunner>().UnloadAsync();
		await base.StopAsync(provider);
	}
}
