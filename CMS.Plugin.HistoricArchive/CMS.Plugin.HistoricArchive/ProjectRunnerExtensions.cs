using System.Threading.Tasks;
using CMS.Project.Abstractions;

namespace CMS.Plugin.HistoricArchive;

public static class ProjectRunnerExtensions
{
	public static async Task ReloadDataPipelineServiceAsync(this IProjectServiceRunner runner)
	{
		await runner.ReloadServiceAsync("historicarchive");
	}
}
