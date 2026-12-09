using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CMS.Unit.Peripheral.Models;

namespace CMS.Unit.Peripheral.Abstractions;

public interface IPeripheralProcesserFactory
{
	string HandlerId { get; }

	IEnumerable<string> GetSupportRestoreCapabilitiesIds();

	IEnumerable<string> GetSupportCapabilitiesIds();

	Task<CMS.Unit.Peripheral.Models.Peripheral> CreatingAsync(CMS.Unit.Peripheral.Models.Peripheral peripheral);

	Task<CMS.Unit.Peripheral.Models.Peripheral> UpdatingAsync(CMS.Unit.Peripheral.Models.Peripheral peripheral);

	Task<PeripheralCapability> CreatingCapabilityAsync(CMS.Unit.Peripheral.Models.Peripheral peripheral, PeripheralCapability capability, string? paramter);

	Task<IPeripheralProcesser> CreateAsync(StartPeripheralContext context, CancellationToken token = default(CancellationToken));

	Task<List<(string id, string name)>> GetChannelInfosAsync(CMS.Unit.Peripheral.Models.Peripheral peripheral);

	Task<IPeripheralEventProvider> GetPeripheralEventProviderAsync(IServiceProvider provider, CancellationToken token = default(CancellationToken));

	Task<List<PeripheralCapability>> GetCapabilitiesAsync(List<PeripheralCapability> capabilities);

	bool IsDeviceCapability(PeripheralCapability capability);
}
