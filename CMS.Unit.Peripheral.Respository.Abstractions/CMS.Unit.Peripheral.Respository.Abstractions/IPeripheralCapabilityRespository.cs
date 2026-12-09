using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.Peripheral.Models;
using CMS.Unit.Peripheral.Respository.Abstractions.Models;

namespace CMS.Unit.Peripheral.Respository.Abstractions;

public interface IPeripheralCapabilityRespository : IRepository<PeripheralCapability>
{
	Task<List<PeripheralCapability>> GetByIdAsync(int peripheralId);

	Task<List<ChannelTree>> GetChannelTreesAsync(bool skipDisable, bool skipNoListen, bool onlyRestore, IEnumerable<(string, List<string>)>? restoreCapabilities);

	Task<bool> SetListenAsync(int peripheralId, string capabilityId, bool listen);
}
