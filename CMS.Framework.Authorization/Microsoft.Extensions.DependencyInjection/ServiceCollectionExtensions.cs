using System;
using System.Net.Http;
using CMS.Framework.Authorization;
using CMS.Framework.Authorization.Implementations;
using CMS.Framework.Authorization.Models;
using CMS.Framework.Authorization.Validators;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddCmsV2Authorization(this IServiceCollection services, Action<CmsV2AuthorizationOptions> setupAction)
	{
		CmsV2AuthorizationOptions options = new CmsV2AuthorizationOptions();
		setupAction(options);
		services.TryAddSingleton<IAuthorizationInfoService, AuthorizationInfoService>();
		services.AddScoped<IAuthorizationService, AuthorizationService>();
		services.AddHttpClient<SlmGrantService>((HttpClient client) =>
		{
			client.BaseAddress = new Uri(options.SlmDomain);
			client.Timeout = TimeSpan.FromSeconds(10.0);
		});
		services.AddScoped<IValidator, EncryptedDogValidator>();
		services.AddScoped<IValidator, OperatingSystemValidator>();
		services.AddScoped<IValidator, SerialNumberValidator>();
		services.AddScoped<IValidator, ExpireValidator>();
		return services;
	}
}
