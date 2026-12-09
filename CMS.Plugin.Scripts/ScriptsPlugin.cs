using System;
using System.Collections;
using System.Net.Http;
using System.Threading.Tasks;
using CMS.ConfigDb;
using CMS.Framework.AspNetCore.Models.SignalR;
using CMS.Plugin.Scripts.ExecutingProviders;
using CMS.Plugin.Scripts.Handlers;
using CMS.Plugin.Scripts.Hubs;
using CMS.Plugin.Scripts.Services;
using CMS.Unit.Scripts.Abstractions;
using CMS.Unit.Scripts.Models;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SYC.Plugin;
using Structing.Core;
using Structing.Web;

namespace CMS.Plugin.Scripts;

[EnableApplicationPart]
public class ScriptsPlugin : PluginEntry
{
	internal class ForeveryRetryPolicy : IRetryPolicy
	{
		public TimeSpan? TimeSpan { get; }

		public ForeveryRetryPolicy(TimeSpan? timeSpan)
		{
			TimeSpan = timeSpan;
		}

		public TimeSpan? NextRetryDelay(RetryContext retryContext)
		{
			return TimeSpan;
		}
	}

	public override int Order => -1;

	public override void Register(IRegisteContext context)
	{
		IServiceCollection services = context.Services;
		services.AddScriptsService();
		services.AddScriptsRepository<ConfigDbContext>();
		services.AddSingleton<ScriptExecuterManager>();
		services.AddSingleton<IScriptExecuterManager, ScriptExecuterManager>((IServiceProvider s) => s.GetRequiredService<ScriptExecuterManager>());
		services.AddHttpClient("script", (IServiceProvider p, HttpClient c) =>
		{
			string uriString = p.GetRequiredService<IConfiguration>()["Scripts:Url"];
			c.BaseAddress = new Uri(uriString);
		});
		context.Services.AddSingleton(new SignalREntrity(typeof(ScriptHub), "/hubs/v1/script"));
		services.AddSingleton<ScriptExecutorProviderManager>();
		services.AddSingleton<IScriptAddition, LogScriptAddition>();
		services.AddSingleton<IScriptAddition, ProjectIdScriptAddition>();
		services.AddSingleton<IScriptAddition, ExecutingScriptAddition>();
		services.AddSingleton((IScriptAddition)VariableExecutingReadProvider.Instance);
		services.AddSingleton((IScriptAddition)VariableExecutingWriteProvider.Instance);
		services.AddSingleton((IScriptAddition)DataExecutingReadProvider.Instance);
		services.AddSingleton((IScriptAddition)VariableQueryHistoryProvider.Instance);
		services.AddSingleton((IScriptAddition)DataExecutingInsertProvider.Instance);
		services.AddSingleton((IScriptAddition)DataExecutingCleanProvider.Instance);
		services.AddSingleton((IScriptAddition)DataTableChangedProvider.Instance);
		services.AddMediatR(typeof(ScriptExecutionHandler).Assembly, typeof(ScriptExecutionRequest).Assembly);
		base.Register(context);
	}

	public override Task ReadyAsync(IReadyContext context)
	{
		context.Features.GetApplicationBuilder().UseEndpoints((IEndpointRouteBuilder builder) =>
		{
			builder.MapGrpcService<ScriptExecuting>();
		});
		ScriptExecutorProviderManager requiredService = context.GetRequiredService<ScriptExecutorProviderManager>();
		requiredService.Add(VariableExecutingReadProvider.ReadIdentity, VariableExecutingReadProvider.Instance);
		requiredService.Add(VariableExecutingWriteProvider.WriteIdentity, VariableExecutingWriteProvider.Instance);
		requiredService.Add(DataExecutingReadProvider.DataReadIdentity, DataExecutingReadProvider.Instance);
		requiredService.Add(VariableQueryHistoryProvider.ReadHistoryIdentity, VariableQueryHistoryProvider.Instance);
		requiredService.Add(DataExecutingInsertProvider.DataInsertIdentity, DataExecutingInsertProvider.Instance);
		requiredService.Add(DataExecutingCleanProvider.DataCleanIdentity, DataExecutingCleanProvider.Instance);
		requiredService.Add(DataTableChangedProvider.DataTableChangedIdentity, DataTableChangedProvider.Instance);
		return base.ReadyAsync(context);
	}
}
