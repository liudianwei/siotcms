using System;
using System.Collections.Generic;
using CMS.Framework.AspNetCore.Middlewares;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.DependencyInjection;
using Swashbuckle.AspNetCore.Swagger;
using Swashbuckle.AspNetCore.SwaggerUI;

namespace Microsoft.AspNetCore.Builder;

public static class ApplicationBuilderExtensions
{
	public static IApplicationBuilder UseErrorMonitor(this IApplicationBuilder appBuilder)
	{
		return appBuilder.UseMiddleware<ErrorMonitorMiddleware>(Array.Empty<object>());
	}

	public static IApplicationBuilder UseExceptionMonitor(this IApplicationBuilder appBuilder)
	{
		return appBuilder.UseMiddleware<ExceptionMonitorMiddleware>(Array.Empty<object>());
	}

	public static IApplicationBuilder UseSwaggerWithVersioning(this IApplicationBuilder appBuilder, Action<SwaggerOptions>? setupAction = null, Action<SwaggerUIOptions>? setupUIAction = null, IEnumerable<string>? groups = null)
	{
		IServiceProvider applicationServices = appBuilder.ApplicationServices;
		IApiVersionDescriptionProvider provider = applicationServices.GetRequiredService<IApiVersionDescriptionProvider>();
		appBuilder.UseSwagger(setupAction);
		appBuilder.UseSwaggerUI((SwaggerUIOptions options) =>
		{
			if (groups != null)
			{
				foreach (string group in groups)
				{
					options.SwaggerEndpoint("/swagger/" + group + "/swagger.json", group);
				}
			}
			foreach (ApiVersionDescription apiVersionDescription in provider.ApiVersionDescriptions)
			{
				options.SwaggerEndpoint("/swagger/" + apiVersionDescription.GroupName + "/swagger.json", apiVersionDescription.GroupName.ToUpperInvariant());
			}
			setupUIAction?.Invoke(options);
		});
		return appBuilder;
	}
}
