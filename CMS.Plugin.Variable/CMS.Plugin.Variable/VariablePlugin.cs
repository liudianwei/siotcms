using System;
using System.IO;
using System.Net.Http;
using System.Reflection;
using CMS.Framework.Variable.Protocol;
using CMS.Unit.RuntimeValue;
using CMS.Unit.RuntimeValue.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SYC.Plugin;
using SYC.SIOT.Client.Http;
using SYC.SIOT.Client.Http.RequestProvider;
using Structing.AspNetCore;
using Structing.Core;
using Structing.Web;

namespace CMS.Plugin.Variable;

[EnableApplicationPart]
public class VariablePlugin : PluginEntry
{
	public override void Register(IRegisteContext context)
	{
		base.Register(context);
		ProtocolCache protocolCache = new ProtocolCache();
		string path = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty, "Protocols");
		if (Directory.Exists(path))
		{
			protocolCache.LoadFromPath(path);
		}
		context.Services.AddSingleton(protocolCache);
		context.Services.AddScoped<IVariableReferenceService, VariableReferenceService>();
		context.Services.Configure<HttpSiotTagClientOptions>(context.Features.GetConfiguration().GetSection("SIOT_Tag"));
		context.Services.AddHttpClient("Http.Siot.Tag.Client", (IServiceProvider p, HttpClient x) =>
		{
			IOptions<HttpSiotTagClientOptions> requiredService = p.GetRequiredService<IOptions<HttpSiotTagClientOptions>>();
			x.BaseAddress = new Uri(requiredService.Value.Address);
			x.Timeout = requiredService.Value.Timeout;
		}).SetHandlerLifetime(TimeSpan.FromMinutes(5.0)).ConfigurePrimaryHttpMessageHandler((IServiceProvider x) => new HttpClientHandler
		{
			UseCookies = false
		});
		context.Services.AddSingleton((IServiceProvider p) =>
		{
			HttpClient httpClient = p.GetRequiredService<IHttpClientFactory>().CreateClient("Http.Siot.Tag.Client");
			ILogger<HttpSiotTagClient> requiredService = p.GetRequiredService<ILogger<HttpSiotTagClient>>();
			return new HttpSiotTagClient(SiotHttpApiVersion.V1_5, new DotnetHttpRequestProvider(httpClient), new DotnetSiotClientLogger(requiredService));
		});
	}
}
