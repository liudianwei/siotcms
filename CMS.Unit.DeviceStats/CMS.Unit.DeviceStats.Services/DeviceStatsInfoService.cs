using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Ao.Lang;
using AutoMapper;
using CMS.ConfigDb;
using CMS.Unit.DeviceStats.Abstractions.Services;
using CMS.Unit.DeviceStats.Models.Dtos;
using CMS.Unit.DeviceStats.Models.Entities;
using CMS.Unit.DeviceStats.Models.Enums;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace CMS.Unit.DeviceStats.Services;

public class DeviceStatsInfoService : IDeviceStatsInfoService
{
	private readonly ConfigDbContext _dbContext;

	private readonly IMapper _mapper;

	private readonly ILanguageRoot _lang;

	private readonly IDeviceStatsSettingService _settingService;

	private readonly IDeviceStatsMultipleLanguageService _multipleLanguageService;

	public DeviceStatsInfoService(ConfigDbContext dbContext, IMapper mapper, ILanguageRoot lang, IDeviceStatsSettingService settingService, IDeviceStatsMultipleLanguageService multipleLanguageService)
	{
		_dbContext = dbContext;
		_mapper = mapper;
		_lang = lang;
		_settingService = settingService;
		_multipleLanguageService = multipleLanguageService;
	}

	public async Task<IEnumerable<DeviceStatsInfoDto>> GetAllAsync()
	{
		return (await _dbContext.DeviceStatsInfos.OrderBy((DeviceStatsInfo a) => a.SortOrder).ToListAsync()).Select(ToDto);
	}

	public async Task<IEnumerable<DeviceStatsInfoDto>> SaveAllAsync(IEnumerable<DeviceStatsInfoDto> dtos)
	{
		List<DeviceStatsInfoDto> dtoList = dtos.ToList();
		ValidateDtos(dtoList, await _settingService.GetSettingAsync(), await _dbContext.DeviceStates.ToListAsync());
		List<DeviceStatsInfo> insertingEntities = new List<DeviceStatsInfo>();
		List<DeviceStatsInfo> updatingEntities = new List<DeviceStatsInfo>();
		List<DeviceStatsInfo> list = await _dbContext.DeviceStatsInfos.ToListAsync();
		foreach (DeviceStatsInfoDto dto in dtoList)
		{
			DeviceStatsInfo item;
			if (!dto.Id.HasValue)
			{
				item = Create(dto);
				insertingEntities.Add(item);
				continue;
			}
			item = list.FirstOrDefault((DeviceStatsInfo a) =>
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
			item.TypeItems = JsonSerializer.Serialize(dto.TypeItems);
			item.States = JsonSerializer.Serialize(dto.States);
			item.StatePeriods = JsonSerializer.Serialize(dto.StatePeriods);
			item.UpdateTime = DateTime.Now;
			updatingEntities.Add(item);
			list.Remove(item);
		}
		_dbContext.DeviceStatsInfos.AddRange(insertingEntities);
		_dbContext.DeviceStatsInfos.UpdateRange(updatingEntities);
		_dbContext.DeviceStatsInfos.RemoveRange(list);
		await _dbContext.SaveChangesAsync();
		await _multipleLanguageService.SyncOriginalsAsync();
		return await GetAllAsync();
	}

	public async Task DeleteAsync(Guid id)
	{
		DeviceStatsInfo deviceStatsInfo = await _dbContext.DeviceStatsInfos.FindAsync(id);
		if (deviceStatsInfo != null)
		{
			_dbContext.DeviceStatsInfos.Remove(deviceStatsInfo);
			await _dbContext.SaveChangesAsync();
			await _multipleLanguageService.SyncOriginalsAsync();
		}
	}

	public async Task<Stream> ExportAsync()
	{
		IEnumerable<DeviceStatsInfoDto> dtos = await GetAllAsync();
		DeviceStatsSettingDto setting = await _settingService.GetSettingAsync();
		List<DeviceType> deviceTypes = await _dbContext.DeviceTypes.OrderBy((DeviceType a) => a.SortOrder).ToListAsync();
		List<DeviceState> list = await _dbContext.DeviceStates.OrderBy((DeviceState a) => a.SortOrder).ToListAsync();
		MemoryStream memoryStream = new MemoryStream();
		XSSFWorkbook xSSFWorkbook = new XSSFWorkbook();
		ISheet sheet = xSSFWorkbook.CreateSheet();
		CreateHeaderRow(sheet, setting, deviceTypes, list);
		int num = 0;
		foreach (DeviceStatsInfoDto item in dtos)
		{
			IRow row = sheet.CreateRow(++num);
			int num2 = 0;
			row.CreateCell(num2).SetCellValue(item.Name);
			foreach (DeviceType item2 in deviceTypes)
			{
				item.TypeItems.TryGetValue(item2.Name, out string value);
				row.CreateCell(++num2).SetCellValue(value ?? string.Empty);
			}
			if (setting.StateVariableType == StateVariableType.Boolean)
			{
				foreach (DeviceState item3 in list)
				{
					item.States.TryGetValue(item3.StateName, out string value2);
					row.CreateCell(++num2).SetCellValue(value2 ?? string.Empty);
				}
			}
			else if (setting.StateVariableType == StateVariableType.Integer)
			{
				item.States.TryGetValue("key", out string value3);
				row.CreateCell(++num2).SetCellValue(value3 ?? string.Empty);
			}
			row.CreateCell(++num2).SetCellValue(item.Output ?? string.Empty);
			row.CreateCell(++num2).SetCellValue(item.Defect ?? string.Empty);
			row.CreateCell(++num2).SetCellValue(item.CycleTime ?? string.Empty);
			row.CreateCell(++num2).SetCellValue(item.PlanRunningTime ?? string.Empty);
			row.CreateCell(++num2).SetCellValue(item.PlanOutput ?? string.Empty);
			foreach (DeviceState item4 in list)
			{
				item.StatePeriods.TryGetValue(item4.StateName, out string value4);
				row.CreateCell(++num2).SetCellValue(value4 ?? string.Empty);
			}
			row.CreateCell(++num2).SetCellValue(item.TimeUtilization ?? string.Empty);
			row.CreateCell(++num2).SetCellValue(item.PerformanceUtilization ?? string.Empty);
			row.CreateCell(++num2).SetCellValue(item.PassRate ?? string.Empty);
			row.CreateCell(++num2).SetCellValue(item.Oee ?? string.Empty);
			row.CreateCell(++num2).SetCellValue(item.AchievingRate ?? string.Empty);
			row.CreateCell(++num2).SetCellValue(item.StateType ?? string.Empty);
			row.CreateCell(num2 + 1).SetCellValue(item.StateReason ?? string.Empty);
		}
		xSSFWorkbook.Write(memoryStream, leaveOpen: true);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return memoryStream;
	}

	public async Task<IEnumerable<DeviceStatsInfoDto>> ImportAsync(Stream stream)
	{
		List<DeviceStatsInfoDto> dtos = GetExcelDtos(stream, await _settingService.GetSettingAsync(), await _dbContext.DeviceTypes.OrderBy((DeviceType a) => a.SortOrder).ToListAsync(), await _dbContext.DeviceStates.OrderBy((DeviceState a) => a.SortOrder).ToListAsync());
		if (dtos.Count == 0)
		{
			return new List<DeviceStatsInfoDto>();
		}
		List<DeviceStatsInfo> insertingEntities = new List<DeviceStatsInfo>();
		List<DeviceStatsInfo> updatingEntities = new List<DeviceStatsInfo>();
		List<DeviceStatsInfo> list = await _dbContext.DeviceStatsInfos.ToListAsync();
		foreach (DeviceStatsInfoDto dto in dtos)
		{
			DeviceStatsInfo deviceStatsInfo = list.FirstOrDefault((DeviceStatsInfo a) => a.Name == dto.Name);
			if (deviceStatsInfo == null)
			{
				insertingEntities.Add(Create(dto));
				continue;
			}
			_mapper.Map(dto, deviceStatsInfo);
			deviceStatsInfo.TypeItems = JsonSerializer.Serialize(dto.TypeItems);
			deviceStatsInfo.States = JsonSerializer.Serialize(dto.States);
			deviceStatsInfo.StatePeriods = JsonSerializer.Serialize(dto.StatePeriods);
			deviceStatsInfo.UpdateTime = DateTime.Now;
			updatingEntities.Add(deviceStatsInfo);
			list.Remove(deviceStatsInfo);
		}
		_dbContext.DeviceStatsInfos.AddRange(insertingEntities);
		_dbContext.DeviceStatsInfos.UpdateRange(updatingEntities);
		await _dbContext.SaveChangesAsync();
		await _multipleLanguageService.SyncOriginalsAsync();
		return await GetAllAsync();
	}

	private DeviceStatsInfoDto ToDto(DeviceStatsInfo entity)
	{
		DeviceStatsInfoDto deviceStatsInfoDto = _mapper.Map<DeviceStatsInfoDto>(entity);
		deviceStatsInfoDto.TypeItems = ToDictionary(entity.TypeItems);
		deviceStatsInfoDto.States = ToDictionary(entity.States);
		deviceStatsInfoDto.StatePeriods = ToDictionary(entity.StatePeriods);
		return deviceStatsInfoDto;
	}

	private IDictionary<string, string> ToDictionary(string? json)
	{
		if (string.IsNullOrWhiteSpace(json))
		{
			return new Dictionary<string, string>();
		}
		return JsonSerializer.Deserialize<IDictionary<string, string>>(json);
	}

	private DeviceStatsInfo Create(DeviceStatsInfoDto dto)
	{
		DateTime now = DateTime.Now;
		DeviceStatsInfo deviceStatsInfo = _mapper.Map<DeviceStatsInfo>(dto);
		deviceStatsInfo.Id = Guid.NewGuid();
		deviceStatsInfo.TypeItems = JsonSerializer.Serialize(dto.TypeItems);
		deviceStatsInfo.States = JsonSerializer.Serialize(dto.States);
		deviceStatsInfo.StatePeriods = JsonSerializer.Serialize(dto.StatePeriods);
		deviceStatsInfo.CreationTime = now;
		deviceStatsInfo.UpdateTime = now;
		return deviceStatsInfo;
	}

	private void ValidateDtos(List<DeviceStatsInfoDto> dtoList, DeviceStatsSettingDto setting, List<DeviceState> states)
	{
		int num = 1;
		HashSet<string> hashSet = new HashSet<string>();
		foreach (DeviceStatsInfoDto dto in dtoList)
		{
			if (string.IsNullOrWhiteSpace(dto.Name))
			{
				throw new ArgumentException(_lang["DeviceStats:DeviceStatsInfo:NameMustNotBeEmpty", Array.Empty<object>()]);
			}
			if (!hashSet.Add(dto.Name))
			{
				throw new ArgumentException(_lang["DeviceStats:DeviceStatsInfo:NameMustBeUnique", Array.Empty<object>()]);
			}
			IDictionary<string, string> states2 = dto.States;
			if (states2 == null || states2.Count == 0)
			{
				throw new ArgumentException(_lang["DeviceStats:DeviceStatsInfo:StateMustNotBeEmpty", Array.Empty<object>()]);
			}
			if (setting.StateVariableType == StateVariableType.Boolean)
			{
				foreach (DeviceState state in states)
				{
					states2.TryGetValue(state.StateName, out var value);
					if (string.IsNullOrWhiteSpace(value))
					{
						throw new ArgumentException(_lang["DeviceStats:DeviceStatsInfo:StateMustNotBeEmpty", Array.Empty<object>()]);
					}
				}
			}
			else if (setting.StateVariableType == StateVariableType.Integer)
			{
				states2.TryGetValue("key", out var value2);
				if (string.IsNullOrWhiteSpace(value2))
				{
					throw new ArgumentException(_lang["DeviceStats:DeviceStatsInfo:StateMustNotBeEmpty", Array.Empty<object>()]);
				}
			}
			if (setting.Oee)
			{
				if (string.IsNullOrWhiteSpace(dto.Output))
				{
					throw new ArgumentException(_lang["DeviceStats:DeviceStatsInfo:OutputMustNotBeEmpty", Array.Empty<object>()]);
				}
				if (string.IsNullOrWhiteSpace(dto.Defect))
				{
					throw new ArgumentException(_lang["DeviceStats:DeviceStatsInfo:DefectMustNotBeEmpty", Array.Empty<object>()]);
				}
				if (string.IsNullOrWhiteSpace(dto.CycleTime))
				{
					throw new ArgumentException(_lang["DeviceStats:DeviceStatsInfo:CycleTimeMustNotBeEmpty", Array.Empty<object>()]);
				}
				if (string.IsNullOrWhiteSpace(dto.PlanOutput))
				{
					throw new ArgumentException(_lang["DeviceStats:DeviceStatsInfo:PlanOutputMustNotBeEmpty", Array.Empty<object>()]);
				}
			}
			dto.SortOrder = num++;
		}
	}

	private void CreateHeaderRow(ISheet sheet, DeviceStatsSettingDto setting, List<DeviceType> deviceTypes, List<DeviceState> states)
	{
		IRow row = sheet.CreateRow(0);
		int num = 0;
		row.CreateCell(num).SetCellValue("设备名称");
		foreach (DeviceType deviceType in deviceTypes)
		{
			row.CreateCell(++num).SetCellValue(deviceType.Name);
		}
		if (setting.StateVariableType == StateVariableType.Boolean)
		{
			foreach (DeviceState state in states)
			{
				row.CreateCell(++num).SetCellValue(state.StateName);
			}
		}
		else if (setting.StateVariableType == StateVariableType.Integer)
		{
			row.CreateCell(++num).SetCellValue("运行状态");
		}
		row.CreateCell(++num).SetCellValue("产量");
		row.CreateCell(++num).SetCellValue("不良数");
		row.CreateCell(++num).SetCellValue("理论节拍时间(s)");
		row.CreateCell(++num).SetCellValue("计划运行时间(min)");
		row.CreateCell(++num).SetCellValue("计划产量");
		foreach (DeviceState state2 in states)
		{
			row.CreateCell(++num).SetCellValue(state2.StateName + "时长");
		}
		row.CreateCell(++num).SetCellValue("时间利用率");
		row.CreateCell(++num).SetCellValue("性能利用率");
		row.CreateCell(++num).SetCellValue("合格率");
		row.CreateCell(++num).SetCellValue("OEE");
		row.CreateCell(++num).SetCellValue("达成率");
		row.CreateCell(++num).SetCellValue("状态类别");
		row.CreateCell(++num).SetCellValue("状态原因");
	}

	private List<string> GetHeaderNames(ISheet sheet)
	{
		IRow row = sheet.GetRow(0);
		List<string> list = new List<string>();
		for (int i = 0; i < row.LastCellNum; i++)
		{
			string text = row.GetCell(i)?.StringCellValue;
			if (!string.IsNullOrWhiteSpace(text))
			{
				list.Add(text);
			}
		}
		return list;
	}

	private int GetColumnIndex(List<string> headers, string name)
	{
		int num = headers.FindIndex((string a) => a == name);
		if (num < 0)
		{
			throw new ArgumentException(_lang["DeviceStats:DeviceStatsInfo:ColumnNotFound", new object[1] { name }]);
		}
		return num;
	}

	private List<DeviceStatsInfoDto> GetExcelDtos(Stream stream, DeviceStatsSettingDto setting, List<DeviceType> deviceTypes, List<DeviceState> states)
	{
		ISheet sheetAt = new XSSFWorkbook(stream).GetSheetAt(0);
		List<string> headerNames = GetHeaderNames(sheetAt);
		List<DeviceStatsInfoDto> list = new List<DeviceStatsInfoDto>();
		HashSet<string> hashSet = new HashSet<string>();
		for (int i = 1; i < sheetAt.LastRowNum + 1; i++)
		{
			DeviceStatsInfoDto deviceStatsInfoDto = new DeviceStatsInfoDto();
			deviceStatsInfoDto.SortOrder = i;
			list.Add(deviceStatsInfoDto);
			string text = _lang["DeviceStats:DeviceStatsInfo:LineNumber", new object[1] { i + 1 }];
			IRow row = sheetAt.GetRow(i);
			if (row == null)
			{
				continue;
			}
			string text2 = row.GetCell(0)?.ToString();
			if (string.IsNullOrWhiteSpace(text2))
			{
				throw new ArgumentException(text + _lang["DeviceStats:DeviceStatsInfo:NameMustNotBeEmpty", Array.Empty<object>()]);
			}
			deviceStatsInfoDto.Name = text2;
			if (!hashSet.Add(text2))
			{
				throw new ArgumentException(text + _lang["DeviceStats:DeviceStatsInfo:NameMustBeUnique", Array.Empty<object>()]);
			}
			deviceStatsInfoDto.TypeItems = new Dictionary<string, string>();
			foreach (DeviceType deviceType in deviceTypes)
			{
				int columnIndex = GetColumnIndex(headerNames, deviceType.Name);
				string text3 = row.GetCell(columnIndex)?.ToString();
				if (text3 != null)
				{
					deviceStatsInfoDto.TypeItems[deviceType.Name] = text3;
				}
			}
			deviceStatsInfoDto.States = new Dictionary<string, string>();
			if (setting.StateVariableType == StateVariableType.Boolean)
			{
				foreach (DeviceState state in states)
				{
					int columnIndex2 = GetColumnIndex(headerNames, state.StateName);
					string value = row.GetCell(columnIndex2)?.ToString();
					if (string.IsNullOrWhiteSpace(value))
					{
						throw new ArgumentException(text + _lang["DeviceStats:DeviceStatsInfo:StateMustNotBeEmpty", Array.Empty<object>()]);
					}
					deviceStatsInfoDto.States[state.StateName] = value;
				}
			}
			else if (setting.StateVariableType == StateVariableType.Integer)
			{
				int columnIndex3 = GetColumnIndex(headerNames, "运行状态");
				string value2 = row.GetCell(columnIndex3)?.ToString();
				if (string.IsNullOrWhiteSpace(value2))
				{
					throw new ArgumentException(text + _lang["DeviceStats:DeviceStatsInfo:StateMustNotBeEmpty", Array.Empty<object>()]);
				}
				deviceStatsInfoDto.States["key"] = value2;
			}
			deviceStatsInfoDto.StatePeriods = new Dictionary<string, string>();
			foreach (DeviceState state2 in states)
			{
				int columnIndex4 = GetColumnIndex(headerNames, state2.StateName + "时长");
				string text4 = row.GetCell(columnIndex4)?.ToString();
				if (text4 != null)
				{
					deviceStatsInfoDto.StatePeriods[state2.StateName] = text4;
				}
			}
			deviceStatsInfoDto.Output = row.GetCell(GetColumnIndex(headerNames, "产量"))?.ToString();
			deviceStatsInfoDto.Defect = row.GetCell(GetColumnIndex(headerNames, "不良数"))?.ToString();
			deviceStatsInfoDto.CycleTime = row.GetCell(GetColumnIndex(headerNames, "理论节拍时间(s)"))?.ToString();
			deviceStatsInfoDto.PlanRunningTime = row.GetCell(GetColumnIndex(headerNames, "计划运行时间(min)"))?.ToString();
			deviceStatsInfoDto.PlanOutput = row.GetCell(GetColumnIndex(headerNames, "计划产量"))?.ToString();
			if (setting.Oee)
			{
				if (string.IsNullOrWhiteSpace(deviceStatsInfoDto.Output))
				{
					throw new ArgumentException(text + _lang["DeviceStats:DeviceStatsInfo:OutputMustNotBeEmpty", Array.Empty<object>()]);
				}
				if (string.IsNullOrWhiteSpace(deviceStatsInfoDto.Defect))
				{
					throw new ArgumentException(text + _lang["DeviceStats:DeviceStatsInfo:DefectMustNotBeEmpty", Array.Empty<object>()]);
				}
				if (string.IsNullOrWhiteSpace(deviceStatsInfoDto.CycleTime))
				{
					throw new ArgumentException(text + _lang["DeviceStats:DeviceStatsInfo:CycleTimeMustNotBeEmpty", Array.Empty<object>()]);
				}
				if (string.IsNullOrWhiteSpace(deviceStatsInfoDto.PlanOutput))
				{
					throw new ArgumentException(text + _lang["DeviceStats:DeviceStatsInfo:PlanOutputMustNotBeEmpty", Array.Empty<object>()]);
				}
			}
			deviceStatsInfoDto.TimeUtilization = row.GetCell(GetColumnIndex(headerNames, "时间利用率"))?.ToString();
			deviceStatsInfoDto.PerformanceUtilization = row.GetCell(GetColumnIndex(headerNames, "性能利用率"))?.ToString();
			deviceStatsInfoDto.PassRate = row.GetCell(GetColumnIndex(headerNames, "合格率"))?.ToString();
			deviceStatsInfoDto.Oee = row.GetCell(GetColumnIndex(headerNames, "OEE"))?.ToString();
			deviceStatsInfoDto.AchievingRate = row.GetCell(GetColumnIndex(headerNames, "达成率"))?.ToString();
			deviceStatsInfoDto.StateType = row.GetCell(GetColumnIndex(headerNames, "状态类别"))?.ToString();
			deviceStatsInfoDto.StateReason = row.GetCell(GetColumnIndex(headerNames, "状态原因"))?.ToString();
		}
		return list;
	}
}
