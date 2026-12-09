using System;
using CMS.Framework.AspNetCore.Options;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.AspNetCore.ResponseCompression;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddCoreApiVersioning(this IServiceCollection services, Action<ApiVersioningOptions>? versioningSetupAction = null, Action<ApiExplorerOptions>? explorerSetupAction = null)
	{
		services.AddApiVersioning((ApiVersioningOptions options) =>
		{
			options.DefaultApiVersion = new ApiVersion(1, 0);
			options.AssumeDefaultVersionWhenUnspecified = true;
			options.ReportApiVersions = true;
			options.ApiVersionReader = new UrlSegmentApiVersionReader();
			versioningSetupAction?.Invoke(options);
		});
		services.AddVersionedApiExplorer((ApiExplorerOptions options) =>
		{
			options.GroupNameFormat = "'v'VVV";
			options.SubstituteApiVersionInUrl = true;
			explorerSetupAction?.Invoke(options);
		});
		return services;
	}

	public static IServiceCollection AddCoreSwaggerGen(this IServiceCollection services, Action<SwaggerGenOptions>? setupAction = null)
	{
		services.ConfigureOptions<ConfigureSwaggerOptions>();
		services.AddSwaggerGen(setupAction);
		return services;
	}

	public static IServiceCollection AddCoreAuthentication(this IServiceCollection services)
	{
		services.ConfigureOptions<ConfigureJwtBearerOptions>();
		services.AddAuthentication((AuthenticationOptions options) =>
		{
			options.DefaultAuthenticateScheme = "Bearer";
			options.DefaultChallengeScheme = "Bearer";
		}).AddJwtBearer();
		return services;
	}

	public static IServiceCollection AddCoreResponseCompression(this IServiceCollection services, Action<ResponseCompressionOptions>? setupAction = null)
	{
		services.AddResponseCompression((ResponseCompressionOptions options) =>
		{
			options.Providers.Add<GzipCompressionProvider>();
			options.Providers.Add<BrotliCompressionProvider>();
			options.EnableForHttps = true;
			setupAction?.Invoke(options);
		});
		return services;
	}

	public static IServiceCollection AddCoreHealthChecks(this IServiceCollection services, Action<IHealthChecksBuilder>? setupAction = null)
	{
		IHealthChecksBuilder obj = services.AddHealthChecks();
		setupAction?.Invoke(obj);
		return services;
	}
}
