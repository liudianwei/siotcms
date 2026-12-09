using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.DataPersistence.Data;
using CMS.Project.Abstractions;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.Abstractions.Repository;
using CMS.Unit.Alarm.Abstractions.Services;
using CMS.Unit.Alarm.Models;
using CMS.Unit.Alarm.Models.Enums;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;
using CMS.Unit.DataConfig.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Alarm;

public class AlarmTableService : IAlarmTableService
{
	private readonly IFilingTableRepository _filingTableRepository;

	private readonly IProjectAccessor _projectAccessor;

	private readonly IDataRuntimeConfig _dataRuntimeConfig;

	private readonly IAlarmTypeGroupRepository _typeGroupRepository;

	private readonly ILogger<AlarmTableService> _logger;

	private readonly IEnumerable<IDataMigrationProvider> _migrationProviders;

	private readonly IAlarmProcessValueConfigRepository _processValueConfigRepository;

	public AlarmTableService(IFilingTableRepository filingTableRepository, IProjectAccessor projectAccessor, IDataRuntimeConfig dataRuntimeConfig, IAlarmTypeGroupRepository typeGroupRepository, ILogger<AlarmTableService> logger, IEnumerable<IDataMigrationProvider> migrationProviders, IAlarmProcessValueConfigRepository processValueConfigRepository)
	{
		_filingTableRepository = filingTableRepository;
		_projectAccessor = projectAccessor;
		_dataRuntimeConfig = dataRuntimeConfig;
		_typeGroupRepository = typeGroupRepository;
		_logger = logger;
		_migrationProviders = migrationProviders;
		_processValueConfigRepository = processValueConfigRepository;
	}

	public async Task MigrationAlarmTable()
	{
		Guid[] ids = new Guid[2]
		{
			AlarmTableConst.AlarmRealtimeTableID,
			AlarmTableConst.AlarmHistoryTableID
		};
		List<FilingTable> alarmTables = await _filingTableRepository.GetFilingTablesAsync(ids);
		List<AlarmTypeGroup> typeGroups = await EntityFrameworkQueryableExtensions.ToListAsync(from p in _typeGroupRepository.AsQueryable()
			orderby p.CreateTime
			select p);
		List<AlarmProcessValueConfig> processValues = await EntityFrameworkQueryableExtensions.ToListAsync(from p in _processValueConfigRepository.AsQueryable()
			orderby p.SortOrder
			select p);
		foreach (FilingTable alarmTable in alarmTables)
		{
			List<FilingTableField> oldTableFields = await _filingTableRepository.GetFilingTableFieldsAsync(alarmTable.Id);
			List<FilingTableField> newTableFields = await _filingTableRepository.GetFilingTableFieldsAsync(alarmTable.Id);
			newTableFields.RemoveAll((FilingTableField p) => !string.IsNullOrWhiteSpace(p.Id) && p.Id.StartsWith("Alarm"));
			List<FilingTableField> collection = typeGroups.Select((AlarmTypeGroup p) => new FilingTableField
			{
				Id = GetTypeGroupFieldID(alarmTable, p),
				FilingTableId = alarmTable.Id,
				FieldName = p.Name,
				FieldType = CMS.Unit.DataConfig.Models.Enums.FieldType.文本,
				IsMultipleLanguage = true,
				Sort = 999 + p.Sort
			}).ToList();
			newTableFields.AddRange(collection);
			List<FilingTableField> collection2 = processValues.Select((AlarmProcessValueConfig p) => new FilingTableField
			{
				Id = GetProcessValueFieldID(alarmTable, p),
				FilingTableId = alarmTable.Id,
				FieldName = p.Name,
				FieldType = ToDataFieldType(p.DataType),
				IsMultipleLanguage = false,
				Sort = 1999 + p.SortOrder
			}).ToList();
			newTableFields.AddRange(collection2);
			int num = 0;
			foreach (FilingTableField item in newTableFields.OrderBy((FilingTableField p) => p.Sort))
			{
				num = (item.Sort = num + 1);
				item.AssociatedVariable = string.Empty;
				item.Formula = string.Empty;
			}
			await _filingTableRepository.DeleleFilingTableFieldsAsync(oldTableFields.Where((FilingTableField p) => !string.IsNullOrWhiteSpace(p.Id) && p.Id.StartsWith("Alarm")).ToList());
			await _filingTableRepository.AddFilingTableFieldsAsync(newTableFields.Where((FilingTableField p) => !string.IsNullOrWhiteSpace(p.Id) && p.Id.StartsWith("Alarm")).ToList());
			try
			{
				await DataMigratorHelper.RunMigratorAsync(_projectAccessor, _dataRuntimeConfig.GetCurrentProvider(), alarmTable.Id.ToString(), newTableFields.Select((FilingTableField x) => DataMigratorHelper.ConvertToMig(x, _migrationProviders, alarmTable.Id.ToString())).Concat(new MigrateFillingField[1] { DataMigratorHelper.ModelTimeField(_migrationProviders, alarmTable.Id.ToString()) }), oldTableFields.Select((FilingTableField x) => DataMigratorHelper.ConvertToMig(x, _migrationProviders, alarmTable.Id.ToString())).Concat(new MigrateFillingField[1] { DataMigratorHelper.ModelTimeField(_migrationProviders, alarmTable.Id.ToString()) }), _logger);
			}
			catch (Exception ex)
			{
				_logger.LogError("迁移报警表类别组字段发生异常", ex);
			}
		}
	}

	private string GetTypeGroupFieldID(FilingTable filingTable, AlarmTypeGroup alarmTypeGroup)
	{
		if (filingTable.Id == AlarmTableConst.AlarmRealtimeTableID)
		{
			return $"AlarmRealtimeTable_{alarmTypeGroup.Id}";
		}
		if (filingTable.Id == AlarmTableConst.AlarmHistoryTableID)
		{
			return $"AlarmHistoryTable_{alarmTypeGroup.Id}";
		}
		throw new NotSupportedException();
	}

	private string GetProcessValueFieldID(FilingTable filingTable, AlarmProcessValueConfig processValueConfig)
	{
		if (filingTable.Id == AlarmTableConst.AlarmRealtimeTableID)
		{
			return $"AlarmRealtimeTable_{processValueConfig.Id}";
		}
		if (filingTable.Id == AlarmTableConst.AlarmHistoryTableID)
		{
			return $"AlarmHistoryTable_{processValueConfig.Id}";
		}
		throw new NotSupportedException();
	}

	private static CMS.Unit.DataConfig.Models.Enums.FieldType ToDataFieldType(CMS.Unit.Alarm.Models.Enums.FieldType fieldType)
	{
		return fieldType switch
		{
			CMS.Unit.Alarm.Models.Enums.FieldType.文本 => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			CMS.Unit.Alarm.Models.Enums.FieldType.数值 => CMS.Unit.DataConfig.Models.Enums.FieldType.数值, 
			CMS.Unit.Alarm.Models.Enums.FieldType.日期 => CMS.Unit.DataConfig.Models.Enums.FieldType.日期, 
			CMS.Unit.Alarm.Models.Enums.FieldType.Unknow => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			_ => CMS.Unit.DataConfig.Models.Enums.FieldType.Unknow, 
		};
	}
}
