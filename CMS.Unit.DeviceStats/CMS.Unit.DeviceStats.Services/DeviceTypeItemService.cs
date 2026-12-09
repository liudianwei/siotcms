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

public class DeviceTypeItemService : IDeviceTypeItemService
{
	private readonly ConfigDbContext _dbContext;

	private readonly IMapper _mapper;

	private readonly ILanguageRoot _lang;

	private readonly IDeviceStatsMultipleLanguageService _multipleLanguageService;

	public DeviceTypeItemService(ConfigDbContext dbContext, IMapper mapper, ILanguageRoot lang, IDeviceStatsMultipleLanguageService multipleLanguageService)
	{
		_dbContext = dbContext;
		_mapper = mapper;
		_lang = lang;
		_multipleLanguageService = multipleLanguageService;
	}

	public async Task<IEnumerable<DeviceTypeItemDto>> GetAllAsync()
	{
		List<DeviceTypeItem> source = await (from a in _dbContext.DeviceTypeItems
			orderby a.TypeId, a.SortOrder
			select a).ToListAsync();
		return _mapper.Map<IEnumerable<DeviceTypeItemDto>>(source);
	}

	public async Task<IEnumerable<DeviceTypeItemDto>> GetListByTypeAsync(Guid typeId)
	{
		List<DeviceTypeItem> source = await (from a in _dbContext.DeviceTypeItems
			where a.TypeId == typeId
			orderby a.SortOrder
			select a).ToListAsync();
		return _mapper.Map<IEnumerable<DeviceTypeItemDto>>(source);
	}

	public async Task<IEnumerable<DeviceTypeItemDto>> SaveAllAsync(IEnumerable<DeviceTypeItemDto> dtos)
	{
		List<DeviceTypeItemDto> dtosList = dtos.ToList();
		ValidateDtos(dtosList);
		List<DeviceTypeItem> insertingEntities = new List<DeviceTypeItem>();
		List<DeviceTypeItem> updatingEntities = new List<DeviceTypeItem>();
		List<DeviceTypeItem> list = await _dbContext.DeviceTypeItems.ToListAsync();
		foreach (DeviceTypeItemDto dto in dtosList)
		{
			DeviceTypeItem item;
			if (!dto.Id.HasValue)
			{
				item = Create(dto);
				insertingEntities.Add(item);
				continue;
			}
			item = list.FirstOrDefault((DeviceTypeItem a) =>
			{
				Guid id = a.Id;
				Guid? id2 = dto.Id;
				return id == id2;
			});
			if (item == null)
			{
				insertingEntities.Add(Create(dto));
				continue;
			}
			_mapper.Map(dto, item);
			updatingEntities.Add(item);
			list.Remove(item);
		}
		_dbContext.DeviceTypeItems.AddRange(insertingEntities);
		_dbContext.DeviceTypeItems.UpdateRange(updatingEntities);
		_dbContext.DeviceTypeItems.RemoveRange(list);
		await _dbContext.SaveChangesAsync();
		await _multipleLanguageService.SyncOriginalsAsync();
		return await GetAllAsync();
	}

	public async Task DeleteAsync(Guid id)
	{
		DeviceTypeItem deviceTypeItem = await _dbContext.DeviceTypeItems.FirstOrDefaultAsync((DeviceTypeItem a) => a.Id == id);
		if (deviceTypeItem != null)
		{
			_dbContext.DeviceTypeItems.Remove(deviceTypeItem);
			await _dbContext.SaveChangesAsync();
			await _multipleLanguageService.SyncOriginalsAsync();
		}
	}

	private void ValidateDtos(List<DeviceTypeItemDto> dtosList)
	{
		int num = 1;
		Dictionary<Guid, HashSet<string>> dictionary = new Dictionary<Guid, HashSet<string>>();
		foreach (DeviceTypeItemDto dtos in dtosList)
		{
			if (string.IsNullOrWhiteSpace(dtos.Name))
			{
				throw new CMSArgumentException(_lang["DeviceStats:DeviceTypeItem:NameMustNotBeEmpty", Array.Empty<object>()]);
			}
			if (dtos.TypeId == Guid.Empty)
			{
				throw new CMSArgumentException(_lang["DeviceStats:DeviceTypeItem:TypeMustNotBeEmpty", Array.Empty<object>()]);
			}
			if (!dictionary.TryGetValue(dtos.TypeId, out var value))
			{
				value = new HashSet<string>();
				dictionary.Add(dtos.TypeId, value);
			}
			if (!value.Add(dtos.Name))
			{
				throw new CMSArgumentException(_lang["DeviceStats:DeviceTypeItem:NameMustBeUnique", Array.Empty<object>()]);
			}
			dtos.SortOrder = num++;
		}
	}

	private DeviceTypeItem Create(DeviceTypeItemDto dto)
	{
		DeviceTypeItem deviceTypeItem = _mapper.Map<DeviceTypeItem>(dto);
		deviceTypeItem.Id = Guid.NewGuid();
		deviceTypeItem.CreationTime = DateTime.Now;
		return deviceTypeItem;
	}
}
