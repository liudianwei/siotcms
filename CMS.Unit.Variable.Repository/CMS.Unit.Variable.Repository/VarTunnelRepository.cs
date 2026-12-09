using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Variable.Repository;

public class VarTunnelRepository<TDbContext> : TimeRepositoryBase<VarTunnel>, IVarTunnelRepository, ITimeRepository<VarTunnel>, IRepository<VarTunnel> where TDbContext : DbContext
{
	public VarTunnelRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
