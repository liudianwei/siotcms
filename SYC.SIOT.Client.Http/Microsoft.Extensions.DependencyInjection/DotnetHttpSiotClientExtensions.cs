using System;
using System.Net.Http;
using System.Threading;
using Microsoft.Extensions.Options;
using SYC.SIOT.Client.Http;

namespace Microsoft.Extensions.DependencyInjection;

public static class DotnetHttpSiotClientExtensions
{
	public static void AddHttpSiotClient(this IServiceCollection services)
	{
		services.AddOptions();
		services.AddHttpClient("Http.Siot.Client", (IServiceProvider p, HttpClient x) =>
		{
			IOptions<HttpSiotClientOptions> requiredService = p.GetRequiredService<IOptions<HttpSiotClientOptions>>();
			x.BaseAddress = new Uri(requiredService.Value.Address);
			x.Timeout = requiredService.Value.Timeout;
		}).ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
		{
			UseCookies = false,
			PooledConnectionIdleTimeout = TimeSpan.FromSeconds(30.0),
			PooledConnectionLifetime = Timeout.InfiniteTimeSpan
		});
		services.AddScoped((IServiceProvider p) => p.GetRequiredService<DotnetHttpSiotClientFactory>().CreateSiotClient());
		services.AddScoped<DotnetHttpSiotClientFactory>();
	}
}
