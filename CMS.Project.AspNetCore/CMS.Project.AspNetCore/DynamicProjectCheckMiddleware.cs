using System.Text.Json;
using System.Threading.Tasks;
using CMS.Project.Abstractions;
using CMS.Project.AspNetCore.ResolutionStrategy;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace CMS.Project.AspNetCore;

public class DynamicProjectCheckMiddleware
{
	private readonly RequestDelegate _next;

	private readonly IProjectRunner _projectRunner;

	private readonly IProjectStorage _projectStorage;

	private readonly ILogger _logger;

	public ProjectHttpResolutionStrategy[] HttpResolutionStrategies { get; init; }

	public DynamicProjectCheckMiddleware(RequestDelegate next, IProjectRunner projectRunner, IProjectStorage projectStorage, ILogger<DynamicProjectMiddleware> logger)
	{
		_next = next;
		_projectRunner = projectRunner;
		_projectStorage = projectStorage;
		_logger = logger;
		HttpResolutionStrategies = new ProjectHttpResolutionStrategy[2]
		{
			new ProjectHttpHeadResolutionStrategy(),
			new ProjectHttpQueryResolutionStrategy()
		};
	}

	public Task InvokeAsync(HttpContext context)
	{
		ProjectHttpResolutionStrategy[] httpResolutionStrategies = HttpResolutionStrategies;
		for (int i = 0; i < httpResolutionStrategies.Length; i++)
		{
			string projectIdFromHttpContext = httpResolutionStrategies[i].GetProjectIdFromHttpContext(context);
			if (projectIdFromHttpContext != null && projectIdFromHttpContext != "null")
			{
				Project result = _projectStorage.GetProjectAsync(projectIdFromHttpContext).GetAwaiter().GetResult();
				if (result == null)
				{
					_logger.LogWarning("Project id <" + projectIdFromHttpContext + "> not found");
					return HandleProejctConflictAsync(context);
				}
				context.Features.Set(result);
				break;
			}
		}
		return _next(context);
	}

	private Task HandleProejctConflictAsync(HttpContext context)
	{
		if (context.Response.HasStarted)
		{
			return Task.CompletedTask;
		}
		context.Response.Clear();
		context.Response.StatusCode = 409;
		context.Response.ContentType = "application/json";
		var value = new
		{
			code = context.Response.StatusCode,
			msg = "Projcet Conflict"
		};
		return context.Response.WriteAsync(JsonSerializer.Serialize(value));
	}
}
