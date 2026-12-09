using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.Abstractions.Services;
using CMS.Unit.Alarm.Models;
using CMS.Unit.MultipleLanguage.Abstractions;
using CMS.Unit.MultipleLanguage.Models.Enums;
using CMS.Unit.MultipleLanguage.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Alarm;

public class AlarmMultipleLanguageService : IAlarmMultipleLanguageService
{
	private readonly IMultipleLanguageService _multipleLanguageService;

	private readonly IAlarmGroupRepository _alarmGroupRepository;

	private readonly IAlarmLevelRepository _alarmLevelRepository;

	private readonly IAlarmTypeGroupRepository _alarmTypeGroupRepository;

	private readonly IAlarmTypeRepository _alarmTypeRepository;

	private readonly IAlarmPointRepository _alarmPointRepository;

	private readonly IMappingRepository _mappingRepository;

	public AlarmMultipleLanguageService(IMultipleLanguageService multipleLanguageService, IAlarmGroupRepository alarmGroupRepository, IAlarmLevelRepository alarmLevelRepository, IAlarmTypeGroupRepository alarmTypeGroupRepository, IAlarmTypeRepository alarmTypeRepository, IAlarmPointRepository alarmPointRepository, IMappingRepository mappingRepository)
	{
		_multipleLanguageService = multipleLanguageService;
		_alarmGroupRepository = alarmGroupRepository;
		_alarmLevelRepository = alarmLevelRepository;
		_alarmTypeGroupRepository = alarmTypeGroupRepository;
		_alarmTypeRepository = alarmTypeRepository;
		_alarmPointRepository = alarmPointRepository;
		_mappingRepository = mappingRepository;
	}

	public async Task SyncOriginalsAsync()
	{
		HashSet<string> set = new HashSet<string> { "已恢复", "未恢复" };
		foreach (AlarmGroup item in await EntityFrameworkQueryableExtensions.ToListAsync(_alarmGroupRepository.AsQueryable()))
		{
			set.Add(item.Name);
		}
		foreach (AlarmLevel item2 in await EntityFrameworkQueryableExtensions.ToListAsync(_alarmLevelRepository.AsQueryable()))
		{
			set.Add(item2.Name);
		}
		foreach (AlarmTypeGroup item3 in await EntityFrameworkQueryableExtensions.ToListAsync(_alarmTypeGroupRepository.AsQueryable()))
		{
			set.Add(item3.Name);
		}
		foreach (AlarmType item4 in await EntityFrameworkQueryableExtensions.ToListAsync(_alarmTypeRepository.AsQueryable()))
		{
			set.Add(item4.Name);
		}
		foreach (AlarmPoint item5 in await EntityFrameworkQueryableExtensions.ToListAsync(_alarmPointRepository.AsQueryable()))
		{
			set.Add(item5.Name);
			set.Add(item5.Content);
			if (!string.IsNullOrWhiteSpace(item5.Remark))
			{
				set.Add(item5.Remark);
			}
		}
		await _multipleLanguageService.SyncAsync(MappingType.None, "86a984e9-508d-4b7c-a3a9-212a4330d75a", set.ToArray());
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
		return (await _mappingRepository.GetMappingsAsync(MappingType.None, "86a984e9-508d-4b7c-a3a9-212a4330d75a")).Count > 0;
	}
}
