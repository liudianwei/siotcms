using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Variable.Repository;

public class VarGroupRepository<TDbContext> : TimeRepositoryBase<VarGroup>, IVarGroupRepository, ITimeRepository<VarGroup>, IRepository<VarGroup> where TDbContext : DbContext
{
	public VarGroupRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
