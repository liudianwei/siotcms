using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Scripts.Models.Entities;
using CMS.Unit.Scripts.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Scripts.Repository;

public class ScriptsInfoRepository<TDbContext> : TimeRepositoryBase<ScriptsInfo>, IScriptsInfoRepository, ITimeRepository<ScriptsInfo>, IRepository<ScriptsInfo> where TDbContext : DbContext
{
	public ScriptsInfoRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
