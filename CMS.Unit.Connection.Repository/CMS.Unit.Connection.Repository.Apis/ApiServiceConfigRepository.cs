using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Connection.Models.Entities.Apis;
using CMS.Unit.Connection.Repository.Abstractions.Apis;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Connection.Repository.Apis;

public class ApiServiceConfigRepository<TDbContext> : TimeRepositoryBase<ApiServiceConfig>, IApiServiceConfigRepository, ITimeRepository<ApiServiceConfig>, IRepository<ApiServiceConfig> where TDbContext : DbContext
{
	public ApiServiceConfigRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public async Task<ApiServiceConfig?> FindByNameAsync(string name)
	{
		return await AsQueryable().FirstOrDefaultAsync((ApiServiceConfig t) => t.Name == name);
	}

	public async Task<ApiServiceConfig?> GetMaxSortAsync()
	{
		return await (from t in AsQueryable()
			orderby t.Sort descending
			select t).FirstOrDefaultAsync();
	}
}
