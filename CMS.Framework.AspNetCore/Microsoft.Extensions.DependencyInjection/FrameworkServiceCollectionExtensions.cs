using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Ao.Cache;
using Ao.Cache.InRedis;
using Ao.Cache.Serizlier.MessagePack;
using Ao.Lang;
using CMS.Framework.AspNetCore;
using CMS.Framework.AspNetCore.Users;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Net.Http.Headers;
using Quartz;
using RedLockNet;
using SYC.Tool.Redis.Abstractions;
using SecurityLogin;
using StackExchange.Redis;

namespace Microsoft.Extensions.DependencyInjection;

public static class FrameworkServiceCollectionExtensions
{
	public static IServiceCollection AddCMSFramework(this IServiceCollection services, Action<CMSFrameworkOptions>? action = null)
	{
		CMSFrameworkOptions cMSFrameworkOptions = new CMSFrameworkOptions();
		action?.Invoke(cMSFrameworkOptions);
		services.AddSingleton(cMSFrameworkOptions);
		services.AddMemoryCache();
		AddRedis(services, cMSFrameworkOptions);
		AddLoginService(services, cMSFrameworkOptions);
		AddLang(services, cMSFrameworkOptions);
		AddHealthChecks(services, cMSFrameworkOptions);
		AddApiVersioning(services, cMSFrameworkOptions);
		AddSwagger(services, cMSFrameworkOptions);
		AddAutoCache(services, cMSFrameworkOptions);
		AddResponseCompression(services, cMSFrameworkOptions);
		AddQuartz(services, cMSFrameworkOptions);
		services.AddScoped<UserTokenService>();
		services.AddScoped<ICurrentUser, CurrentUser>();
		services.AddSingleton<IKeyedLockService, KeyedLockService>();
		return services;
	}

	private static void AddQuartz(IServiceCollection services, CMSFrameworkOptions options)
	{
		if (options.EnableQuartz)
		{
			services.AddQuartz((Action<IServiceCollectionQuartzConfigurator>?)((IServiceCollectionQuartzConfigurator x) =>
			{
				x.UseMicrosoftDependencyInjectionJobFactory();
				options.QuartzConfigur?.Invoke(x);
			}));
			services.AddScoped((IServiceProvider x) => x.GetRequiredService<ISchedulerFactory>().GetScheduler().GetAwaiter()
				.GetResult());
			if (options.EnableQuartzHostedService)
			{
				services.AddQuartzHostedService(options.QuartzHostedConfigure);
			}
			if (options.EnableQuartzServer)
			{
				services.AddQuartzServer(options.QuartzServerConfigure);
			}
		}
	}

	private static void AddResponseCompression(IServiceCollection services, CMSFrameworkOptions options)
	{
		if (options.EnableResponseCompression)
		{
			services.AddCoreResponseCompression(options.ResponseCompressionSetupAction);
		}
	}

	private static void AddAutoCache(IServiceCollection services, CMSFrameworkOptions options)
	{
		if (options.EnableAutoCache)
		{
			if (options.UseInMemoryCache)
			{
				services.AddMemoryCache();
				services.AddInMemoryFinder();
			}
			else
			{
				services.AddDistributedLockFactory();
				services.AddInRedisFinder();
				services.AddScoped<ICacheVisitor, RedisCacheVisitor>();
			}
			services.AddSingleton((IEntityConvertor)MessagePackEntityConvertor.Default);
		}
	}

	private static void AddSwagger(IServiceCollection services, CMSFrameworkOptions options)
	{
		if (options.EnableSwagger)
		{
			services.AddCoreSwaggerGen(options.SwaggerGenSetupAction);
		}
	}

	private static void AddHealthChecks(IServiceCollection services, CMSFrameworkOptions options)
	{
		if (options.EnableHealthChecks)
		{
			services.AddCoreHealthChecks(options.HealthChecksBuilderSetupAction);
		}
	}

	private static void AddApiVersioning(IServiceCollection services, CMSFrameworkOptions options)
	{
		if (options.EnableApiVersioning)
		{
			services.AddCoreApiVersioning(options.ApiVersioningSetupAction, options.ApiExplorerSetupAction);
		}
	}

	private static void AddRedis(IServiceCollection services, CMSFrameworkOptions options)
	{
		if (options.EnableRedis)
		{
			IConnectionMultiplexer connectionMultiplexer = options.RedisConnectionCreator?.Create();
			if (connectionMultiplexer == null)
			{
				throw new InvalidOperationException("Got redis connect is null");
			}
			services.AddSingleton(connectionMultiplexer);
			services.AddScoped((IServiceProvider s) => s.GetRequiredService<IConnectionMultiplexer>().GetDatabase());
			IRedisClient implementationInstance = options.RedisClientBuilder.Build();
			services.AddSingleton(implementationInstance);
		}
	}

	private static void AddLang(IServiceCollection services, CMSFrameworkOptions options)
	{
		services.AddSingleton((IServiceProvider opt) =>
		{
			IConfiguration requiredService = opt.GetRequiredService<IConfiguration>();
			LangResourceOptions langResourceOptions = options.LangOptions ?? opt.GetService<LangResourceOptions>() ?? LangResourceOptions.FromDefault();
			requiredService.GetSection("Lang").Bind(langResourceOptions);
			ILanguageService languageService = new LanguageService();
			if (langResourceOptions.LangFolders != null && langResourceOptions.LangFolders.Length != 0)
			{
				string[] langFolders = langResourceOptions.LangFolders;
				foreach (string path in langFolders)
				{
					string path2 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);
					if (Directory.Exists(path2))
					{
						languageService.AddJsonByFileName(path2, SearchOption.AllDirectories, langResourceOptions.ReloadOnChanged);
					}
				}
			}
			string path3 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wwwroot", "language");
			if (Directory.Exists(path3))
			{
				languageService.AddJsonByFileName(path3, SearchOption.TopDirectoryOnly, reloadOnChanged: false);
			}
			return languageService;
		});
		services.AddHttpContextAccessor();
		services.AddScoped((IServiceProvider x) =>
		{
			CMSFrameworkOptions requiredService = x.GetRequiredService<CMSFrameworkOptions>();
			ILanguageService requiredService2 = x.GetRequiredService<ILanguageService>();
			IHttpContextAccessor requiredService3 = x.GetRequiredService<IHttpContextAccessor>();
			if (requiredService3.HttpContext == null)
			{
				return requiredService2.GetRoot(requiredService.DefaultLanguage);
			}
			IList<StringWithQualityHeaderValue> acceptLanguage = requiredService3.HttpContext.Request.GetTypedHeaders().AcceptLanguage;
			string defaultLanguage = requiredService.DefaultLanguage;
			foreach (StringWithQualityHeaderValue item in acceptLanguage)
			{
				if (!string.IsNullOrWhiteSpace(item.Value.Value))
				{
					CultureInfo cultureInfo = CultureInfo.GetCultureInfo(item.Value.Value);
					string text = FindLangFromCulture(requiredService2, cultureInfo);
					if (text != null)
					{
						return requiredService2.GetRoot(text);
					}
				}
			}
			return requiredService2.GetRoot(defaultLanguage);
		});
	}

	private static string? FindLangFromCulture(ILanguageService langService, CultureInfo culture)
	{
		if (langService.CultureIsSupport(culture.Name))
		{
			return culture.Name;
		}
		if (culture.Parent != null && !string.IsNullOrEmpty(culture.Parent.Name))
		{
			return FindLangFromCulture(langService, culture.Parent);
		}
		return null;
	}

	private static void AddLoginService(IServiceCollection services, CMSFrameworkOptions options)
	{
		services.AddSingleton((Func<IServiceProvider, ILockerFactory>)((IServiceProvider x) => new RedisLockFactory(x.GetRequiredService<IDistributedLockFactory>())));
		services.AddScoped((Func<IServiceProvider, ICacheVisitor>)((IServiceProvider x) =>
		{
			IDatabase database = x.GetService<IDatabase>();
			if (database == null)
			{
				database = x.GetRequiredService<IConnectionMultiplexer>().GetDatabase();
			}
			return new RedisCacheVisitor(database, x.GetRequiredService<IEntityConvertor>());
		}));
		services.AddSingleton((ITimeHelper)DefaultTimeHelper.Default);
		services.AddSingleton((IEncryptionHelper)Md5EncryptionHelper.Instance);
	}
}
