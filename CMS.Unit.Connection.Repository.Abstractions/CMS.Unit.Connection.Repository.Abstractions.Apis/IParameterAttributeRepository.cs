using CMS.Framework.Repository;
using CMS.Unit.Connection.Models.Entities.Apis;

namespace CMS.Unit.Connection.Repository.Abstractions.Apis;

public interface IParameterAttributeRepository : ITimeRepository<ParameterAttribute>, IRepository<ParameterAttribute>
{
}
