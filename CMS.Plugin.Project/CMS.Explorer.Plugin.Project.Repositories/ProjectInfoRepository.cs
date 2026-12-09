using CMS.Explorer.Plugin.Project.Models;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using Microsoft.EntityFrameworkCore;

namespace CMS.Explorer.Plugin.Project.Repositories;

internal class ProjectInfoRepository : TimeRepositoryBase<ProjectInfo>, IProjectInfoRepository, ITimeRepository<ProjectInfo>, IRepository<ProjectInfo>
{
	public ProjectInfoRepository(ProjectDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
