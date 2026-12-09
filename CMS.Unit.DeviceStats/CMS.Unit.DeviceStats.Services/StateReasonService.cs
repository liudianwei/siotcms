using System;
using System.Collections.Generic;
using System.IO;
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
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace CMS.Unit.DeviceStats.Services;

public class StateReasonService : IStateReasonService
{
	private readonly IStateReasonCache _stateReasonCache;

	private readonly ConfigDbContext _dbContext;

	private readonly IMapper _mapper;

	private readonly ILanguageRoot _lang;

	private readonly IDataService _dataService;

	public StateReasonService(IStateReasonCache stateReasonCache, ConfigDbContext dbContext, IMapper mapper, ILanguageRoot lang, IDataService dataService)
	{
		_stateReasonCache = stateReasonCache;
		_dbContext = dbContext;
		_mapper = mapper;
		_lang = lang;
		_dataService = dataService;
	}

	public Task<IEnumerable<StateReasonDto>> GetAllAsync()
	{
		return Task.FromResult((IEnumerable<StateReasonDto>)_stateReasonCache.GetAll());
	}

	public async Task<IEnumerable<StateReasonDto>> SaveAllAsync(IEnumerable<StateReasonDto> dtos)
	{
		List<StateReasonDto> dtoList = dtos.ToList();
		int sortOrder = 1;
		List<StateType> types = await _dbContext.StateTypes.ToListAsync();
		Dictionary<Guid, HashSet<string>> dictionary = new Dictionary<Guid, HashSet<string>>();
		foreach (StateReasonDto dto in dtoList)
		{
			if (string.IsNullOrWhiteSpace(dto.Name))
			{
				throw new CMSArgumentException(_lang["DeviceStats:StateReason:NameMustNotBeEmpty", Array.Empty<object>()]);
			}
			if (!types.Exists((StateType x) => x.Id == dto.TypeId))
			{
				throw new CMSArgumentException(_lang["DeviceStats:StateType:NotExists", Array.Empty<object>()]);
			}
			if (!dictionary.TryGetValue(dto.TypeId, out var value))
			{
				value = new HashSet<string>();
				dictionary.Add(dto.TypeId, value);
			}
			if (!value.Add(dto.Name))
			{
				throw new CMSArgumentException(_lang["DeviceStats:StateReason:NameMustBeUnique", Array.Empty<object>()]);
			}
			dto.SortOrder = sortOrder++;
		}
		List<StateReason> insertingEntities = new List<StateReason>();
		List<StateReason> updatingEntities = new List<StateReason>();
		List<StateReason> oldEntities = await _dbContext.StateReasons.ToListAsync();
		foreach (StateReasonDto dto2 in dtoList)
		{
			StateReason entity;
			if (!dto2.Id.HasValue)
			{
				entity = CreateEntity(dto2);
				insertingEntities.Add(entity);
				continue;
			}
			entity = oldEntities.FirstOrDefault((StateReason a) =>
			{
				Guid id = a.Id;
				Guid? id2 = dto2.Id;
				return id == id2;
			});
			if (entity == null)
			{
				entity = CreateEntity(dto2);
				insertingEntities.Add(entity);
				continue;
			}
			if (dto2.TypeId != entity.TypeId || dto2.Name != entity.Name)
			{
				StateType stateType = types.FirstOrDefault((StateType a) => a.Id == dto2.TypeId);
				StateType stateType2 = types.FirstOrDefault((StateType a) => a.Id == entity.TypeId);
				if (stateType != null && stateType2 != null)
				{
					await _dataService.UpdateReasonAsync(stateType2.Name, entity.Name, stateType.Name, dto2.Name);
				}
			}
			_mapper.Map(dto2, entity);
			updatingEntities.Add(entity);
			oldEntities.Remove(entity);
		}
		foreach (StateReason entity2 in oldEntities)
		{
			await UpdateStateWhenReasonDeletingAsync(entity2, types);
			_dbContext.StateReasons.Remove(entity2);
		}
		await _dbContext.StateReasons.AddRangeAsync(insertingEntities);
		_dbContext.StateReasons.UpdateRange(updatingEntities);
		await _dbContext.SaveChangesAsync();
		List<StateReason> source = _dbContext.StateReasons.OrderBy((StateReason a) => a.SortOrder).ToList();
		IList<StateReasonDto> list = _mapper.Map<IList<StateReasonDto>>(source);
		_stateReasonCache.UpdateAll(list);
		return list;
	}

	public async Task<StateReasonDto> CreateAsync(StateReasonDto dto)
	{
		if (await _dbContext.StateTypes.FindAsync(dto.TypeId) == null)
		{
			throw new CMSArgumentException(_lang["DeviceStats:StateType:NotExists", Array.Empty<object>()]);
		}
		if (string.IsNullOrWhiteSpace(dto.Name))
		{
			throw new CMSArgumentException(_lang["DeviceStats:StateReason:NameMustNotBeEmpty", Array.Empty<object>()]);
		}
		if (_stateReasonCache.Exists(dto.TypeId, dto.Name))
		{
			throw new CMSArgumentException(_lang["DeviceStats:StateReason:NameMustBeUnique", Array.Empty<object>()]);
		}
		StateReason entity = CreateEntity(dto);
		entity.SortOrder = GetMaxSortOrder() + 1;
		_dbContext.StateReasons.Add(entity);
		await _dbContext.SaveChangesAsync();
		StateReasonDto stateReasonDto = _mapper.Map<StateReasonDto>(entity);
		_stateReasonCache.Add(stateReasonDto);
		return stateReasonDto;
	}

	public async Task<IEnumerable<StateReasonDto>> AdjustAsync(StateReasonAdjustDto dto)
	{
		StateReason newEntity = await _dbContext.StateReasons.FindAsync(dto.NewId);
		if (newEntity == null)
		{
			throw new CMSArgumentException(_lang["DeviceStats:StateReason:NotExists", Array.Empty<object>()]);
		}
		List<StateType> types = await _dbContext.StateTypes.ToListAsync();
		StateType newType = types.FirstOrDefault((StateType a) => a.Id == newEntity.TypeId);
		if (newType == null)
		{
			throw new CMSArgumentException(_lang["DeviceStats:StateType:NotExists", Array.Empty<object>()]);
		}
		List<Guid> deleteIds = dto.OldIds.Where((Guid id) => id != dto.NewId).ToList();
		if (deleteIds.Count == 0)
		{
			return _stateReasonCache.GetAll();
		}
		List<StateReason> deleteEntities = await _dbContext.StateReasons.Where((StateReason a) => deleteIds.Contains(a.Id)).ToListAsync();
		foreach (StateReason deleteEntity in deleteEntities)
		{
			StateType stateType = types.FirstOrDefault((StateType a) => a.Id == deleteEntity.TypeId);
			if (stateType != null && stateType.StateId != newType.StateId)
			{
				throw new CMSArgumentException(_lang["DeviceStats:StateReason:StateConflict", Array.Empty<object>()]);
			}
		}
		foreach (StateReason entity in deleteEntities)
		{
			StateType stateType2 = types.FirstOrDefault((StateType a) => a.Id == entity.TypeId);
			if (stateType2 != null)
			{
				await _dataService.UpdateReasonAsync(stateType2.Name, entity.Name, newType.Name, newEntity.Name);
			}
		}
		_dbContext.StateReasons.RemoveRange(deleteEntities);
		await _dbContext.SaveChangesAsync();
		_stateReasonCache.RemoveMany(deleteIds);
		return _stateReasonCache.GetAll();
	}

	public async Task<Stream> ExportAsync()
	{
		IEnumerable<StateReasonDto> dtos = await GetAllAsync();
		List<StateType> source = await _dbContext.StateTypes.OrderBy((StateType a) => a.SortOrder).ToListAsync();
		MemoryStream memoryStream = new MemoryStream();
		XSSFWorkbook xSSFWorkbook = new XSSFWorkbook();
		ISheet sheet = xSSFWorkbook.CreateSheet();
		IRow row = sheet.CreateRow(0);
		row.CreateCell(0).SetCellValue(_lang["DeviceStats:StateReason:Fields:Name", Array.Empty<object>()]);
		row.CreateCell(1).SetCellValue(_lang["DeviceStats:StateReason:Fields:Type", Array.Empty<object>()]);
		int num = 0;
		foreach (StateReasonDto dto in dtos)
		{
			IRow row2 = sheet.CreateRow(++num);
			row2.CreateCell(0).SetCellValue(dto.Name);
			StateType stateType = source.FirstOrDefault((StateType a) => a.Id == dto.TypeId);
			row2.CreateCell(1).SetCellValue(stateType?.Name ?? string.Empty);
		}
		xSSFWorkbook.Write(memoryStream, leaveOpen: true);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return memoryStream;
	}

	public async Task<IEnumerable<StateReasonDto>> ImportAsync(Stream stream)
	{
		List<StateType> shutdownTypes = await _dbContext.StateTypes.ToListAsync();
		List<StateReasonDto> dtos = GetExcelDtos(stream, shutdownTypes);
		List<StateReason> insertingEntities = new List<StateReason>();
		List<StateReason> updatingEntities = new List<StateReason>();
		List<StateReason> list = await _dbContext.StateReasons.ToListAsync();
		foreach (StateReasonDto dto in dtos)
		{
			StateReason stateReason = list.FirstOrDefault((StateReason a) => a.Name == dto.Name && a.TypeId == dto.TypeId);
			if (stateReason == null)
			{
				stateReason = CreateEntity(dto);
				insertingEntities.Add(stateReason);
				continue;
			}
			dto.Id = stateReason.Id;
			_mapper.Map(dto, stateReason);
			updatingEntities.Add(stateReason);
			list.Remove(stateReason);
		}
		foreach (StateReason entity in list)
		{
			await UpdateStateWhenReasonDeletingAsync(entity, shutdownTypes);
			_dbContext.StateReasons.Remove(entity);
		}
		await _dbContext.StateReasons.AddRangeAsync(insertingEntities);
		_dbContext.StateReasons.UpdateRange(updatingEntities);
		await _dbContext.SaveChangesAsync();
		List<StateReason> source = _dbContext.StateReasons.OrderBy((StateReason a) => a.SortOrder).ToList();
		IList<StateReasonDto> list2 = _mapper.Map<IList<StateReasonDto>>(source);
		_stateReasonCache.UpdateAll(list2);
		return list2;
	}

	private StateReason CreateEntity(StateReasonDto dto)
	{
		StateReason stateReason = _mapper.Map<StateReason>(dto);
		stateReason.Id = Guid.NewGuid();
		stateReason.CreationTime = DateTime.Now;
		return stateReason;
	}

	private int GetMaxSortOrder()
	{
		IList<StateReasonDto> all = _stateReasonCache.GetAll();
		if (all.Count == 0)
		{
			return 0;
		}
		return all.Max((StateReasonDto a) => a.SortOrder);
	}

	private List<StateReasonDto> GetExcelDtos(Stream stream, List<StateType> shutdownTypes)
	{
		ISheet sheetAt = new XSSFWorkbook(stream).GetSheetAt(0);
		List<StateReasonDto> list = new List<StateReasonDto>();
		Dictionary<Guid, HashSet<string>> dictionary = new Dictionary<Guid, HashSet<string>>();
		for (int i = 1; i < sheetAt.LastRowNum + 1; i++)
		{
			StateReasonDto stateReasonDto = new StateReasonDto();
			stateReasonDto.SortOrder = i;
			list.Add(stateReasonDto);
			string text = _lang["DeviceStats:DeviceStatsInfo:LineNumber", new object[1] { i + 1 }];
			IRow row = sheetAt.GetRow(i);
			string text2 = row.GetCell(0)?.ToString();
			if (string.IsNullOrWhiteSpace(text2))
			{
				throw new CMSArgumentException(text + _lang["DeviceStats:StateReason:NameMustNotBeEmpty", Array.Empty<object>()]);
			}
			string typeName = row.GetCell(1)?.ToString();
			if (string.IsNullOrWhiteSpace(typeName))
			{
				throw new CMSArgumentException(text + _lang["DeviceStats:StateType:NameMustNotBeEmpty", Array.Empty<object>()]);
			}
			StateType stateType = shutdownTypes.FirstOrDefault((StateType a) => a.Name == typeName);
			if (stateType == null)
			{
				throw new CMSArgumentException(text + _lang["DeviceStats:StateType:NotExists", Array.Empty<object>()]);
			}
			if (!dictionary.TryGetValue(stateType.Id, out var value))
			{
				value = new HashSet<string>();
				dictionary.Add(stateType.Id, value);
			}
			if (!value.Add(text2))
			{
				throw new CMSArgumentException(text + _lang["DeviceStats:StateReason:NameMustBeUnique", Array.Empty<object>()]);
			}
			stateReasonDto.Name = text2;
			stateReasonDto.TypeId = stateType.Id;
		}
		return list;
	}

	private async Task UpdateStateWhenReasonDeletingAsync(StateReason entity, List<StateType> types)
	{
		StateType stateType = types.FirstOrDefault((StateType a) => a.Id == entity.TypeId);
		if (stateType != null)
		{
			await _dataService.UpdateReasonAsync(stateType.Name, entity.Name, stateType.Name, string.Empty);
		}
	}
}
