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

public class DeviceTypeService : IDeviceTypeService
{
	private readonly ConfigDbContext _dbContext;

	private readonly IMapper _mapper;

	private readonly ILanguageRoot _lang;

	private readonly IDataService _dataService;

	public DeviceTypeService(ConfigDbContext dbContext, IMapper mapper, ILanguageRoot lang, IDataService dataService)
	{
		_dbContext = dbContext;
		_mapper = mapper;
		_lang = lang;
		_dataService = dataService;
	}

	public async Task<IEnumerable<DeviceTypeDto>> GetAllAsync()
	{
		List<DeviceType> source = await _dbContext.DeviceTypes.OrderBy((DeviceType a) => a.SortOrder).ToListAsync();
		return _mapper.Map<IEnumerable<DeviceTypeDto>>(source);
	}

	public async Task<IEnumerable<DeviceTypeDto>> SaveAllAsync(IEnumerable<DeviceTypeDto> dtos)
	{
		List<DeviceTypeDto> dtoList = dtos.ToList();
		int num = 1;
		HashSet<string> hashSet = new HashSet<string>();
		foreach (DeviceTypeDto item2 in dtoList)
		{
			if (string.IsNullOrWhiteSpace(item2.Name))
			{
				throw new CMSArgumentException(_lang["DeviceStats:DeviceType:NameMustNotBeEmpty", Array.Empty<object>()]);
			}
			if (!hashSet.Add(item2.Name))
			{
				throw new CMSArgumentException(_lang["DeviceStats:DeviceType:NameMustBeUnique", Array.Empty<object>()]);
			}
			item2.SortOrder = num++;
		}
		List<DeviceType> insertingEntities = new List<DeviceType>();
		List<DeviceType> updatingEntities = new List<DeviceType>();
		List<DeviceType> list = await _dbContext.DeviceTypes.ToListAsync();
		foreach (DeviceTypeDto dto in dtoList)
		{
			DeviceType item;
			if (!dto.Id.HasValue)
			{
				item = CreateEntity(dto);
				insertingEntities.Add(item);
				continue;
			}
			item = list.FirstOrDefault((DeviceType a) =>
			{
				Guid id = a.Id;
				Guid? id2 = dto.Id;
				return id == id2;
			});
			if (item == null)
			{
				item = CreateEntity(dto);
				insertingEntities.Add(item);
			}
			else
			{
				_mapper.Map(dto, item);
				updatingEntities.Add(item);
				list.Remove(item);
			}
		}
		foreach (DeviceType item3 in list)
		{
			await DeleteAsync(item3);
		}
		await _dbContext.DeviceTypes.AddRangeAsync(insertingEntities);
		_dbContext.DeviceTypes.UpdateRange(updatingEntities);
		await _dbContext.SaveChangesAsync();
		await _dataService.SyncStructAsync();
		return await GetAllAsync();
	}

	public async Task<DeviceTypeDto> CreateAsync(string name)
	{
		if (await IsNameExistAsync(name))
		{
			throw new CMSArgumentException(_lang["DeviceStats:DeviceType:NameMustBeUnique", Array.Empty<object>()]);
		}
		int sortOrder = await GetMaxSortOrderAsync() + 1;
		DeviceType entity = new DeviceType
		{
			Name = name,
			SortOrder = sortOrder,
			CreationTime = DateTime.Now
		};
		await _dbContext.DeviceTypes.AddAsync(entity);
		await _dbContext.SaveChangesAsync();
		await _dataService.SyncStructAsync();
		return _mapper.Map<DeviceTypeDto>(entity);
	}

	public async Task<DeviceTypeDto> UpdateAsync(DeviceTypeDto dto)
	{
		DeviceType entity = await _dbContext.DeviceTypes.FirstOrDefaultAsync((DeviceType a) => a.Id == dto.Id);
		if (entity == null)
		{
			throw new CMSArgumentException(_lang["DeviceStats:DeviceType:NotExists", Array.Empty<object>()]);
		}
		entity.Name = dto.Name;
		_dbContext.Update(entity);
		await _dbContext.SaveChangesAsync();
		await _dataService.SyncStructAsync();
		return _mapper.Map<DeviceTypeDto>(entity);
	}

	public async Task DeleteAsync(Guid id)
	{
		DeviceType deviceType = await _dbContext.DeviceTypes.FirstOrDefaultAsync((DeviceType a) => a.Id == id);
		if (deviceType != null)
		{
			await DeleteAsync(deviceType);
			await _dataService.SyncStructAsync();
		}
	}

	private async Task DeleteAsync(DeviceType entity)
	{
		List<DeviceTypeItem> entities = await _dbContext.DeviceTypeItems.Where((DeviceTypeItem a) => a.TypeId == entity.Id).ToListAsync();
		_dbContext.DeviceTypeItems.RemoveRange(entities);
		_dbContext.DeviceTypes.Remove(entity);
		await _dbContext.SaveChangesAsync();
	}

	private async Task<bool> IsNameExistAsync(string name)
	{
		return await _dbContext.DeviceTypes.AnyAsync((DeviceType a) => a.Name == name);
	}

	private async Task<int> GetMaxSortOrderAsync()
	{
		return (await _dbContext.DeviceTypes.OrderBy((DeviceType a) => a.SortOrder).FirstOrDefaultAsync())?.SortOrder ?? 0;
	}

	private DeviceType CreateEntity(DeviceTypeDto dto)
	{
		DeviceType deviceType = _mapper.Map<DeviceType>(dto);
		deviceType.Id = Guid.NewGuid();
		deviceType.CreationTime = DateTime.Now;
		return deviceType;
	}
}
