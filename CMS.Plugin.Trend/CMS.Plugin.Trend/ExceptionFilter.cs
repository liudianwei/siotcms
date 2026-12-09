using System;
using System.Linq;
using Ao.Lang;
using CMS.Framework.Models;
using CMS.Unit.Trend;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.Trend;

/// <summary>
/// 异常过滤器
/// </summary>
public class ExceptionFilter : Attribute, IExceptionFilter, IFilterMetadata
{
	private ILanguageRoot _root;

	private ILogger<ExceptionFilter> _logger;

	/// <summary>
	///
	/// </summary>
	/// <param name="root"></param>
	/// <exception cref="T:System.ArgumentNullException"></exception>
	public ExceptionFilter(ILanguageRoot root, ILogger<ExceptionFilter> logger)
	{
		_root = root ?? throw new ArgumentNullException("root");
		_logger = logger ?? throw new ArgumentNullException("logger");
	}

	/// <summary>
	///
	/// </summary>
	/// <param name="context"></param>
	public void OnException(ExceptionContext context)
	{
		if (context.Exception is MySmartException ex)
		{
			string[] array = ex.Args.Select((object e) =>
			{
				string? text = _root[Constants.ModuleName + ":" + e, Array.Empty<object>()];
				if (text == null)
				{
					if (e == null)
					{
						return (string)null;
					}
					text = e.ToString();
				}
				return text;
			}).ToArray();
			ILanguageRoot root = _root;
			string key = Constants.ModuleName + ":" + ex.LanguageKey;
			object[] args = array;
			string message = root[key, args] ?? ex.LanguageKey;
			_logger.LogError(message);
			ex.SetMessage(message);
		}
		else if (!context.ExceptionHandled)
		{
			_logger.LogError(context.Exception, $"Calling api [{context.HttpContext.Request.Method}] \"{context.HttpContext.Request.Path}\" error");
			context.HttpContext.Response.StatusCode = 500;
			context.Result = new JsonResult(new ErrorInfo
			{
				Code = context.HttpContext.Response.StatusCode,
				Msg = (context.Exception.InnerException?.Message ?? context.Exception.Message),
				Exception = new ExceptionReport(context.Exception)
			});
		}
	}
}
