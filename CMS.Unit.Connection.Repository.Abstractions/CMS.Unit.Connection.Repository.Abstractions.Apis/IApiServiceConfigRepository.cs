using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.Connection.Models.Entities.Apis;

namespace CMS.Unit.Connection.Repository.Abstractions.Apis;

public interface IApiServiceConfigRepository : ITimeRepository<ApiServiceConfig>, IRepository<ApiServiceConfig>
{
	Task<ApiServiceConfig?> FindByNameAsync(string name);

	Task<ApiServiceConfig?> GetMaxSortAsync();
}
