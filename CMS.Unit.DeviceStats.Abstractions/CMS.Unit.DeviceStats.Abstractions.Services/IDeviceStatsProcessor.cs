using System;
using System.Threading.Tasks;

namespace CMS.Unit.DeviceStats.Abstractions.Services;

public interface IDeviceStatsProcessor
{
	Task InitializeAsync();

	Task ProcessByStopAsync();

	Task ProcessByMinuteAsync();

	Task ProcessByRunningStateAsync(Guid id);

	Task ProcessByShiftAsync();

	Task ProcessByClearAsync();

	Task ProcessByRangeAsync(string rangeFlag);
}
