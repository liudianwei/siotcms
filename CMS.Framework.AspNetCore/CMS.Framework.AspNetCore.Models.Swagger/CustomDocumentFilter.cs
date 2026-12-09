using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace CMS.Framework.AspNetCore.Models.Swagger;

public class CustomDocumentFilter : IDocumentFilter
{
	public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
	{
		foreach (OpenApiTag tag in swaggerDoc.Tags)
		{
			foreach (ApiDescription apiDescription in context.ApiDescriptions)
			{
				if (apiDescription.ActionDescriptor.RouteValues["controller"] == tag.Name && apiDescription.ActionDescriptor is ControllerActionDescriptor controllerActionDescriptor)
				{
					string name = controllerActionDescriptor.ControllerTypeInfo.Assembly.GetName().Name;
					tag.Name = (name ?? "None") + "->" + controllerActionDescriptor.ControllerName;
					break;
				}
			}
		}
	}
}
