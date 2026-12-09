using System;
using CMS.Framework.Authorization.Models;
using CMS.Supervisor;
using CMS.Supervisor.Models;
using CMS.Supervisor.ProcessRunners;
using CMS.Supervisor.RemoteServices;
using CMS.Supervisor.RemoteServices.Interfaces;
using CMS.Supervisor.Services;
using LiteDB;
using Microsoft.Extensions.Configuration;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddCore(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddSingleton((Func<IServiceProvider, LiteDatabase>)((IServiceProvider serviceProvider) =>
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected Obj, but got Unknown
			return new LiteDatabase("Filename=" + AppConsts.DataDbFilePath + ";Connection=shared", (BsonMapper)null);
		}));
		services.AddHttpClient();
		services.AddSingleton<ServerProcessRunner>();
		services.AddSingleton<SiotProcessRunner>();
		services.AddSingleton<RedisProcessRunner>();
		services.AddSingleton<InfluxDbProcessRunner>();
		services.AddSingleton<FilebeatProcessRunner>();
		services.AddSingleton<ClientProcessRunner>();
		services.AddSingleton<RemoteProcessRunner>();
		services.AddSingleton<ScriptProcessRunner>();
		services.AddSingleton<AppDataRepository>();
		services.AddSingleton<IOperationRemoteService, OperationRemoteService>();
		services.AddSingleton<ISiotVpnProxyService, SiotVpnProxyService>();
		services.Configure((AppOptions options) =>
		{
			options.Mode = (RunMode)configuration.GetSection("Mode").Get<int>();
			options.ProductName = configuration.GetSection("ProductName").Value;
			options.Startup = configuration.GetSection("Startup").Get<StartupOptions>() ?? StartupOptions.Default;
			options.Battery = configuration.GetSection("Battery").Get<BatteryOptions>() ?? BatteryOptions.Default;
		});
		return services;
	}

	public static IServiceCollection AddAuth(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddSingleton<AuthBuilderService>();
		services.AddCmsV2Authorization((Action<CmsV2AuthorizationOptions>)((CmsV2AuthorizationOptions options) =>
		{
			options.SlmDomain = configuration["Slm:ApiUrl:Production"] ?? string.Empty;
		}));
		return services;
	}
}
