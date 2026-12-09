using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Variable.Repository;

public class VarRefTypeRepository<TDbContext> : TimeRepositoryBase<VarRefType>, IVarRefTypeRepository, ITimeRepository<VarRefType>, IRepository<VarRefType> where TDbContext : DbContext
{
	public VarRefTypeRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
