using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace CMS.Framework.AOP.Filters;

public class LogActionAsyncFilterAttribute : Attribute, IAsyncActionFilter, IFilterMetadata
{
	private readonly ILogger<LogActionAsyncFilterAttribute> _logger;

	public LogActionAsyncFilterAttribute(ILogger<LogActionAsyncFilterAttribute> logger)
	{
		_logger = logger;
	}

	public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
	{
		string value = JsonConvert.SerializeObject(context.ActionArguments);
		_logger.LogInformation($"Before calling api \"{context.HttpContext.Request.Path}\" Arguments:{value}");
		value = ((!((await next()).Result is ObjectResult objectResult)) ? JsonConvert.SerializeObject(context.Result) : JsonConvert.SerializeObject(objectResult.Value));
		_logger.LogInformation($"After calling api \"{context.HttpContext.Request.Path}\" Result:{value}");
	}
}
