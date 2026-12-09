using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Connection.Models.Entities.Apis;
using CMS.Unit.Connection.Repository.Abstractions.Apis;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Connection.Repository.Apis;

public class ApiConfigRepository<TDbContext> : TimeRepositoryBase<ApiConfig>, IApiConfigRepository, ITimeRepository<ApiConfig>, IRepository<ApiConfig> where TDbContext : DbContext
{
	public ApiConfigRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
