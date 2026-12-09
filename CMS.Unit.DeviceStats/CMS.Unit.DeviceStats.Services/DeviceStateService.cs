using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ao.Lang;
using AutoMapper;
using CMS.ConfigDb;
using CMS.Framework.Exceptions;
using CMS.Unit.DeviceStats.Abstractions.Services;
using CMS.Unit.DeviceStats.Models.Dtos;
using CMS.Unit.DeviceStats.Models.Entities;
using CMS.Unit.DeviceStats.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.DeviceStats.Services;

public class DeviceStateService : IDeviceStateService
{
	private readonly ConfigDbContext _dbContext;

	private readonly IMapper _mapper;

	private readonly ILanguageRoot _lang;

	private readonly IDeviceStatsSettingService _settingService;

	private readonly IDeviceStatsMultipleLanguageService _multipleLanguageService;

	public DeviceStateService(ConfigDbContext dbContext, IMapper mapper, ILanguageRoot lang, IDeviceStatsSettingService settingService, IDeviceStatsMultipleLanguageService multipleLanguageService)
	{
		_dbContext = dbContext;
		_mapper = mapper;
		_lang = lang;
		_settingService = settingService;
		_multipleLanguageService = multipleLanguageService;
	}

	public async Task<IEnumerable<DeviceStateDto>> GetAllAsync()
	{
		List<DeviceState> source = await _dbContext.DeviceStates.OrderBy((DeviceState a) => a.SortOrder).ToListAsync();
		return _mapper.Map<IEnumerable<DeviceStateDto>>(source);
	}

	public async Task<IEnumerable<DeviceStateDto>> SaveAllAsync(IEnumerable<DeviceStateDto> dtos)
	{
		List<DeviceStateDto> dtoList = dtos.ToList();
		if ((await _settingService.GetSettingAsync()).StateVariableType == StateVariableType.Integer)
		{
			HashSet<int> hashSet = new HashSet<int>();
			foreach (DeviceStateDto item2 in dtoList)
			{
				if (!int.TryParse(item2.Value, out var result))
				{
					throw new CMSArgumentException(_lang["DeviceStats:DeviceState:ValueMustBeInt", Array.Empty<object>()]);
				}
				if (!hashSet.Add(result))
				{
					throw new CMSArgumentException(_lang["DeviceStats:DeviceState:ValueMustBeUnique", Array.Empty<object>()]);
				}
			}
		}
		int num = 0;
		HashSet<string> hashSet2 = new HashSet<string>();
		foreach (DeviceStateDto item3 in dtoList)
		{
			item3.SortOrder = num++;
			if (!hashSet2.Add(item3.StateName))
			{
				throw new CMSArgumentException(_lang["DeviceStats:DeviceState:StateMustBeUnique", Array.Empty<object>()]);
			}
		}
		List<DeviceState> updatingEntities = new List<DeviceState>();
		List<DeviceState> insertingEntities = new List<DeviceState>();
		List<DeviceState> oldEntities = await _dbContext.DeviceStates.ToListAsync();
		foreach (DeviceStateDto dto in dtoList)
		{
			DeviceState item;
			if (!dto.Id.HasValue)
			{
				item = CreateEntity(dto);
				insertingEntities.Add(item);
				continue;
			}
			item = oldEntities.FirstOrDefault((DeviceState a) =>
			{
				Guid id = a.Id;
				Guid? id2 = dto.Id;
				return id == id2;
			});
			if (item == null)
			{
				item = CreateEntity(dto);
				insertingEntities.Add(item);
				continue;
			}
			_mapper.Map(dto, item);
			item.UpdateTime = DateTime.Now;
			updatingEntities.Add(item);
			oldEntities.Remove(item);
		}
		if (oldEntities.Count > 0)
		{
			if (oldEntities.Any((DeviceState a) => a.Systematic))
			{
				throw new CMSArgumentException(_lang["DeviceStats:DeviceState:CannotDeleteSystematic", Array.Empty<object>()]);
			}
			List<Guid> deletingIds = oldEntities.Select((DeviceState a) => a.Id).ToList();
			if (await _dbContext.StateTypes.Where((StateType a) => deletingIds.Contains(a.StateId)).CountAsync() > 0)
			{
				throw new CMSArgumentException(_lang["DeviceStats:DeviceState:CannotDeleteInUse", Array.Empty<object>()]);
			}
		}
		_dbContext.DeviceStates.RemoveRange(oldEntities);
		_dbContext.DeviceStates.UpdateRange(updatingEntities);
		await _dbContext.DeviceStates.AddRangeAsync(insertingEntities);
		await _dbContext.SaveChangesAsync();
		await _multipleLanguageService.SyncOriginalsAsync();
		return await GetAllAsync();
	}

	public async Task DeleteAsync(Guid id)
	{
		DeviceState entity = await _dbContext.DeviceStates.FirstOrDefaultAsync((DeviceState a) => a.Id == id);
		if (entity != null)
		{
			if (await _dbContext.StateTypes.Where((StateType a) => a.StateId == id).CountAsync() > 0)
			{
				throw new CMSArgumentException(_lang["DeviceStats:DeviceState:CannotDeleteInUse", Array.Empty<object>()]);
			}
			if (entity.Systematic)
			{
				throw new CMSArgumentException(_lang["DeviceStats:DeviceState:CannotDeleteSystematic", Array.Empty<object>()]);
			}
			_dbContext.DeviceStates.Remove(entity);
			await _dbContext.SaveChangesAsync();
			await _multipleLanguageService.SyncOriginalsAsync();
		}
	}

	private DeviceState CreateEntity(DeviceStateDto dto)
	{
		DateTime now = DateTime.Now;
		DeviceState deviceState = _mapper.Map<DeviceState>(dto);
		deviceState.Id = Guid.NewGuid();
		deviceState.SystemName = "自定义";
		deviceState.Systematic = false;
		deviceState.CreationTime = now;
		deviceState.UpdateTime = now;
		return deviceState;
	}
}
