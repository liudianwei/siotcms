using System;
using System.Threading.Tasks;

namespace CMS.Unit.ScheduledTask.Abstractions;

public interface IScheduledLogService
{
	Task CreateAsync(Guid id, Guid scheduledTaskId, DateTime startTime, bool frequent = false);

	Task UpdateAsync(Guid id, DateTime endTime, bool success);

	Task<int> DeleteBeforeTimeAsync(DateTime time);
}
