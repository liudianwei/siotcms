using System.Threading;
using System.Threading.Tasks;

namespace CMS.Unit.Peripheral.Abstractions;

public interface IPeripheralEventProvider
{
	Task<PeripheralStats> GetPeripheralStatsAsync(string parameters, CancellationToken token = default(CancellationToken));

	Task<bool> TestConnectAsync(string parameters, CancellationToken token = default(CancellationToken));

	Task UpdateCapabilityAsync(UpdateCapabilityContext context, CancellationToken token = default(CancellationToken));
}
