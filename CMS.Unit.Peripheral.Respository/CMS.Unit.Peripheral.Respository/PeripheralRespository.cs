using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Peripheral.Models;
using CMS.Unit.Peripheral.Respository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Peripheral.Respository;

public class PeripheralRespository<TDbContext> : TimeRepositoryBase<CMS.Unit.Peripheral.Models.Peripheral>, IPeripheralRespository, IRepository<CMS.Unit.Peripheral.Models.Peripheral> where TDbContext : DbContext
{
	public PeripheralRespository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public Task<CMS.Unit.Peripheral.Models.Peripheral?> GetAsync(int id)
	{
		return (from x in AsQueryable()
			where x.Id == id
			select x).FirstOrDefaultAsync();
	}

	public Task<List<CMS.Unit.Peripheral.Models.Peripheral>> SearchAsync(string? keyword)
	{
		if (string.IsNullOrEmpty(keyword))
		{
			return EntityFrameworkQueryableExtensions.ToListAsync(AsQueryable());
		}
		return EntityFrameworkQueryableExtensions.ToListAsync(from x in AsQueryable()
			where x.Name.Contains(keyword)
			select x);
	}

	public async Task<bool> SetEnableAsync(int id, bool enable)
	{
		CMS.Unit.Peripheral.Models.Peripheral peripheral = await GetAsync(id);
		if (peripheral == null)
		{
			return false;
		}
		peripheral.Enable = enable;
		await UpdateAsync(peripheral);
		return true;
	}

	public async Task<bool> SetListenAsync(int id, bool listenAll)
	{
		CMS.Unit.Peripheral.Models.Peripheral peripheral = await GetAsync(id);
		if (peripheral == null)
		{
			return false;
		}
		peripheral.ListenAll = listenAll;
		await UpdateAsync(peripheral);
		return true;
	}

	public async Task UpdateSortAsync(IDictionary<int, int> sortMap)
	{
		foreach (KeyValuePair<int, int> item in sortMap)
		{
			CMS.Unit.Peripheral.Models.Peripheral peripheral = await GetAsync(item.Key);
			if (peripheral != null)
			{
				peripheral.Sort = item.Value;
				await UpdateAsync(peripheral);
			}
		}
	}
}
