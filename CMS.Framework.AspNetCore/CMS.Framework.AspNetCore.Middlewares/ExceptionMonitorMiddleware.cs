using System;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Framework.Models;
using CMS.Project;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.AspNetCore.Middlewares;

public class ExceptionMonitorMiddleware
{
	private readonly RequestDelegate _next;

	private readonly ILogger _logger;

	public ExceptionMonitorMiddleware(RequestDelegate next, ILogger<ExceptionMonitorMiddleware> logger)
	{
		_next = next ?? throw new ArgumentNullException("next");
		_logger = logger ?? throw new ArgumentNullException("logger");
	}

	public async Task InvokeAsync(HttpContext context)
	{
		try
		{
			await _next(context);
		}
		catch (Exception ex)
		{
			bool redirect = false;
			if (ex is ProjectNotFoundException || ex.InnerException is ProjectNotFoundException)
			{
				redirect = true;
			}
			await HandleExceptionAsync(context, ex, redirect);
		}
	}

	private Task HandleExceptionAsync(HttpContext context, Exception exception, bool redirect = false)
	{
		_logger.LogError(exception, exception.Message);
		if (context.Response.HasStarted)
		{
			return Task.CompletedTask;
		}
		context.Response.Clear();
		context.Response.StatusCode = (redirect ? 310 : 500);
		context.Response.ContentType = "application/json";
		ErrorInfo value = new ErrorInfo
		{
			Code = context.Response.StatusCode,
			Msg = exception.Message,
			Exception = exception.CreateReport()
		};
		return context.Response.WriteAsync(JsonSerializer.Serialize(value, new JsonSerializerOptions
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase
		}));
	}
}
