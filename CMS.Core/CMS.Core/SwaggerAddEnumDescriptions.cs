using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using CMS.Framework.Models;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Extensions;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace CMS.Core;

internal class SwaggerAddEnumDescriptions : IDocumentFilter
{
	public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
	{
		foreach (KeyValuePair<string, OpenApiSchema> item in swaggerDoc.Components.Schemas.Where((KeyValuePair<string, OpenApiSchema> x) =>
		{
			OpenApiSchema value = x.Value;
			return value != null && value.Enum?.Count > 0;
		}))
		{
			IList<IOpenApiAny> list = item.Value.Enum;
			if (list != null && list.Count > 0)
			{
				item.Value.Description += DescribeEnum(list, item.Key);
			}
		}
		foreach (OpenApiPathItem value2 in swaggerDoc.Paths.Values)
		{
			DescribeEnumParameters(value2.Operations, swaggerDoc);
		}
	}

	private void DescribeEnumParameters(IDictionary<OperationType, OpenApiOperation> operations, OpenApiDocument swaggerDoc)
	{
		if (operations == null)
		{
			return;
		}
		foreach (KeyValuePair<OperationType, OpenApiOperation> operation in operations)
		{
			foreach (OpenApiParameter param in operation.Value.Parameters)
			{
				KeyValuePair<string, OpenApiSchema> keyValuePair = swaggerDoc.Components.Schemas.FirstOrDefault((KeyValuePair<string, OpenApiSchema> x) => x.Key == param.Name);
				if (keyValuePair.Value != null)
				{
					param.Description += DescribeEnum(keyValuePair.Value.Enum, keyValuePair.Key);
				}
			}
		}
	}

	private Type? GetEnumTypeByName(string enumTypeName)
	{
		return AppDomain.CurrentDomain.GetAssemblies().SelectMany((Assembly x) => x.GetTypes()).FirstOrDefault((Type x) => x.Name == enumTypeName);
	}

	private string? DescribeEnum(IList<IOpenApiAny> enums, string proprtyTypeName)
	{
		try
		{
			List<string> list = new List<string>();
			Type enumTypeByName = GetEnumTypeByName(proprtyTypeName);
			if (enumTypeByName == null)
			{
				return null;
			}
			foreach (OpenApiInteger @enum in enums)
			{
				int value = @enum.Value;
				DescriptionAttribute attributeOfType = ((Enum)Enum.Parse(enumTypeByName, value.ToString())).GetAttributeOfType<DescriptionAttribute>();
				if (attributeOfType != null)
				{
					list.Add($"{value} = {Enum.GetName(enumTypeByName, value)} ({attributeOfType.Description})");
				}
				else
				{
					list.Add($"{value} = {Enum.GetName(enumTypeByName, value)}");
				}
			}
			return string.Join(", ", list.ToArray());
		}
		catch (Exception ex)
		{
			Console.WriteLine(JsonSerializer.Serialize(ex.CreateReport()));
			return null;
		}
	}
}
