using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Variable.Repository;

public class VarHeartbeatRepository<TDbContext> : TimeRepositoryBase<VarHeartbeat>, IVarHeartbeatRepository, ITimeRepository<VarHeartbeat>, IRepository<VarHeartbeat> where TDbContext : DbContext
{
	public VarHeartbeatRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
