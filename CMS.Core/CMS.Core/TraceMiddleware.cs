using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace CMS.Core;

internal class TraceMiddleware : IMiddleware
{
	public ILogger<TraceMiddleware> Logger { get; }

	public TraceMiddleware(ILogger<TraceMiddleware> logger)
	{
		Logger = logger;
	}

	public async Task InvokeAsync(HttpContext context, RequestDelegate next)
	{
		string text = Activity.Current?.TraceId.ToString();
		context.Response.Headers["activity-trace-id"] = text;
		await next(context);
	}
}
