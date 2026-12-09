using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Variable.Repository;

public class VarTagRepository<TDbContext> : TimeRepositoryBase<VarTag>, IVarTagRepository, ITimeRepository<VarTag>, IRepository<VarTag> where TDbContext : DbContext
{
	public VarTagRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
