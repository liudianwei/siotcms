using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.RuntimeDB;
using CMS.RuntimeDb.Models.Entities;
using CMS.Unit.Log.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Log.Repository;

public class ModuleLogRepository : RepositoryBase<ModuleLog>, IModuleLogRepository, IRepository<ModuleLog>
{
	private readonly RuntimeDbContext _dbContext;

	public ModuleLogRepository(RuntimeDbContext dbContext)
		: base((DbContext)(object)dbContext)
	{
		_dbContext = dbContext;
	}

	public async Task<IEnumerable<ModuleLog>> GetByTimeAsync(DateTime startTime, DateTime stopTime)
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync(from l in _dbContext.ModuleLog.AsNoTracking()
			where l.RecordTime >= startTime && l.RecordTime <= stopTime
			orderby l.RecordTime descending
			select l);
	}

	public async Task<IEnumerable<ModuleLog>> GetByTimeLimitAsync(DateTime startTime, DateTime stopTime, bool IsClosed, int limit)
	{
		return (!IsClosed) ? (await EntityFrameworkQueryableExtensions.ToListAsync((from l in _dbContext.ModuleLog.AsNoTracking()
			where l.RecordTime >= startTime && l.RecordTime < stopTime
			orderby l.RecordTime descending
			select l).Take(limit))) : (await EntityFrameworkQueryableExtensions.ToListAsync((from l in _dbContext.ModuleLog.AsNoTracking()
			where l.RecordTime >= startTime && l.RecordTime <= stopTime
			orderby l.RecordTime descending
			select l).Take(limit)));
	}

	public async Task<int> DeleteBeforeTimeAsync(DateTime time)
	{
		List<ModuleLog> list = await EntityFrameworkQueryableExtensions.ToListAsync(_dbContext.ModuleLog.Where((ModuleLog l) => l.RecordTime < time));
		if (list.Count == 0)
		{
			return 0;
		}
		_dbContext.ModuleLog.RemoveRange(list);
		return await ((DbContext)(object)_dbContext).SaveChangesAsync(default(CancellationToken));
	}
}
