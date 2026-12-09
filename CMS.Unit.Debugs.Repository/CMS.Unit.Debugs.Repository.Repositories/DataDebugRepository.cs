using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Debugs.Abstractions.Repositories;
using CMS.Unit.Debugs.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Debugs.Repository.Repositories;

/// <summary>
/// 数据调试仓储实现.
/// </summary>
public class DataDebugRepository<TDbContext> : RepositoryBase<DataDebug>, IDataDebugRepository, IRepository<DataDebug> where TDbContext : DbContext
{
	/// <summary>
	///
	/// </summary>
	/// <param name="dbContext"></param>
	public DataDebugRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
