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
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.DeviceStats.Services;

public class StateTypeService : IStateTypeService
{
	private readonly ConfigDbContext _dbContext;

	private readonly IMapper _mapper;

	private readonly ILanguageRoot _lang;

	private IDeviceStatsMultipleLanguageService _multipleLanguageService;

	public StateTypeService(ConfigDbContext dbContext, IMapper mapper, ILanguageRoot lang, IDeviceStatsMultipleLanguageService multipleLanguageService)
	{
		_dbContext = dbContext;
		_mapper = mapper;
		_lang = lang;
		_multipleLanguageService = multipleLanguageService;
	}

	public async Task<IEnumerable<StateTypeDto>> GetAllAsync()
	{
		List<StateType> source = await _dbContext.StateTypes.OrderBy((StateType a) => a.SortOrder).ToListAsync();
		List<StateTypeDto> dtos = _mapper.Map<List<StateTypeDto>>(source);
		await WrapStateNamesAsync(dtos);
		return dtos;
	}

	public async Task<IEnumerable<StateTypeDto>> SaveAllAsync(IEnumerable<StateTypeDto> dtos)
	{
		List<StateTypeDto> dtoList = dtos.ToList();
		List<DeviceState> source = await _dbContext.DeviceStates.ToListAsync();
		int num = 1;
		HashSet<string> hashSet = new HashSet<string>();
		HashSet<string> hashSet2 = new HashSet<string>();
		foreach (StateTypeDto dto in dtoList)
		{
			if (string.IsNullOrWhiteSpace(dto.Name))
			{
				throw new CMSArgumentException(_lang["DeviceStats:StateType:NameMustNotBeEmpty", Array.Empty<object>()]);
			}
			if (string.IsNullOrWhiteSpace(dto.Value))
			{
				throw new CMSArgumentException(_lang["DeviceStats:StateType:ValueMustNotBeEmpty", Array.Empty<object>()]);
			}
			if (!hashSet.Add(dto.Name))
			{
				throw new CMSArgumentException(_lang["DeviceStats:StateType:NameMustBeUnique", Array.Empty<object>()]);
			}
			if (!hashSet2.Add(dto.Value))
			{
				throw new CMSArgumentException(_lang["DeviceStats:StateType:ValueMustBeUnique", Array.Empty<object>()]);
			}
			if (source.FirstOrDefault((DeviceState a) => a.Id == dto.StateId) == null)
			{
				throw new CMSArgumentException(_lang["DeviceStats:StateType:StateNotExists", Array.Empty<object>()]);
			}
			dto.SortOrder = num++;
		}
		List<StateType> insertingEntities = new List<StateType>();
		List<StateType> updatingEntities = new List<StateType>();
		List<StateType> list = await _dbContext.StateTypes.ToListAsync();
		foreach (StateTypeDto dto2 in dtoList)
		{
			StateType item;
			if (!dto2.Id.HasValue)
			{
				item = CreateEntity(dto2);
				insertingEntities.Add(item);
				continue;
			}
			item = list.FirstOrDefault((StateType a) =>
			{
				Guid id = a.Id;
				Guid? id2 = dto2.Id;
				return id == id2;
			});
			if (item == null)
			{
				item = CreateEntity(dto2);
				insertingEntities.Add(item);
			}
			else
			{
				_mapper.Map(dto2, item);
				updatingEntities.Add(item);
				list.Remove(item);
			}
		}
		foreach (StateType item2 in list)
		{
			await DeleteAsync(item2);
		}
		await _dbContext.StateTypes.AddRangeAsync(insertingEntities);
		_dbContext.StateTypes.UpdateRange(updatingEntities);
		await _dbContext.SaveChangesAsync();
		await _multipleLanguageService.SyncOriginalsAsync();
		return await GetAllAsync();
	}

	public async Task<StateTypeDto> CreateAsync(string name)
	{
		if (await IsNameExistAsync(name))
		{
			throw new CMSArgumentException(_lang["DeviceStats:StateType:NameMustBeUnique", Array.Empty<object>()]);
		}
		int sortOrder = await GetMaxSortOrderAsync() + 1;
		StateType entity = new StateType
		{
			Name = name,
			SortOrder = sortOrder,
			CreationTime = DateTime.Now
		};
		await _dbContext.StateTypes.AddAsync(entity);
		await _dbContext.SaveChangesAsync();
		await _multipleLanguageService.SyncOriginalsAsync();
		return _mapper.Map<StateTypeDto>(entity);
	}

	public async Task<StateTypeDto> UpdateAsync(StateTypeDto dto)
	{
		StateType entity = await _dbContext.StateTypes.FirstOrDefaultAsync((StateType a) => a.Id == dto.Id);
		if (entity == null)
		{
			throw new CMSArgumentException(_lang["DeviceStats:StateType:NotExists", Array.Empty<object>()]);
		}
		entity.Name = dto.Name;
		_dbContext.Update(entity);
		await _dbContext.SaveChangesAsync();
		await _multipleLanguageService.SyncOriginalsAsync();
		return _mapper.Map<StateTypeDto>(entity);
	}

	public async Task DeleteAsync(Guid id)
	{
		StateType stateType = await _dbContext.StateTypes.FirstOrDefaultAsync((StateType a) => a.Id == id);
		if (stateType != null)
		{
			await DeleteAsync(stateType);
			await _multipleLanguageService.SyncOriginalsAsync();
		}
	}

	private async Task DeleteAsync(StateType entity)
	{
		List<StateReason> entities = await _dbContext.StateReasons.Where((StateReason a) => a.TypeId == entity.Id).ToListAsync();
		_dbContext.StateReasons.RemoveRange(entities);
		_dbContext.StateTypes.Remove(entity);
		await _dbContext.SaveChangesAsync();
	}

	private async Task<bool> IsNameExistAsync(string name)
	{
		return await _dbContext.StateTypes.AnyAsync((StateType a) => a.Name == name);
	}

	private async Task<int> GetMaxSortOrderAsync()
	{
		return (await _dbContext.StateTypes.OrderBy((StateType a) => a.SortOrder).FirstOrDefaultAsync())?.SortOrder ?? 0;
	}

	private StateType CreateEntity(StateTypeDto dto)
	{
		StateType stateType = _mapper.Map<StateType>(dto);
		stateType.Id = Guid.NewGuid();
		stateType.CreationTime = DateTime.Now;
		return stateType;
	}

	private async Task WrapStateNamesAsync(List<StateTypeDto> dtos)
	{
		List<DeviceState> source = await _dbContext.DeviceStates.ToListAsync();
		foreach (StateTypeDto dto in dtos)
		{
			DeviceState deviceState = source.FirstOrDefault((DeviceState a) => a.Id == dto.StateId);
			if (deviceState != null)
			{
				dto.StateName = deviceState.StateName;
			}
		}
	}
}
