using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Variable.Repository;

public class VarRefTypeTemplateRepository<TDbContext> : TimeRepositoryBase<VarRefTypeTemplate>, IVarRefTypeTemplateRepository, ITimeRepository<VarRefTypeTemplate>, IRepository<VarRefTypeTemplate> where TDbContext : DbContext
{
	public VarRefTypeTemplateRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
