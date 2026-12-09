using CMS.Core.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace Microsoft.Extensions.DependencyInjection;

public static class CustomServiceCollectionExtensions
{
	public static IServiceCollection AddCustomPolicyAuthorization(this IServiceCollection services)
	{
		services.AddAuthorization((AuthorizationOptions optins) =>
		{
			optins.DefaultPolicy = new AuthorizationPolicy(new CMSAuthorizationRequirement[1]
			{
				new CMSAuthorizationRequirement()
			}, new string[1] { "Bearer" });
			optins.AddPolicy("CMSPolicy", optins.DefaultPolicy);
		});
		return services;
	}
}
