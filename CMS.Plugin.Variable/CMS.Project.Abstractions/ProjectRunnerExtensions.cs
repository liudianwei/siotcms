using System.Threading.Tasks;

namespace CMS.Project.Abstractions;

internal static class ProjectRunnerExtensions
{
	public static async Task ReloadVariableServiceAsync(this IProjectServiceRunner runner)
	{
		await runner.ReloadServiceAsync("var");
	}
}
