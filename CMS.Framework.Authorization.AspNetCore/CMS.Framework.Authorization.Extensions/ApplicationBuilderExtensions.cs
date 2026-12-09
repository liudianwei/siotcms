using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Framework.Authorization.Middlewares;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Framework.Authorization.Extensions;

public static class ApplicationBuilderExtensions
{
	public static IApplicationBuilder UseCmsV2Authorization(this IApplicationBuilder builder, Func<IEnumerable<KeyValuePair<string, (bool AuthRequired, bool AllowBaseAuth)>>> servicesProps)
	{
		IAuthorizationInfoService requiredService = builder.ApplicationServices.GetRequiredService<IAuthorizationInfoService>();
		IEnumerable<KeyValuePair<string, (bool, bool)>> enumerable = servicesProps();
		if (enumerable.Any())
		{
			foreach (KeyValuePair<string, (bool, bool)> item in enumerable)
			{
				requiredService.AddService(item.Key, item.Value.Item1, item.Value.Item2);
			}
		}
		requiredService.Authorize();
		return builder.UseMiddleware<AuthorizationMiddleware>(Array.Empty<object>());
	}
}
