using System;
using System.Collections.Generic;
using CMS.Supervisor.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NLog.Extensions.Logging;

namespace CMS.Supervisor.Api;

public static class WebApp
{
	public static WebApplication GetWebApp(Action<IServiceCollection, IConfiguration>? configureService = null)
	{
		WebApplicationBuilder webApplicationBuilder = WebApplication.CreateSlimBuilder();
		webApplicationBuilder.WebHost.ConfigureKestrel((KestrelServerOptions options) =>
		{
			options.Limits.MaxRequestBodySize = 10000000000L;
			options.AllowSynchronousIO = true;
		});
		webApplicationBuilder.Services.Configure((FormOptions x) =>
		{
			x.ValueLengthLimit = int.MaxValue;
			x.MultipartBodyLengthLimit = 10000000000L;
		});
		webApplicationBuilder.AddDefaultOpenApi();
		webApplicationBuilder.Services.AddHealthChecks();
		webApplicationBuilder.Services.AddProblemDetails();
		webApplicationBuilder.Services.AddLogging((ILoggingBuilder loggingBuilder) =>
		{
			ConfigureExtensions.AddNLog(loggingBuilder);
		});
		webApplicationBuilder.Services.AddCors((CorsOptions options) =>
		{
			options.AddPolicy("cors", (CorsPolicyBuilder p) =>
			{
				p.AllowAnyHeader().AllowAnyMethod().AllowCredentials()
					.SetIsOriginAllowed((string x) => true);
			});
		});
		webApplicationBuilder.Services.AddSignalR();
		webApplicationBuilder.Services.AddSingleton<IFrontendLogCollectorService, FrontendLogCollectorService>();
		webApplicationBuilder.Services.AddAuthentication("Bearer").AddHashBearer();
		webApplicationBuilder.Services.AddAuthorization();
		webApplicationBuilder.Services.Configure((JsonOptions options) =>
		{
			options.SerializerOptions.Converters.Add(new DateTimeConverter());
		});
		configureService?.Invoke(webApplicationBuilder.Services, webApplicationBuilder.Configuration);
		WebApplication webApplication = webApplicationBuilder.Build();
		FrontendLogCollectorRegistry.Current = webApplication.Services.GetRequiredService<IFrontendLogCollectorService>();
		webApplication.UseCors("cors");
		webApplication.UseWebSockets();
		webApplication.UseUI();
		webApplication.MapHealthChecks("/health");
		webApplication.UseDefaultOpenApi();
		webApplication.UseAuthentication();
		webApplication.UseAuthorization();
		webApplication.MapHub<FrontendLogHub>("/hubs/frontendlog");
		webApplication.MapGroup("/api/v1").MapApi();
		return webApplication;
	}

	public static WebApplication UseUI(this WebApplication app)
	{
		app.UseDefaultFiles(new DefaultFilesOptions
		{
			FileProvider = app.Environment.WebRootFileProvider,
			DefaultFileNames = new List<string> { "settings.html" }
		});
		app.UseStaticFiles();
		return app;
	}

	public static IEndpointRouteBuilder MapApi(this IEndpointRouteBuilder builder)
	{
		return builder.MapTokenApi().MapInfoApi().MapServiceApi()
			.MapProjectApi()
			.MapPluginApi()
			.MapRemoteApi()
			.MapAuthApi()
			.MapSettingApi()
			.MapUpdateApi()
			.MapProjectDataApi()
			.MapServerLogApi()
			.MapFrontendLogApi();
	}
}
