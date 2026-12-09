using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Peripheral.Abstractions;
using CMS.Unit.Peripheral.Models;
using CMS.Unit.Peripheral.Respository.Abstractions;
using CMS.Unit.Peripheral.Respository.Abstractions.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Peripheral.Respository;

public class PeripheralCapabilityRespository<TDbContext> : TimeRepositoryBase<PeripheralCapability>, IPeripheralCapabilityRespository, IRepository<PeripheralCapability> where TDbContext : DbContext
{
	public IEnumerable<IPeripheralProcesserFactory> PeripheralProcesserFactories { get; }

	public ILogger<PeripheralCapabilityRespository<TDbContext>> Logger { get; }

	public PeripheralCapabilityRespository(TDbContext dbContext, IEnumerable<IPeripheralProcesserFactory> peripheralProcesserFactories, ILogger<PeripheralCapabilityRespository<TDbContext>> logger)
		: base((DbContext)dbContext)
	{
		PeripheralProcesserFactories = peripheralProcesserFactories;
		Logger = logger;
	}

	public Task<List<PeripheralCapability>> GetByIdAsync(int peripheralId)
	{
		return EntityFrameworkQueryableExtensions.ToListAsync(from x in AsQueryable()
			where x.PeripheralId == peripheralId
			select x);
	}

	public async Task<bool> SetListenAsync(int peripheralId, string capabilityId, bool listen)
	{
		PeripheralCapability peripheralCapability = await (from x in AsQueryable()
			where x.PeripheralId == peripheralId && x.CapabilityId == capabilityId
			select x).FirstOrDefaultAsync();
		if (peripheralCapability == null)
		{
			return false;
		}
		peripheralCapability.Listen = listen;
		await UpdateAsync(peripheralCapability);
		return true;
	}

	public async Task<List<ChannelTree>> GetChannelTreesAsync(bool skipDisable, bool skipNoListen, bool onlyRestore, IEnumerable<(string, List<string>)>? restoreCapabilities)
	{
		IQueryable<CMS.Unit.Peripheral.Models.Peripheral> source = DbContext.Set<CMS.Unit.Peripheral.Models.Peripheral>();
		if (skipDisable)
		{
			source = source.Where((CMS.Unit.Peripheral.Models.Peripheral x) => x.Enable);
		}
		List<CMS.Unit.Peripheral.Models.Peripheral> alls = await EntityFrameworkQueryableExtensions.ToListAsync(source);
		IQueryable<PeripheralCapability> source2 = AsQueryable();
		if (skipNoListen)
		{
			source2 = source2.Where((PeripheralCapability x) => x.Listen);
		}
		List<PeripheralCapability> allCapabilities = await EntityFrameworkQueryableExtensions.ToListAsync(source2);
		List<ChannelTree> trees = new List<ChannelTree>();
		foreach (CMS.Unit.Peripheral.Models.Peripheral item in alls)
		{
			IPeripheralProcesserFactory factory = PeripheralProcesserFactories.FirstOrDefault((IPeripheralProcesserFactory x) => x.HandlerId == item.HandlerId);
			if (factory == null)
			{
				Logger.LogWarning($"Fail to get handler {item.HandlerId} with id {item.Id}");
				continue;
			}
			List<(string, string)> source3 = await factory.GetChannelInfosAsync(item);
			List<PeripheralCapability> capabilities = (from x in allCapabilities
				where x.PeripheralId == item.Id && item.ListenAll
				orderby x.Sort
				select x).ToList();
			ChannelTree channelTree = new ChannelTree
			{
				PeripheralId = item.Id,
				PeripheralName = item.Name,
				Channels = source3.Select(((string id, string name) x) =>
				{
					List<ChannelTreeCapability> list = (from y in capabilities
						orderby y.Sort
						select new ChannelTreeCapability
						{
							Id = y.Id,
							CapabilityId = y.CapabilityId,
							CapabilityName = y.CapabilityName
						}).ToList();
					if (onlyRestore)
					{
						IEnumerable<(string, List<string>)>? enumerable = restoreCapabilities;
						(string, List<string>)? setting = ((enumerable != null) ? new (string, List<string>)?(enumerable.FirstOrDefault(((string, List<string>) tuple) => tuple.Item1 == item.HandlerId)) : (((string, List<string>)?)null));
						if (setting.HasValue)
						{
							list = list.Where((ChannelTreeCapability channelTreeCapability) => setting.Value.Item2.Contains(channelTreeCapability.CapabilityId)).ToList();
						}
					}
					foreach (ChannelTreeCapability item2 in list)
					{
						PeripheralCapability peripheralCapability = capabilities.FirstOrDefault((PeripheralCapability peripheralCapability2) => peripheralCapability2.Id == item2.Id);
						if (peripheralCapability != null)
						{
							item2.IsDeviceCapability = factory.IsDeviceCapability(peripheralCapability);
						}
					}
					return new ChannelTreeItem
					{
						ChannelId = x.id,
						ChannelName = x.name,
						Capabilities = list
					};
				}).ToList()
			};
			if (channelTree.Channels.Count != 0)
			{
				trees.Add(channelTree);
			}
		}
		return trees;
	}
}
