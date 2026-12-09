using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace CMS.Framework.AspNetCore.Options;

public class ConfigureSwaggerOptions : IConfigureNamedOptions<SwaggerGenOptions>, IConfigureOptions<SwaggerGenOptions>
{
	private readonly IApiVersionDescriptionProvider _provider;

	public ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider)
	{
		_provider = provider;
	}

	public void Configure(string name, SwaggerGenOptions options)
	{
		Configure(options);
	}

	public void Configure(SwaggerGenOptions options)
	{
		foreach (ApiVersionDescription apiVersionDescription in _provider.ApiVersionDescriptions)
		{
			options.SwaggerDoc(apiVersionDescription.GroupName, CreateInfoForApiVersion(apiVersionDescription));
		}
		options.AddSecurityDefinition("bearerAuth", CreateSecuritySchemeForJwt());
		options.AddSecurityRequirement(CreateSecurityRequirementForJwt());
		options.TagActionsBy((Func<ApiDescription, IList<string>>)ActionTagsSelector);
	}

	private OpenApiInfo CreateInfoForApiVersion(ApiVersionDescription description)
	{
		OpenApiInfo openApiInfo = new OpenApiInfo
		{
			Title = "CMS RESTful API",
			Version = description.ApiVersion.ToString(),
			Contact = new OpenApiContact
			{
				Name = "广州盛原成科技有限公司",
				Url = new Uri("http://www.shengyc.com/")
			}
		};
		if (description.IsDeprecated)
		{
			openApiInfo.Description += "This api version is deprecated.";
		}
		return openApiInfo;
	}

	private OpenApiSecurityScheme CreateSecuritySchemeForJwt()
	{
		return new OpenApiSecurityScheme
		{
			Description = "JWT授权, Value示例: \"Bearer {token}\"",
			Name = "Authorization",
			In = ParameterLocation.Header,
			Type = SecuritySchemeType.ApiKey,
			Scheme = "bearer",
			BearerFormat = "JWT"
		};
	}

	private OpenApiSecurityRequirement CreateSecurityRequirementForJwt()
	{
		OpenApiSecurityRequirement openApiSecurityRequirement = new OpenApiSecurityRequirement();
		openApiSecurityRequirement.Add(new OpenApiSecurityScheme
		{
			Reference = new OpenApiReference
			{
				Type = ReferenceType.SecurityScheme,
				Id = "bearerAuth"
			}
		}, new string[0]);
		return openApiSecurityRequirement;
	}

	private IList<string> ActionTagsSelector(ApiDescription apiDescription)
	{
		if (apiDescription.ActionDescriptor is ControllerActionDescriptor controllerActionDescriptor)
		{
			string name = controllerActionDescriptor.ControllerTypeInfo.Assembly.GetName().Name;
			return new string[1] { (name ?? "None") + "->" + controllerActionDescriptor.ControllerName };
		}
		throw new InvalidOperationException("Unable to determine tag for endpoint.");
	}
}
