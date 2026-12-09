using CMS.Explorer.Plugin.Project.Models;
using Microsoft.EntityFrameworkCore;

namespace CMS.Explorer.Plugin.Project;

internal class ProjectDbContext : DbContext
{
	public DbSet<ProjectNode> ProjectNodes => Set<ProjectNode>();

	public DbSet<ProjectInfo> ProjectInfos => Set<ProjectInfo>();

	public ProjectDbContext(DbContextOptions<ProjectDbContext> options)
		: base(options)
	{
	}
}
