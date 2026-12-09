using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.RuntimeDb.Models.Entities;

namespace CMS.Unit.Log.Repository.Abstractions;

public interface IModuleLogRepository : IRepository<ModuleLog>
{
	Task<IEnumerable<ModuleLog>> GetByTimeAsync(DateTime startTime, DateTime stopTime);

	Task<IEnumerable<ModuleLog>> GetByTimeLimitAsync(DateTime startTime, DateTime stopTime, bool IsClosed, int limit);

	Task<int> DeleteBeforeTimeAsync(DateTime time);
}
