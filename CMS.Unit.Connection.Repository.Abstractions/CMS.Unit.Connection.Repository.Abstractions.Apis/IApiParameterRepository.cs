using CMS.Framework.Repository;
using CMS.Unit.Connection.Models.Entities.Apis;

namespace CMS.Unit.Connection.Repository.Abstractions.Apis;

public interface IApiParameterRepository : ITimeRepository<ApiParameter>, IRepository<ApiParameter>
{
}
