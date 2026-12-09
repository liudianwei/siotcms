using System.Threading.Tasks;

namespace CMS.Project.Abstractions;

public static class ProjectRunnerExtensions
{
	public static async Task ReloadConnectionPipelineServiceAsync(this IProjectServiceRunner runner)
	{
		await runner.ReloadServiceAsync("connection");
	}

	public static async Task ReloadConnectionUpCloudServiceAsync(this IProjectServiceRunner runner)
	{
		await runner.ReloadServiceAsync("upcloud");
	}
}
