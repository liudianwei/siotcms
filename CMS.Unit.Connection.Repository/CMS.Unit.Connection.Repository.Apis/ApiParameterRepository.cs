using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Connection.Models.Entities.Apis;
using CMS.Unit.Connection.Repository.Abstractions.Apis;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Connection.Repository.Apis;

public class ApiParameterRepository<TDbContext> : TimeRepositoryBase<ApiParameter>, IApiParameterRepository, ITimeRepository<ApiParameter>, IRepository<ApiParameter> where TDbContext : DbContext
{
	public ApiParameterRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
