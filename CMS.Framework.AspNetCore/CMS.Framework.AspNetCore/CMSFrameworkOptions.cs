using System;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using SYC.Tool.Redis.Extendions.Builders;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace CMS.Framework.AspNetCore;

public class CMSFrameworkOptions
{
	public string DefaultLanguage { get; set; } = "zh-Hans";

	public LangResourceOptions? LangOptions { get; set; }

	public bool EnableRedis { get; set; }

	public RedisClientBuilder RedisClientBuilder { get; } = new RedisClientBuilder();

	public IRedisConnectionCreator? RedisConnectionCreator { get; set; }

	public bool EnableHealthChecks { get; set; } = true;

	public Action<IHealthChecksBuilder>? HealthChecksBuilderSetupAction { get; set; }

	public bool EnableApiVersioning { get; set; } = true;

	public Action<ApiVersioningOptions>? ApiVersioningSetupAction { get; set; }

	public Action<ApiExplorerOptions>? ApiExplorerSetupAction { get; set; }

	public bool EnableSwagger { get; set; } = true;

	public Action<SwaggerGenOptions>? SwaggerGenSetupAction { get; set; }

	public bool EnableAutoCache { get; set; } = true;

	public bool UseInMemoryCache { get; set; }

	public bool EnableResponseCompression { get; set; } = true;

	public Action<ResponseCompressionOptions>? ResponseCompressionSetupAction { get; set; }

	public bool EnableQuartz { get; set; } = true;

	public Action<IServiceCollectionQuartzConfigurator>? QuartzConfigur { get; set; }

	public bool EnableQuartzHostedService { get; set; } = true;

	public Action<QuartzHostedServiceOptions>? QuartzHostedConfigure { get; set; }

	public bool EnableQuartzServer { get; set; } = true;

	public Action<QuartzHostedServiceOptions>? QuartzServerConfigure { get; set; }
}
