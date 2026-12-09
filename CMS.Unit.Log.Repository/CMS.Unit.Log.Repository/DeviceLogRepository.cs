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

public class DeviceLogRepository : RepositoryBase<DeviceLog>, IDeviceLogRepository, IRepository<DeviceLog>
{
	private readonly RuntimeDbContext _dbContext;

	public DeviceLogRepository(RuntimeDbContext dbContext)
		: base((DbContext)(object)dbContext)
	{
		_dbContext = dbContext;
	}

	public async Task<IEnumerable<DeviceLog>> GetByTimeAsync(DateTime startTime, DateTime stopTime)
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync(from l in _dbContext.DeviceLog.AsNoTracking()
			where l.RecordTime >= startTime && l.RecordTime <= stopTime
			orderby l.RecordTime descending
			select l);
	}

	public async Task<IEnumerable<DeviceLog>> GetByTimeLimitAsync(DateTime startTime, DateTime stopTime, bool IsClosed, int limit)
	{
		return (!IsClosed) ? (await EntityFrameworkQueryableExtensions.ToListAsync((from l in _dbContext.DeviceLog.AsNoTracking()
			where l.RecordTime >= startTime && l.RecordTime < stopTime
			orderby l.RecordTime descending
			select l).Take(limit))) : (await EntityFrameworkQueryableExtensions.ToListAsync((from l in _dbContext.DeviceLog.AsNoTracking()
			where l.RecordTime >= startTime && l.RecordTime <= stopTime
			orderby l.RecordTime descending
			select l).Take(limit)));
	}

	public async Task<int> DeleteBeforeTimeAsync(DateTime time)
	{
		List<DeviceLog> logsToDelete = await EntityFrameworkQueryableExtensions.ToListAsync(_dbContext.DeviceLog.Where((DeviceLog l) => l.RecordTime < time));
		if (logsToDelete.Count == 0)
		{
			return 0;
		}
		_dbContext.DeviceLog.RemoveRange(logsToDelete);
		await ((DbContext)(object)_dbContext).SaveChangesAsync(default(CancellationToken));
		return logsToDelete.Count;
	}
}
