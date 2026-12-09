using CMS.Project.Abstractions;
using CMS.Project.Store.SQLite;

namespace Microsoft.Extensions.DependencyInjection;

public static class ProjectServiceCollectionExtensions
{
	public static IServiceCollection AddSQLiteProjectFile(this IServiceCollection services)
	{
		services.AddTransient<IProjectFile, SQLiteProjectFile>();
		return services;
	}
}
