using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Scripts.Models.Entities;
using CMS.Unit.Scripts.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Scripts.Repository;

public class ScriptsSettingsRepository<TDbContext> : TimeRepositoryBase<ScriptsSettings>, IScriptsSettingsRepository, ITimeRepository<ScriptsSettings>, IRepository<ScriptsSettings> where TDbContext : DbContext
{
	public ScriptsSettingsRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
