using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.Peripheral.Models;

namespace CMS.Unit.Peripheral.Respository.Abstractions;

public interface IPeripheralRespository : IRepository<CMS.Unit.Peripheral.Models.Peripheral>
{
	Task<CMS.Unit.Peripheral.Models.Peripheral?> GetAsync(int id);

	Task<List<CMS.Unit.Peripheral.Models.Peripheral>> SearchAsync(string? keyword);

	Task<bool> SetEnableAsync(int id, bool enable);

	Task<bool> SetListenAsync(int id, bool listenAll);

	Task UpdateSortAsync(IDictionary<int, int> sortMap);
}
