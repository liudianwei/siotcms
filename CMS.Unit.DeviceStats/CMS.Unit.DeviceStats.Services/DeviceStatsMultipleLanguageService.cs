using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.ConfigDb;
using CMS.Unit.DeviceStats.Abstractions.Services;
using CMS.Unit.DeviceStats.Models.Entities;
using CMS.Unit.MultipleLanguage.Abstractions;
using CMS.Unit.MultipleLanguage.Models.Enums;
using CMS.Unit.MultipleLanguage.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.DeviceStats.Services;

public class DeviceStatsMultipleLanguageService : IDeviceStatsMultipleLanguageService
{
	private readonly IMultipleLanguageService _multipleLanguageService;

	private readonly IMappingRepository _mappingRepository;

	private readonly ConfigDbContext _dbContext;

	public DeviceStatsMultipleLanguageService(IMultipleLanguageService multipleLanguageService, IMappingRepository mappingRepository, ConfigDbContext dbContext)
	{
		_multipleLanguageService = multipleLanguageService;
		_mappingRepository = mappingRepository;
		_dbContext = dbContext;
	}

	public async Task SyncOriginalsAsync()
	{
		HashSet<string> set = new HashSet<string> { "未标识" };
		foreach (DeviceTypeItem item in await EntityFrameworkQueryableExtensions.ToListAsync(_dbContext.DeviceTypeItems))
		{
			set.Add(item.Name);
		}
		foreach (DeviceState item2 in await EntityFrameworkQueryableExtensions.ToListAsync(_dbContext.DeviceStates))
		{
			set.Add(item2.StateName);
		}
		foreach (StateType item3 in await EntityFrameworkQueryableExtensions.ToListAsync(_dbContext.StateTypes))
		{
			set.Add(item3.Name);
		}
		foreach (DeviceStatsInfo item4 in await EntityFrameworkQueryableExtensions.ToListAsync(_dbContext.DeviceStatsInfos))
		{
			set.Add(item4.Name);
		}
		await _multipleLanguageService.SyncAsync(MappingType.None, "7b723b70-64c3-3c63-e172-67e43751943a", set.ToArray());
	}

	public async Task InitializeAsync()
	{
		if (!(await HasSyncedAsync()))
		{
			await SyncOriginalsAsync();
		}
	}

	private async Task<bool> HasSyncedAsync()
	{
		return (await _mappingRepository.GetMappingsAsync(MappingType.None, "7b723b70-64c3-3c63-e172-67e43751943a")).Count > 0;
	}
}
