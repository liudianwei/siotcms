using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.RuntimeDb.Models.Entities;

namespace CMS.Unit.Log.Repository.Abstractions;

public interface IDeviceLogRepository : IRepository<DeviceLog>
{
	Task<IEnumerable<DeviceLog>> GetByTimeAsync(DateTime startTime, DateTime stopTime);

	Task<IEnumerable<DeviceLog>> GetByTimeLimitAsync(DateTime startTime, DateTime stopTime, bool IsClosed, int limit);

	Task<int> DeleteBeforeTimeAsync(DateTime time);
}
