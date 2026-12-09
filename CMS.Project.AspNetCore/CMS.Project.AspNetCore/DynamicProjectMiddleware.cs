using System.Threading.Tasks;
using CMS.Project.Abstractions;
using CMS.Project.AspNetCore.ResolutionStrategy;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace CMS.Project.AspNetCore;

public class DynamicProjectMiddleware
{
	private readonly RequestDelegate _next;

	private readonly IProjectStorage _projectStorage;

	private readonly IProjectRunner _projectRunner;

	private readonly ILogger _logger;

	public ProjectHttpResolutionStrategy[] HttpResolutionStrategies { get; init; }

	public DynamicProjectMiddleware(RequestDelegate next, IProjectStorage projectStorage, IProjectRunner projectRunner, ILogger<DynamicProjectMiddleware> logger)
	{
		_next = next;
		_projectStorage = projectStorage;
		_projectRunner = projectRunner;
		_logger = logger;
		HttpResolutionStrategies = new ProjectHttpResolutionStrategy[2]
		{
			new ProjectHttpHeadResolutionStrategy(),
			new ProjectHttpQueryResolutionStrategy()
		};
	}

	public async Task InvokeAsync(HttpContext context)
	{
		ProjectHttpResolutionStrategy[] httpResolutionStrategies = HttpResolutionStrategies;
		for (int i = 0; i < httpResolutionStrategies.Length; i++)
		{
			Project project = await httpResolutionStrategies[i].ResolveProjectAsync(context, _projectStorage);
			if (project != null)
			{
				if (_projectRunner.Current != project || _projectRunner.CurrentState == ProjectState.Stopped)
				{
					await _projectRunner.RunAsync(project);
				}
				break;
			}
		}
		await _next(context);
	}
}
