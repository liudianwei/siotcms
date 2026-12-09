using System;
using System.Threading.Tasks;
using CMS.Plugin.Interaction.Interfaces;
using CMS.Plugin.Interaction.Models;
using CMS.Plugin.Interaction.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SYC.Plugin;
using Structing.AspNetCore;
using Structing.Core;
using Structing.Web;

namespace CMS.Plugin.Interaction;

[EnableApplicationPart]
public class InteractionPlugin : PluginEntry
{
	public override void Register(IRegisteContext context)
	{
		context.Services.AddTransient<IStreamSpeechRecognizer, SherpaNcnnStreamSpeechRecognizer>();
		IConfiguration configuration = context.Features.GetConfiguration();
		context.Services.Configure<AgentOptions>(configuration.GetSection("Agent"));
		context.Services.AddSingleton<ISessionManager, InMemorySessionManager>();
		context.Services.AddSingleton<ITaskStorageService, InMemoryTaskStorageService>();
		context.Services.AddScoped<ICmsService, CmsService>();
		context.Services.AddScoped<SmartBindingService>();
		context.Services.AddScoped<IToolRegistryFactory, ToolRegistryFactory>();
		context.Services.AddScoped<IAgent, AgentService>((IServiceProvider serviceProvider) =>
		{
			IToolRegistryFactory requiredService = serviceProvider.GetRequiredService<IToolRegistryFactory>();
			ISessionManager requiredService2 = serviceProvider.GetRequiredService<ISessionManager>();
			IOptions<AgentOptions> requiredService3 = serviceProvider.GetRequiredService<IOptions<AgentOptions>>();
			ILogger<AgentService> requiredService4 = serviceProvider.GetRequiredService<ILogger<AgentService>>();
			SmartBindingService requiredService5 = serviceProvider.GetRequiredService<SmartBindingService>();
			return new AgentService(requiredService, requiredService2, requiredService3, requiredService4, requiredService5, requiredService3.Value.Model);
		});
		base.Register(context);
	}

	public override Task ReadyAsync(IReadyContext context)
	{
		return base.ReadyAsync(context);
	}
}
