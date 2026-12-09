using System;
using CMS.Framework.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.AOP.Filters;

public class LogExceptionFilterAttribute : Attribute, IExceptionFilter, IFilterMetadata
{
	private readonly ILogger<LogExceptionFilterAttribute> _logger;

	public LogExceptionFilterAttribute(ILogger<LogExceptionFilterAttribute> logger)
	{
		_logger = logger;
	}

	public void OnException(ExceptionContext context)
	{
		if (!context.ExceptionHandled)
		{
			_logger.LogError(context.Exception, $"Calling api [{context.HttpContext.Request.Method}] \"{context.HttpContext.Request.Path}\" error");
			context.HttpContext.Response.StatusCode = 500;
			context.Result = new JsonResult(new ErrorInfo
			{
				Code = context.HttpContext.Response.StatusCode,
				Msg = context.Exception.Message,
				Exception = new ExceptionReport(context.Exception)
			});
		}
	}
}
