using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.ConfigDb;
using CMS.DataPersistence.Data;
using CMS.Framework.Exceptions;
using CMS.Project.Abstractions;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;
using CMS.Unit.DataConfig.Repository.Abstractions;
using CMS.Unit.DeviceStats.Abstractions.Services;
using CMS.Unit.DeviceStats.Models.Consts;
using CMS.Unit.DeviceStats.Models.Dtos;
using CMS.Unit.DeviceStats.Models.Dtos.Data;
using CMS.Unit.DeviceStats.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SqlKata;
using SqlKata.Execution;

namespace CMS.Unit.DeviceStats.Services;

public class DataService : IDataService
{
	private const string DeviceTypeFieldIdPrefix = "DeviceType_";

	private const string PeriodBaseDeviceTypeIdPrefix = "DeviceType_PeriodBase_";

	private const string OeeBaseDeviceTypeIdPrefix = "DeviceType_OeeBase_";

	private const string PeriodShiftDeviceTypeIdPrefix = "DeviceType_PeriodShift_";

	private const string OeeShiftDeviceTypeIdPrefix = "DeviceType_OeeShift_";

	private const string OeeDateDeviceTypeIdPrefix = "DeviceType_OeeDate_";

	private readonly ConfigDbContext _dbContext;

	private readonly IProjectAccessor _projectAccessor;

	private readonly IDataRuntimeConfig _dataRuntimeConfig;

	private readonly IFilingTableRepository _filingTableRepository;

	private readonly IFilingTableService _filingTableService;

	private readonly ILogger<DataService> _logger;

	public async Task UpdatePeriodAggAsync(GroupIdentity groupIdentity, DateTime updateTime, List<DeviceTypeDto> deviceTypes)
	{
		dynamic val = await GetPeriodAgg(groupIdentity, deviceTypes);
		if (!((val == null) ? true : false))
		{
			IDictionary<string, object> dictionary = val as IDictionary<string, object>;
			dictionary.Add("统计时间", updateTime);
			List<(string, string, object)> conditions = new List<(string, string, object)>
			{
				("班次", "=", groupIdentity.Shift),
				("班次日期", "=", groupIdentity.ShiftDate),
				("设备名称", "=", groupIdentity.DeviceName),
				("设备状态", "=", groupIdentity.State)
			};
			await UpdateAggTable(DataConsts.TablePeriodShiftId, dictionary, conditions);
		}
	}

	public async Task<IDictionary<string, decimal>> GetPeriodAsync(string deviceName, string? shift, DateTime? shiftDate)
	{
		List<(string, string, object)> conditions = new List<(string, string, object)>
		{
			("班次", "=", shift),
			("班次日期", "=", shiftDate),
			("设备名称", "=", deviceName)
		};
		IEnumerable<IDictionary<string, object>> enumerable = await _filingTableService.DataQueryAsync(DataConsts.TablePeriodShiftId, conditions);
		Dictionary<string, decimal> dictionary = new Dictionary<string, decimal>();
		foreach (IDictionary<string, object> item in enumerable)
		{
			dictionary[item["设备状态"]?.ToString()] = Convert.ToDecimal(item["累计时长(min)"]);
		}
		return dictionary;
	}

	public async Task<IDictionary<string, decimal>> GetPeriodAsync(string deviceName, DateTime? shiftDate)
	{
		List<(string, string, object)> conditions = new List<(string, string, object)>
		{
			("班次日期", "=", shiftDate),
			("设备名称", "=", deviceName)
		};
		IEnumerable<IDictionary<string, object>> enumerable = await _filingTableService.DataQueryAsync(DataConsts.TablePeriodShiftId, conditions);
		Dictionary<string, decimal> dictionary = new Dictionary<string, decimal>();
		foreach (IDictionary<string, object> item in enumerable)
		{
			string key = item["设备状态"]?.ToString();
			decimal num = Convert.ToDecimal(item["累计时长(min)"]);
			if (dictionary.TryGetValue(key, out var value))
			{
				dictionary[key] = value + num;
			}
			else
			{
				dictionary[key] = num;
			}
		}
		return dictionary;
	}

	public async Task<IDictionary<string, object?>> UpdateOeeShiftAsync(GroupIdentity groupIdentity, Planning planning, DateTime updateTime, List<DeviceTypeDto> deviceTypes)
	{
		dynamic val = await GetOeeShiftAgg(groupIdentity, deviceTypes);
		if (val == null)
		{
			return new Dictionary<string, object>();
		}
		IDictionary<string, object?> group = val as IDictionary<string, object>;
		UpdateOeeGroup(group, planning, updateTime);
		List<(string, string, object)> conditions = new List<(string, string, object)>
		{
			("班次", "=", groupIdentity.Shift),
			("班次日期", "=", groupIdentity.ShiftDate),
			("设备名称", "=", groupIdentity.DeviceName)
		};
		await UpdateAggTable(DataConsts.TableOeeShiftId, group, conditions);
		return group;
	}

	public async Task<IDictionary<string, object?>> UpdateOeeDateAsync(GroupIdentity groupIdentity, Planning planning, DateTime updateTime, List<DeviceTypeDto> deviceTypes)
	{
		dynamic val = await GetOeeDateAgg(groupIdentity, deviceTypes);
		if (val == null)
		{
			return new Dictionary<string, object>();
		}
		IDictionary<string, object?> group = val as IDictionary<string, object>;
		UpdateOeeGroup(group, planning, updateTime);
		List<(string, string, object)> conditions = new List<(string, string, object)>
		{
			("班次日期", "=", groupIdentity.ShiftDate),
			("设备名称", "=", groupIdentity.DeviceName)
		};
		await UpdateAggTable(DataConsts.TableOeeDateId, group, conditions);
		return group;
	}

	public async Task<IDictionary<string, object?>?> GetShiftOeeAsync(string deviceName, string? shift, DateTime? shiftDate)
	{
		List<(string, string, object)> conditions = new List<(string, string, object)>
		{
			("班次", "=", shift),
			("班次日期", "=", shiftDate),
			("设备名称", "=", deviceName)
		};
		return await _filingTableService.DataQuerySingleAsync(DataConsts.TableOeeShiftId, conditions);
	}

	public async Task<IDictionary<string, object?>?> GetDateOeeAsync(string deviceName, DateTime? shiftDate)
	{
		List<(string, string, object)> conditions = new List<(string, string, object)>
		{
			("班次日期", "=", shiftDate),
			("设备名称", "=", deviceName)
		};
		return await _filingTableService.DataQuerySingleAsync(DataConsts.TableOeeDateId, conditions);
	}

	private string[] GetPeriodShiftGroupFields(List<DeviceTypeDto> deviceTypes)
	{
		List<string> list = new List<string> { "班次", "班次日期", "设备名称", "设备状态" };
		foreach (DeviceTypeDto deviceType in deviceTypes)
		{
			list.Add(deviceType.Name);
		}
		return list.ToArray();
	}

	private string[] GetOeeShiftGroupFields(List<DeviceTypeDto> deviceTypes)
	{
		List<string> list = new List<string> { "班次", "班次日期", "设备名称" };
		foreach (DeviceTypeDto deviceType in deviceTypes)
		{
			list.Add(deviceType.Name);
		}
		return list.ToArray();
	}

	private string[] GetOeeDateGroupFields(List<DeviceTypeDto> deviceTypes)
	{
		List<string> list = new List<string> { "班次日期", "设备名称" };
		foreach (DeviceTypeDto deviceType in deviceTypes)
		{
			list.Add(deviceType.Name);
		}
		return list.ToArray();
	}

	private async Task UpdateAggTable(Guid tableId, IDictionary<string, object?> group, List<(string FieldName, string Operator, object? Value)> conditions)
	{
		IDictionary<string, object> dictionary = await _filingTableService.DataQuerySingleAsync(tableId, conditions);
		if (dictionary == null)
		{
			group["记录时间"] = DateTime.Now;
			await _filingTableService.DataInsertAsync(tableId, group);
			return;
		}
		object item = dictionary["_id"];
		List<(string, string, object)> conditions2 = new List<(string, string, object)> { ("_id", "=", item) };
		await _filingTableService.DataUpdateAsync(tableId, conditions2, group);
	}

	private decimal GetDecimalValue(IDictionary<string, object?> data, string key)
	{
		if (data.TryGetValue(key, out object value) && value != null)
		{
			return Convert.ToDecimal(value);
		}
		return 0m;
	}

	private void UpdateOeeGroup(IDictionary<string, object?> group, Planning planning, DateTime updateTime)
	{
		group.Add("统计时间", updateTime);
		ShiftOrDatePlan shiftPlan = planning.ShiftPlan;
		decimal num = shiftPlan.RunMinutes(updateTime);
		group.Add("计划运行时间(min)", num);
		decimal num2 = planning.PlanOutput * shiftPlan.TimeRate;
		group.Add("计划产量", num2);
		decimal decimalValue = GetDecimalValue(group, "实际运行时间(min)");
		decimal decimalValue2 = GetDecimalValue(group, "产量");
		decimal decimalValue3 = GetDecimalValue(group, "良品数");
		decimal num3 = ((planning.CycleTime <= 0m) ? 0m : (60m / planning.CycleTime * decimalValue));
		group.Add("理论产量", num3);
		decimal num4 = ((num <= 0m) ? 0m : (decimalValue / num));
		group.Add("时间利用率", num4);
		decimal num5 = ((num3 <= 0m) ? 0m : (decimalValue2 / num3));
		group.Add("性能利用率", num5);
		decimal num6 = ((decimalValue2 <= 0m) ? 0m : (decimalValue3 / decimalValue2));
		group.Add("合格率", num6);
		decimal num7 = num4 * num5 * num6;
		group.Add("OEE", num7);
		decimal num8 = ((num2 <= 0m) ? 0m : (decimalValue2 / num2));
		group.Add("达成率", num8);
	}

	private async Task<dynamic?> GetPeriodAgg(GroupIdentity groupIdentity, List<DeviceTypeDto> deviceTypes)
	{
		string sumField = _filingTableService.GetMethodWrapper().Quto("累计时长(min)");
		string[] groupByFields = GetPeriodShiftGroupFields(deviceTypes);
		using QueryFactory queryFactory = await _filingTableService.GetQueryFactoryAsync();
		Query query = queryFactory.Query();
		query.From(DataConsts.TablePeriodBaseId.ToString()).Select(groupByFields).SelectRaw("SUM(" + sumField + ") AS " + sumField)
			.Where("班次", groupIdentity.Shift)
			.Where("班次日期", groupIdentity.ShiftDate)
			.Where("设备名称", groupIdentity.DeviceName)
			.Where("设备状态", groupIdentity.State)
			.GroupBy(groupByFields);
		return await query.FirstOrDefaultAsync();
	}

	private async Task<dynamic?> GetOeeShiftAgg(GroupIdentity groupIdentity, List<DeviceTypeDto> deviceTypes)
	{
		string sumField = _filingTableService.GetMethodWrapper().Quto("实际运行时间(min)");
		string[] groupByFields = GetOeeShiftGroupFields(deviceTypes);
		using QueryFactory queryFactory = await _filingTableService.GetQueryFactoryAsync();
		Query query = queryFactory.Query();
		query.From(DataConsts.TableOeeBaseId.ToString()).Select(groupByFields).SelectRaw("SUM(" + sumField + ") AS " + sumField)
			.SelectRaw("SUM(产量) AS 产量")
			.SelectRaw("SUM(良品数) AS 良品数")
			.SelectRaw("SUM(不良数) AS 不良数")
			.Where("班次", groupIdentity.Shift)
			.Where("班次日期", groupIdentity.ShiftDate)
			.Where("设备名称", groupIdentity.DeviceName)
			.GroupBy(groupByFields);
		return await query.FirstOrDefaultAsync();
	}

	private async Task<dynamic?> GetOeeDateAgg(GroupIdentity groupIdentity, List<DeviceTypeDto> deviceTypes)
	{
		string sumField = _filingTableService.GetMethodWrapper().Quto("实际运行时间(min)");
		string[] groupByFields = GetOeeDateGroupFields(deviceTypes);
		using QueryFactory queryFactory = await _filingTableService.GetQueryFactoryAsync();
		Query query = queryFactory.Query();
		query.From(DataConsts.TableOeeBaseId.ToString()).Select(groupByFields).SelectRaw("SUM(" + sumField + ") AS " + sumField)
			.SelectRaw("SUM(产量) AS 产量")
			.SelectRaw("SUM(良品数) AS 良品数")
			.SelectRaw("SUM(不良数) AS 不良数")
			.Where("班次日期", groupIdentity.ShiftDate)
			.Where("设备名称", groupIdentity.DeviceName)
			.GroupBy(groupByFields);
		return await query.FirstOrDefaultAsync();
	}

	public DataService(ConfigDbContext dbContext, IProjectAccessor projectAccessor, IFilingTableService filingTableService, IDataRuntimeConfig dataRuntimeConfig, IFilingTableRepository filingTableRepository, ILogger<DataService> logger)
	{
		_dbContext = dbContext;
		_projectAccessor = projectAccessor;
		_dataRuntimeConfig = dataRuntimeConfig;
		_filingTableRepository = filingTableRepository;
		_filingTableService = filingTableService;
		_logger = logger;
	}

	public async Task SyncStructAsync()
	{
		List<DeviceType> deviceTypes = await EntityFrameworkQueryableExtensions.ToListAsync(_dbContext.DeviceTypes.OrderBy((DeviceType a) => a.SortOrder));
		await SyncFilingTable(DataConsts.TablePeriodBaseId, "a9243e3c-d015-4fb7-a8a6-fccd1e4cb1b1", deviceTypes);
		await SyncFilingTable(DataConsts.TableOeeBaseId, "4966d4f2-827a-41cd-b8cb-82001f1816d1", deviceTypes);
		await SyncFilingTable(DataConsts.TablePeriodShiftId, "b7d99185-9532-436d-9fa9-47953017881e", deviceTypes);
		await SyncFilingTable(DataConsts.TableOeeShiftId, "70228423-222c-42d1-9c0b-1da4e8aa6834", deviceTypes);
		await SyncFilingTable(DataConsts.TableOeeDateId, "30826287-de22-44ef-a497-dd000872130d", deviceTypes);
	}

	public async Task AddShutdownReasonFieldsAsync()
	{
		List<FilingTableField> oldFields = (await _filingTableRepository.GetFilingTableFieldsAsync(DataConsts.TablePeriodBaseId)).OrderBy((FilingTableField o) => o.Sort).ToList();
		if (GetFieldById(oldFields, "2d2c159b-7776-45cf-885b-31a4727087ca") != null)
		{
			return;
		}
		List<FilingTableField> newFields = new List<FilingTableField>();
		List<FilingTableField> updatingFields = new List<FilingTableField>();
		List<FilingTableField> list = new List<FilingTableField>();
		int num = 0;
		foreach (FilingTableField item4 in oldFields)
		{
			if (item4.Id == "bb8d4bd1-efcc-44b7-a343-cdd9d710867e")
			{
				FilingTableField filingTableField = new FilingTableField
				{
					Id = "7e71b480-2bb6-4454-8126-cadee4cd4455",
					FilingTableId = item4.FilingTableId,
					FieldName = "状态类别",
					FieldType = FieldType.文本,
					AssociatedVariable = string.Empty,
					Formula = string.Empty,
					IsMultipleLanguage = true
				};
				num = (filingTableField.Sort = num + 1);
				FilingTableField item = filingTableField;
				newFields.Add(item);
				list.Add(item);
				FilingTableField filingTableField2 = new FilingTableField
				{
					Id = "1c9b150f-201e-40a7-821d-239a6ba38686",
					FilingTableId = item4.FilingTableId,
					FieldName = "状态原因",
					FieldType = FieldType.文本,
					AssociatedVariable = string.Empty,
					Formula = string.Empty
				};
				num = (filingTableField2.Sort = num + 1);
				FilingTableField item2 = filingTableField2;
				newFields.Add(item2);
				list.Add(item2);
			}
			num = (item4.Sort = num + 1);
			newFields.Add(item4);
			updatingFields.Add(item4);
		}
		FilingTableField item3 = new FilingTableField
		{
			Id = "2d2c159b-7776-45cf-885b-31a4727087ca",
			FilingTableId = DataConsts.TablePeriodBaseId,
			FieldName = "是否当前状态",
			FieldType = FieldType.文本,
			AssociatedVariable = string.Empty,
			Formula = string.Empty,
			Sort = num + 1
		};
		newFields.Add(item3);
		list.Add(item3);
		await _filingTableRepository.AddFilingTableFieldsAsync(list);
		await _filingTableRepository.UpdateFilingTableFieldsAsync(updatingFields);
		await RunMigration(DataConsts.TablePeriodBaseId, oldFields, newFields);
	}

	public async Task UpdateMultiLanguageFieldsAsync()
	{
		FilingTableField filingTableField = await _filingTableRepository.GetFilingTableFieldAsync("7e71b480-2bb6-4454-8126-cadee4cd4455");
		if (filingTableField != null && !filingTableField.IsMultipleLanguage)
		{
			filingTableField.IsMultipleLanguage = true;
			await _filingTableRepository.UpdateFilingTableFieldsAsync(new List<FilingTableField> { filingTableField });
		}
		List<DeviceType> deviceTypes = await EntityFrameworkQueryableExtensions.ToListAsync(_dbContext.DeviceTypes);
		if (deviceTypes.Count == 0)
		{
			return;
		}
		string deviceTypeFieldId = GetDeviceTypeFieldId(DataConsts.TablePeriodBaseId, deviceTypes[0]);
		FilingTableField filingTableField2 = await _filingTableRepository.GetFilingTableFieldAsync(deviceTypeFieldId);
		if (filingTableField2 == null || filingTableField2.IsMultipleLanguage)
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (DeviceType item in deviceTypes)
		{
			list.Add(GetDeviceTypeFieldId(DataConsts.TablePeriodBaseId, item));
			list.Add(GetDeviceTypeFieldId(DataConsts.TableOeeBaseId, item));
			list.Add(GetDeviceTypeFieldId(DataConsts.TablePeriodShiftId, item));
			list.Add(GetDeviceTypeFieldId(DataConsts.TableOeeShiftId, item));
			list.Add(GetDeviceTypeFieldId(DataConsts.TableOeeDateId, item));
		}
		List<FilingTableField> list2 = await _filingTableRepository.GetFilingTableFieldsAsync(list.ToArray());
		foreach (FilingTableField item2 in list2)
		{
			item2.IsMultipleLanguage = true;
		}
		await _filingTableRepository.UpdateFilingTableFieldsAsync(list2);
	}

	public async Task InsertPeriodBaseAsync(IDictionary<string, object?> data)
	{
		await _filingTableService.DataInsertAsync(DataConsts.TablePeriodBaseId, data);
	}

	public async Task InsertPeriodBaseAsync(List<string> columns, List<List<object?>> dataList)
	{
		List<List<object?>> insertingList = new List<List<object>>();
		foreach (List<object> data in dataList)
		{
			if (!(await IsPeriodBaseInsertedAsync(data)))
			{
				insertingList.Add(data);
			}
		}
		if (insertingList.Count != 0)
		{
			await _filingTableService.DataInsertAsync(DataConsts.TablePeriodBaseId, columns, dataList);
		}
	}

	public async Task<int> UpdatePeriodBaseAsync(IDictionary<string, object?> data, string deviceName, string state, DateTime startTime)
	{
		List<(string, string, object)> conditions = new List<(string, string, object)>
		{
			("开始时间", ">=", GetSecondTime(startTime)),
			("设备名称", "=", deviceName),
			("设备状态", "=", state)
		};
		return await _filingTableService.DataUpdateAsync(DataConsts.TablePeriodBaseId, conditions, data);
	}

	public async Task<int> UpdatePeriodBaseIsCurrentStateAsync()
	{
		List<(string, string, object)> conditions = new List<(string, string, object)> { ("是否当前状态", "=", "是") };
		List<IDictionary<string, object>> source = (await _filingTableService.DataQueryAsync(DataConsts.TablePeriodBaseId, conditions)).ToList();
		if (!source.Any())
		{
			return 0;
		}
		List<object> item = source.Select((IDictionary<string, object> d) => d["_id"]).ToList();
		conditions = new List<(string, string, object)> { ("_id", "IN", item) };
		Dictionary<string, object> dataList = new Dictionary<string, object> { { "是否当前状态", "否" } };
		return await _filingTableService.DataUpdateAsync(DataConsts.TablePeriodBaseId, conditions, dataList);
	}

	public async Task InsertOeeBaseAsync(IDictionary<string, object?> data)
	{
		await _filingTableService.DataInsertAsync(DataConsts.TableOeeBaseId, data);
	}

	public async Task InsertOeeBaseAsync(List<string> columns, List<List<object?>> dataList)
	{
		await _filingTableService.DataInsertAsync(DataConsts.TableOeeBaseId, columns, dataList);
	}

	private async Task SyncFilingTable(Guid tableId, string deviceNameFieldId, List<DeviceType> deviceTypes)
	{
		List<FilingTableField> oldFields = await _filingTableRepository.GetFilingTableFieldsAsync(tableId);
		List<FilingTableField> newFields = new List<FilingTableField>();
		FilingTableField deviceNameField = GetFieldById(oldFields, deviceNameFieldId);
		newFields.Add(deviceNameField);
		List<FilingTableField> insertingFields = new List<FilingTableField>();
		int num = deviceNameField.Sort;
		foreach (DeviceType deviceType in deviceTypes)
		{
			FilingTableField filingTableField = new FilingTableField
			{
				Id = GetDeviceTypeFieldId(tableId, deviceType),
				FilingTableId = deviceNameField.FilingTableId,
				FieldName = deviceType.Name,
				FieldType = FieldType.文本,
				AssociatedVariable = string.Empty,
				Formula = string.Empty,
				IsMultipleLanguage = true
			};
			num = (filingTableField.Sort = num + 1);
			FilingTableField item = filingTableField;
			newFields.Add(item);
			insertingFields.Add(item);
		}
		List<FilingTableField> updatingFields = new List<FilingTableField>();
		List<FilingTableField> list = new List<FilingTableField>();
		foreach (FilingTableField item2 in oldFields.OrderBy((FilingTableField p) => p.Sort))
		{
			if (!(item2.Id == deviceNameFieldId))
			{
				if (item2.Id.StartsWith("DeviceType_"))
				{
					list.Add(item2);
					continue;
				}
				num = (item2.Sort = num + 1);
				newFields.Add(item2);
				updatingFields.Add(item2);
			}
		}
		await _filingTableRepository.DeleleFilingTableFieldsAsync(list);
		await _filingTableRepository.AddFilingTableFieldsAsync(insertingFields);
		await _filingTableRepository.UpdateFilingTableFieldsAsync(updatingFields);
		await RunMigration(deviceNameField.FilingTableId, oldFields, newFields);
	}

	private async Task RunMigration(Guid tableId, List<FilingTableField> oldFields, List<FilingTableField> newFields)
	{
		try
		{
			IDataMigrationProvider[] migrationProviders = Array.Empty<IDataMigrationProvider>();
			await DataMigratorHelper.RunMigratorAsync(_projectAccessor, _dataRuntimeConfig.GetCurrentProvider(), tableId.ToString(), newFields.Select((FilingTableField x) => DataMigratorHelper.ConvertToMig(x, migrationProviders, tableId.ToString())).Concat(new MigrateFillingField[1] { DataMigratorHelper.ModelTimeField(migrationProviders, tableId.ToString()) }), oldFields.Select((FilingTableField x) => DataMigratorHelper.ConvertToMig(x, migrationProviders, tableId.ToString())).Concat(new MigrateFillingField[1] { DataMigratorHelper.ModelTimeField(migrationProviders, tableId.ToString()) }), _logger);
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "迁移设备运行统计数据表{TableId}发生异常", tableId);
		}
	}

	private FilingTableField? GetFieldById(List<FilingTableField> fields, string fieldId)
	{
		return fields.FirstOrDefault((FilingTableField f) => f.Id == fieldId);
	}

	private string GetDeviceTypeFieldId(Guid tableId, DeviceType type)
	{
		if (tableId == DataConsts.TablePeriodBaseId)
		{
			return "DeviceType_PeriodBase_" + type.Id;
		}
		if (tableId == DataConsts.TableOeeBaseId)
		{
			return "DeviceType_OeeBase_" + type.Id;
		}
		if (tableId == DataConsts.TablePeriodShiftId)
		{
			return "DeviceType_PeriodShift_" + type.Id;
		}
		if (tableId == DataConsts.TableOeeShiftId)
		{
			return "DeviceType_OeeShift_" + type.Id;
		}
		if (tableId == DataConsts.TableOeeDateId)
		{
			return "DeviceType_OeeDate_" + type.Id;
		}
		throw new CMSArgumentException($"Table {tableId} not support.");
	}

	private DateTime GetSecondTime(DateTime time)
	{
		return new DateTime(time.Year, time.Month, time.Day, time.Hour, time.Minute, time.Second);
	}

	private async Task<bool> IsPeriodBaseInsertedAsync(List<object?> data)
	{
		string item = data[1]?.ToString() ?? string.Empty;
		DateTime? dateTime = data[data.Count - 2] as DateTime?;
		string item2 = data[data.Count - 3]?.ToString() ?? string.Empty;
		string state = data[data.Count - 6]?.ToString() ?? string.Empty;
		DateTime? dateTime2 = data[data.Count - 9] as DateTime?;
		List<(string, string, object)> conditions = new List<(string, string, object)>
		{
			("开始时间", ">=", GetSecondTime(dateTime2.Value)),
			("设备名称", "=", item),
			("班次", "=", item2),
			("班次日期", "=", dateTime)
		};
		string orderByRaw = "开始时间 DESC";
		IDictionary<string, object> dictionary = await _filingTableService.DataQuerySingleAsync(DataConsts.TablePeriodBaseId, conditions, orderByRaw);
		if (dictionary == null)
		{
			return false;
		}
		string text = dictionary["设备状态"]?.ToString();
		return state == text;
	}

	public async Task<int> UpdateReasonAsync(StateUpdateReasonDto dto)
	{
		if (dto.Ids.Length == 0)
		{
			return 0;
		}
		StateReason reason = await _dbContext.StateReasons.FindAsync(dto.ReasonId);
		StateType stateType = await _dbContext.StateTypes.FindAsync(reason.TypeId);
		Dictionary<string, object?> data = new Dictionary<string, object>
		{
			{ "状态类别", stateType.Name },
			{ "状态原因", reason.Name }
		};
		int num = 0;
		long[] ids = dto.Ids;
		foreach (long num2 in ids)
		{
			List<(string, string, object)> conditions = new List<(string, string, object)> { ("_id", "=", num2) };
			int num3 = num;
			num = num3 + await _filingTableService.DataUpdateAsync(DataConsts.TablePeriodBaseId, conditions, data);
		}
		return num;
	}

	public async Task<int> UpdateReasonAsync(string oldType, string oldReason, string newType, string newReason)
	{
		Dictionary<string, object> dataList = new Dictionary<string, object>
		{
			{ "状态类别", newType },
			{ "状态原因", newReason }
		};
		List<(string, string, object)> conditions = new List<(string, string, object)>
		{
			("状态类别", "=", oldType),
			("状态原因", "=", oldReason)
		};
		return await _filingTableService.DataUpdateAsync(DataConsts.TablePeriodBaseId, conditions, dataList);
	}

	public async Task<IEnumerable<IDictionary<string, object?>>> GetPendingAsync()
	{
		List<(string, string, object)> conditions = new List<(string, string, object)>
		{
			("是否当前状态", "=", "是"),
			("状态类别", "=", "未标识")
		};
		string orderByRaw = "开始时间 DESC";
		List<IDictionary<string, object>> list = (await _filingTableService.DataQueryAsync(DataConsts.TablePeriodBaseId, conditions, orderByRaw)).ToList();
		foreach (IDictionary<string, object> item in list)
		{
			RemoveExpandTimeFields(item);
			DateTime? dateTime = item["开始时间"] as DateTime?;
			if (dateTime.HasValue)
			{
				item["开始时间"] = dateTime.Value.ToString("yyyy-MM-dd HH:mm:ss");
			}
		}
		return list;
	}

	public async Task<IEnumerable<StateReasonStatsDto>> GetRecentStatsAsync(string state)
	{
		List<(string, string, object)> conditions = new List<(string, string, object)> { ("设备状态", "=", state) };
		string orderByRaw = "开始时间 DESC";
		IEnumerable<IDictionary<string, object>> enumerable = await _filingTableService.DataQueryAsync(DataConsts.TablePeriodBaseId, conditions, orderByRaw, 100);
		Dictionary<string, StateReasonStatsDto> dictionary = new Dictionary<string, StateReasonStatsDto>();
		foreach (IDictionary<string, object> item in enumerable)
		{
			string text = item["状态类别"]?.ToString() ?? string.Empty;
			string text2 = item["状态原因"]?.ToString() ?? string.Empty;
			if (!(text == "未标识") && !string.IsNullOrWhiteSpace(text2) && !(text2 == "未标识"))
			{
				string key = text + "_" + text2;
				if (dictionary.TryGetValue(key, out var value))
				{
					value.Count++;
					continue;
				}
				dictionary[key] = new StateReasonStatsDto
				{
					Type = text,
					Reason = text2,
					Count = 1
				};
			}
		}
		return dictionary.Values.OrderByDescending((StateReasonStatsDto s) => s.Count).Take(5).ToList();
	}

	private void RemoveExpandTimeFields(IDictionary<string, object?> data)
	{
		foreach (string item in data.Keys.Where((string k) => k.StartsWith("__$")).ToList())
		{
			data.Remove(item);
		}
	}
}
