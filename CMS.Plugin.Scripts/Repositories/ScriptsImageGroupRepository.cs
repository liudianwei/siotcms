using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Plugin.Scripts.Models;
using Microsoft.EntityFrameworkCore;

namespace CMS.Plugin.Scripts.Repositories;

public class ScriptsImageGroupRepository<TDbContext> : TimeRepositoryBase<ScriptsImageGroup>, IScriptsImageGroupRepository, ITimeRepository<ScriptsImageGroup>, IRepository<ScriptsImageGroup> where TDbContext : DbContext
{
	public ScriptsImageGroupRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
