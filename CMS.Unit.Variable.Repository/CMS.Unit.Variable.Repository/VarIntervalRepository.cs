using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Variable.Repository;

public class VarIntervalRepository<TDbContext> : TimeRepositoryBase<VarInterval>, IVarIntervalRepository, ITimeRepository<VarInterval>, IRepository<VarInterval> where TDbContext : DbContext
{
	public VarIntervalRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
