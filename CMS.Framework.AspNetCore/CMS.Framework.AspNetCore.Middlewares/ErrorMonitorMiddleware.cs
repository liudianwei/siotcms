using System.Text.Json;
using System.Threading.Tasks;
using CMS.Framework.AspNetCore.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.AspNetCore.Middlewares;

public class ErrorMonitorMiddleware
{
	private readonly RequestDelegate _next;

	private readonly ILogger _logger;

	public ErrorMonitorMiddleware(RequestDelegate next, ILogger<ErrorMonitorMiddleware> logger)
	{
		_next = next;
		_logger = logger;
	}

	public async Task InvokeAsync(HttpContext context)
	{
		await _next(context);
		if (context.Response.StatusCode >= 400)
		{
			ErrorRequestInfo value = CreateErrorInfo(context);
			_logger.LogWarning(JsonSerializer.Serialize(value));
		}
	}

	private ErrorRequestInfo CreateErrorInfo(HttpContext context)
	{
		return new ErrorRequestInfo
		{
			ContentType = context.Request.ContentType,
			Host = context.Request.Host.Value,
			Method = context.Request.Method,
			RequestPath = context.Request.Path.Value,
			TraceIdentifier = context.TraceIdentifier,
			RemoteAddress = context.Connection.RemoteIpAddress?.ToString(),
			HttpCode = context.Response.StatusCode
		};
	}
}
