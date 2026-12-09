using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Connection.Models.Entities.Apis;
using CMS.Unit.Connection.Repository.Abstractions.Apis;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Connection.Repository.Apis;

public class GlobalParameterAdjustRepository<TDbContext> : TimeRepositoryBase<GlobalParameterAdjust>, IGlobalParameterAdjustRepository, ITimeRepository<GlobalParameterAdjust>, IRepository<GlobalParameterAdjust> where TDbContext : DbContext
{
	public GlobalParameterAdjustRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
