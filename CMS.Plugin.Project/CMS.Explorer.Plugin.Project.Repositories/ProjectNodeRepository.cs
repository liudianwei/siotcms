using CMS.Explorer.Plugin.Project.Models;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using Microsoft.EntityFrameworkCore;

namespace CMS.Explorer.Plugin.Project.Repositories;

internal class ProjectNodeRepository : TimeRepositoryBase<ProjectNode>, IProjectNodeRepository, ITimeRepository<ProjectNode>, IRepository<ProjectNode>
{
	public ProjectNodeRepository(ProjectDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
