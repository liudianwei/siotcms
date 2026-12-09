using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Connection.Models.Entities.Apis;
using CMS.Unit.Connection.Repository.Abstractions.Apis;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Connection.Repository.Apis;

public class GlobalParameterRepository<TDbContext> : TimeRepositoryBase<GlobalParameter>, IGlobalParameterRepository, ITimeRepository<GlobalParameter>, IRepository<GlobalParameter> where TDbContext : DbContext
{
	public GlobalParameterRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
