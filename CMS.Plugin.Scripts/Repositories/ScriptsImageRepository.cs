using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Plugin.Scripts.Models;
using Microsoft.EntityFrameworkCore;

namespace CMS.Plugin.Scripts.Repositories;

public class ScriptsImageRepository<TDbContext> : TimeRepositoryBase<ScriptsImage>, IScriptsImageRepository, ITimeRepository<ScriptsImage>, IRepository<ScriptsImage> where TDbContext : DbContext
{
	public ScriptsImageRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
