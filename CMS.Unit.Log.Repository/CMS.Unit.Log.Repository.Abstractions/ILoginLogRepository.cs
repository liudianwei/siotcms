using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.RuntimeDb.Models.Entities;

namespace CMS.Unit.Log.Repository.Abstractions;

public interface ILoginLogRepository : IRepository<LoginLog>
{
	Task<IEnumerable<LoginLog>> GetByTimeAsync(DateTime startTime, DateTime stopTime);

	Task<IEnumerable<LoginLog>> GetByTimeLimitAsync(DateTime startTime, DateTime stopTime, bool IsClosed, int limit);

	Task<int> DeleteBeforeTimeAsync(DateTime time);
}
