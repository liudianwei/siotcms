using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Debugs.Abstractions.Repositories;
using CMS.Unit.Debugs.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Debugs.Repository.Repositories;

/// <summary>
/// 事件调试仓储实现.
/// </summary>
public class EventDebugRepository<TDbContext> : RepositoryBase<EventDebug>, IEventDebugRepository, IRepository<EventDebug> where TDbContext : DbContext
{
	/// <summary>
	///
	/// </summary>
	/// <param name="dbContext"></param>
	public EventDebugRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
