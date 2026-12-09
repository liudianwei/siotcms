using System;
using System.Threading.Tasks;
using CMS.Framework.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.AOP.Filters;

public class LogExceptionAsyncFilterAttribute : Attribute, IAsyncExceptionFilter, IFilterMetadata
{
	private readonly ILogger<LogExceptionAsyncFilterAttribute> _logger;

	public LogExceptionAsyncFilterAttribute(ILogger<LogExceptionAsyncFilterAttribute> logger)
	{
		_logger = logger;
	}

	public Task OnExceptionAsync(ExceptionContext context)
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
		return Task.CompletedTask;
	}
}
