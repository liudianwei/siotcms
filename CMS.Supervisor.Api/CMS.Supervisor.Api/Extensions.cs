using System;
using System.IO;
using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Swagger;
using Swashbuckle.AspNetCore.SwaggerGen;
using Swashbuckle.AspNetCore.SwaggerUI;

namespace CMS.Supervisor.Api;

public static class Extensions
{
	public static IApplicationBuilder UseDefaultOpenApi(this WebApplication app)
	{
		SwaggerBuilderExtensions.UseSwagger((IApplicationBuilder)app, (Action<SwaggerOptions>)null);
		SwaggerUIBuilderExtensions.UseSwaggerUI((IApplicationBuilder)app, (Action<SwaggerUIOptions>)((SwaggerUIOptions setup) =>
		{
			SwaggerUIOptionsExtensions.SwaggerEndpoint(setup, "/swagger/v1/swagger.json", "Supervisor API V1");
			SwaggerUIOptionsExtensions.InjectStylesheet(setup, "/swagger-ui/theme-material.css", "screen");
		}));
		return app;
	}

	public static IHostApplicationBuilder AddDefaultOpenApi(this IHostApplicationBuilder builder)
	{
		IServiceCollection services = builder.Services;
		services.AddEndpointsApiExplorer();
		SwaggerGenServiceCollectionExtensions.AddSwaggerGen(services, (Action<SwaggerGenOptions>)((SwaggerGenOptions options) =>
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected Obj, but got Unknown
			string text = "v1";
			SwaggerGenOptionsExtensions.SwaggerDoc(options, text, new OpenApiInfo
			{
				Title = "Supervisor - HTTP API",
				Version = text,
				Description = "CMS Supervisor RESTful API"
			});
			string path = Assembly.GetExecutingAssembly().GetName().Name + ".xml";
			SwaggerGenOptionsExtensions.IncludeXmlComments(options, Path.Combine(AppContext.BaseDirectory, path), false);
		}));
		return builder;
	}
}
