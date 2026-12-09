using System;
using System.Collections.Generic;
using Ao.Lang;
using CMS.Framework.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CMS.Framework.AOP.Filters;

public class CMSResultFilter : IResultFilter, IFilterMetadata
{
	private readonly ILanguageRoot _languageRoot;

	public CMSResultFilter(ILanguageRoot languageRoot)
	{
		_languageRoot = languageRoot;
	}

	public void OnResultExecuted(ResultExecutedContext context)
	{
	}

	public void OnResultExecuting(ResultExecutingContext context)
	{
		if (context.Result is ObjectResult { Value: ValidationProblemDetails value } && value.Errors.Count > 0)
		{
			List<string> values = MultilanguageMatch(value);
			string msg = string.Join("; ", values);
			ErrorInfo error = new ErrorInfo
			{
				Code = 400,
				Msg = msg
			};
			context.Result = new BadRequestObjectResult(error);
		}
	}

	private List<string> MultilanguageMatch(ValidationProblemDetails validationProblem)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, string[]> error in validationProblem.Errors)
		{
			string[] value = error.Value;
			foreach (string text in value)
			{
				string text2 = _languageRoot[text, Array.Empty<object>()];
				if (text2 == null)
				{
					list.Add(text);
					continue;
				}
				string item = string.Format(text2, error.Key);
				list.Add(item);
			}
		}
		return list;
	}
}
