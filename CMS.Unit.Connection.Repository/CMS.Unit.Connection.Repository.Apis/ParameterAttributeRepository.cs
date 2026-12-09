using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Connection.Models.Entities.Apis;
using CMS.Unit.Connection.Repository.Abstractions.Apis;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Connection.Repository.Apis;

public class ParameterAttributeRepository<TDbContext> : TimeRepositoryBase<ParameterAttribute>, IParameterAttributeRepository, ITimeRepository<ParameterAttribute>, IRepository<ParameterAttribute> where TDbContext : DbContext
{
	public ParameterAttributeRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
