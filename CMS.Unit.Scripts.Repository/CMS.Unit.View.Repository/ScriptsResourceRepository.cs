using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Scripts.Models.Entities;
using CMS.Unit.Scripts.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.View.Repository;

public class ScriptsResourceRepository<TDbContext> : TimeRepositoryBase<ScriptsResource>, IScriptsResourceRepository, ITimeRepository<ScriptsResource>, IRepository<ScriptsResource> where TDbContext : DbContext
{
	public ScriptsResourceRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
