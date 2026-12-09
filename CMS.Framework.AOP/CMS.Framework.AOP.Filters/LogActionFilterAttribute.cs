using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace CMS.Framework.AOP.Filters;

public class LogActionFilterAttribute : Attribute, IActionFilter, IFilterMetadata
{
	private readonly ILogger<LogActionFilterAttribute> _logger;

	public LogActionFilterAttribute(ILogger<LogActionFilterAttribute> logger)
	{
		_logger = logger;
	}

	public void OnActionExecuting(ActionExecutingContext context)
	{
		string value = JsonConvert.SerializeObject(context.ActionArguments);
		_logger.LogInformation($"Before calling api \"{context.HttpContext.Request.Path}\" Arguments:{value}");
	}

	public void OnActionExecuted(ActionExecutedContext context)
	{
		string value = ((!(context.Result is ObjectResult objectResult)) ? JsonConvert.SerializeObject(context.Result) : JsonConvert.SerializeObject(objectResult.Value));
		_logger.LogInformation($"After calling api \"{context.HttpContext.Request.Path}\" finish Return value:{value}");
	}
}
