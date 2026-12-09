using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.Abstractions.Repository;
using CMS.Unit.Alarm.Abstractions.Services;
using CMS.Unit.Alarm.DTO;
using CMS.Unit.Alarm.Models;
using CMS.Unit.Alarm.Models.Enums;
using CMS.Unit.RuntimeValue.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Alarm;

public class AlarmDataOperator : IAlarmDataOperator, IQueueCacheable
{
	private static readonly ConcurrentDictionary<string, AlarmStateCacheItem> _alarmTriggerStateMap = new ConcurrentDictionary<string, AlarmStateCacheItem>();

	private readonly IServiceScopeFactory _serviceScopeFactory;

	private readonly IExpressionExecutor _expressionExecutor;

	private readonly ILogger<AlarmDataOperator> _logger;

	private IServiceScope _currentScope;

	private IAlarmPointService _alarmPointService;

	private IAlarmRecordConfigService _alarmRecordConfigService;

	private IAlarmRecordRepository _alarmRecordRepository;

	private Dictionary<string, AlarmRecordConfigDTO> _alarmRecordConfigCache = new Dictionary<string, AlarmRecordConfigDTO>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, AlarmPoint> _alarmPointCache = new Dictionary<string, AlarmPoint>(StringComparer.OrdinalIgnoreCase);

	private PubSubClient _pubSubClient;

	public int CurrentQueueLength => _alarmRecordRepository.CurrentQueueLength;

	public AlarmDataOperator(IServiceScopeFactory serviceScopeFactory, PubSubClient pubSubClient, IExpressionExecutor expressionExecutor, ILogger<AlarmDataOperator> logger)
	{
		_serviceScopeFactory = serviceScopeFactory ?? throw new ArgumentNullException("serviceScopeFactory");
		_pubSubClient = pubSubClient ?? throw new ArgumentNullException("pubSubClient");
		_expressionExecutor = expressionExecutor;
		_logger = logger;
	}

	public async Task InitAsync()
	{
		IServiceScope currentScope = _currentScope;
		_currentScope = _serviceScopeFactory.CreateScope();
		currentScope?.Dispose();
		await LoadAlarmStateCacheAsync();
		await LoadAlarmPointCacheAsync();
		await ReloadAlarmRecordConfigCacheAsync();
	}

	private async Task LoadAlarmStateCacheAsync()
	{
		_alarmRecordRepository = _currentScope.ServiceProvider.GetRequiredService<IAlarmRecordRepository>();
		_alarmRecordRepository.Init();
		(from p in (await _alarmRecordRepository.GetRealtimeRecordsAsync()).Select((IDictionary<string, object> p) => Cast(p)).ToList()
			where !string.IsNullOrWhiteSpace(p.AlarmPointID)
			select p).ToList().ForEach((AlarmStateCacheItem p) =>
		{
			_alarmTriggerStateMap[p.AlarmPointID] = p;
		});
	}

	private async Task LoadAlarmPointCacheAsync()
	{
		_alarmPointService = _currentScope.ServiceProvider.GetRequiredService<IAlarmPointService>();
		List<AlarmPoint> source = (await _alarmPointService.GetListAsync()).ToList();
		_alarmPointCache = source.ToDictionary((AlarmPoint p) => p.Id.ToString(), StringComparer.OrdinalIgnoreCase);
	}

	public async Task ReloadAlarmRecordConfigCacheAsync()
	{
		_alarmRecordConfigService = _currentScope.ServiceProvider.GetRequiredService<IAlarmRecordConfigService>();
		List<AlarmRecordConfigDTO> list = (await _alarmRecordConfigService.GetListAsync(null, null, null, null)).ToList();
		Dictionary<string, AlarmRecordConfigDTO> dictionary = new Dictionary<string, AlarmRecordConfigDTO>(list.Count, StringComparer.OrdinalIgnoreCase);
		foreach (AlarmRecordConfigDTO item in list)
		{
			dictionary[item.AlarmPointId.ToString()] = item;
		}
		_alarmRecordConfigCache = dictionary;
	}

	public bool SetAlarmTriggerState(string alarmPointID, AlarmTriggerState after, out AlarmStateCacheItem stateCacheItem, bool isForceIgnoreToHistoryTable = false, IDataPipelineParts alarmUnit = null, Dictionary<string, object> linkVariableValueMap = null, DateTime? triggerTime = null)
	{
		DateTime value = triggerTime ?? DateTime.Now;
		_alarmTriggerStateMap.TryGetValue(alarmPointID, out AlarmStateCacheItem value2);
		if (after == AlarmTriggerState.Active && (value2 == null || value2.TriggerState != AlarmTriggerState.Active))
		{
			if (!_alarmPointCache.TryGetValue(alarmPointID, out AlarmPoint value3))
			{
				stateCacheItem = null;
				return false;
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (AlarmPointProcessValueConfig processValueConfig in value3.ProcessValueConfigs)
			{
				try
				{
					object result = _expressionExecutor.ExecuteAsync(processValueConfig.Expression).GetAwaiter().GetResult();
					dictionary[processValueConfig.Name] = ConvertProcessValue(result, processValueConfig.DataType);
				}
				catch (Exception exception)
				{
					_logger.LogWarning(exception, "计算表达式 {Expression} 失败", processValueConfig.Expression);
				}
			}
			AlarmStateCacheItem alarmStateCacheItem = CreateCacheItem(value3, after, linkVariableValueMap, dictionary, value);
			InsertIntoRealtimeTable(alarmStateCacheItem);
			_alarmTriggerStateMap[alarmPointID] = alarmStateCacheItem;
			if (alarmUnit != null)
			{
				PublishAlarmTableCompleteEvent(alarmUnit, AlarmTableConst.AlarmRealtimeTableID);
			}
			stateCacheItem = alarmStateCacheItem;
			return true;
		}
		if (after == AlarmTriggerState.Inactive && value2 != null && value2.TriggerState == AlarmTriggerState.Active)
		{
			value2.TriggerState = AlarmTriggerState.Inactive;
			value2.ResumTime = value;
			RemoveFromRealtimeTable(value2);
			AlarmRecordConfigDTO alarmRecordConfig = GetAlarmRecordConfig(value2.AlarmPointID);
			if (!isForceIgnoreToHistoryTable && (alarmRecordConfig == null || alarmRecordConfig.IsCheck))
			{
				InsertIntoHistoryTable(value2);
			}
			_alarmTriggerStateMap.Remove(alarmPointID, out var value4);
			if (alarmUnit != null)
			{
				PublishAlarmTableCompleteEvent(alarmUnit, AlarmTableConst.AlarmRealtimeTableID);
				PublishAlarmTableCompleteEvent(alarmUnit, AlarmTableConst.AlarmHistoryTableID);
			}
			stateCacheItem = value4;
			return true;
		}
		stateCacheItem = null;
		return false;
	}

	public AlarmTriggerState GetAlarmTriggerState(string alarmPointID)
	{
		if (!_alarmTriggerStateMap.TryGetValue(alarmPointID, out AlarmStateCacheItem value))
		{
			return AlarmTriggerState.Inactive;
		}
		return value.TriggerState;
	}

	private object? ConvertProcessValue(object? value, FieldType dataType)
	{
		if (value == null)
		{
			return null;
		}
		return dataType switch
		{
			FieldType.日期 => (object?)ObjectConverter.ToDateTime(value), 
			FieldType.数值 => ObjectConverter.ToDecimal(value), 
			_ => value.ToString(), 
		};
	}

	private AlarmStateCacheItem CreateCacheItem(AlarmPoint alarmPoint, AlarmTriggerState after, Dictionary<string, object> linkVariableValueMap, Dictionary<string, object?> processValueMap, DateTime? triggerTime = null)
	{
		DateTime value = triggerTime ?? DateTime.Now;
		return new AlarmStateCacheItem
		{
			AlarmPointID = alarmPoint.Id.ToString(),
			AlarmTime = value,
			TriggerState = after,
			AlarmGroupName = alarmPoint.AlarmGroup.Name,
			AlarmName = alarmPoint.Name,
			AlarmContent = alarmPoint.Content,
			AlarmLevel = alarmPoint.AlarmLevel.Name,
			AlarmRemark = alarmPoint.Remark,
			AlarmTypeGroupColumns = (from p in alarmPoint.AlarmTypes
				group p by p.AlarmTypeGroup.Name into g
				select new AlarmTypeGroupColumn
				{
					AlarmTypeGroupName = g.Key,
					AlarmTypeNames = g.Select((AlarmType p) => p.Name).ToList()
				} into p
				orderby p.AlarmTypeGroupName
				select p).ToList(),
			LinkVariableValueMap = linkVariableValueMap,
			ProcessValueMap = processValueMap
		};
	}

	private AlarmRecordConfigDTO? GetAlarmRecordConfig(string alarmPointID)
	{
		if (!_alarmRecordConfigCache.TryGetValue(alarmPointID, out AlarmRecordConfigDTO value))
		{
			return null;
		}
		return value;
	}

	private void InsertIntoHistoryTable(AlarmStateCacheItem cacheItem)
	{
		_alarmRecordRepository.AddHistoryRecord(new List<AlarmStateCacheItem> { cacheItem });
	}

	private void InsertIntoRealtimeTable(AlarmStateCacheItem cacheItem)
	{
		_alarmRecordRepository.AddRealtimeRecord(new List<AlarmStateCacheItem> { cacheItem });
	}

	private void RemoveFromRealtimeTable(AlarmStateCacheItem cacheItem)
	{
		_alarmRecordRepository.DeleteRealtimeRecord(new List<AlarmStateCacheItem> { cacheItem });
	}

	private void PublishAlarmTableCompleteEvent(IDataPipelineParts alarmUnit, Guid alarmTableID)
	{
		DataMessage dataMessage = new DataMessage(alarmUnit.ID, alarmUnit.NodeType.ToString())
		{
			ID = Guid.NewGuid().ToString("N")
		};
		dataMessage.AddProcessFlowInfo(alarmUnit);
		dataMessage.UpdateProcessFlowInfo(alarmUnit, new ProcessFlowPayload
		{
			Data = new Dictionary<string, object>
			{
				{ "IsAlarmTableCompleteDataKey", true },
				{ "IsDataAggregationDataKey", false },
				{
					"DataPoolEffectItem",
					new List<DataPoolEffectItem>()
				}
			}
		});
		_pubSubClient.Publish(new DataPipelineEvent(_pubSubClient.GetTableCompleteTopic(alarmTableID.ToString()), new List<DataMessage> { dataMessage }));
	}

	private AlarmStateCacheItem Cast(IDictionary<string, object> input)
	{
		return new AlarmStateCacheItem
		{
			AlarmPointID = TakePropertyValue<string>(input, AlarmTableConst.报警点ID),
			AlarmTime = TakePropertyValue<DateTime>(input, AlarmTableConst.报警时间),
			ResumTime = TakePropertyValue<DateTime?>(input, AlarmTableConst.恢复时间),
			TriggerState = ((TakePropertyValue<string>(input, AlarmTableConst.状态) == "未恢复") ? AlarmTriggerState.Active : AlarmTriggerState.Inactive),
			AlarmGroupName = TakePropertyValue<string>(input, AlarmTableConst.报警组),
			AlarmName = TakePropertyValue<string>(input, AlarmTableConst.报警名称),
			AlarmContent = TakePropertyValue<string>(input, AlarmTableConst.报警信息),
			AlarmLevel = TakePropertyValue<string>(input, AlarmTableConst.报警级别),
			AlarmRemark = TakePropertyValue<string>(input, AlarmTableConst.备注),
			LinkVariableValueMap = CastLinkVariableValueMap(TakePropertyValue<string>(input, AlarmTableConst.报警值)),
			AlarmTypeGroupColumns = CastAlarmTypeGroupColumns(input)
		};
	}

	private Dictionary<string, object> CastLinkVariableValueMap(string valueSetString)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (string.IsNullOrEmpty(valueSetString))
		{
			return dictionary;
		}
		string[] array = valueSetString.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('=');
			if (array2.Length == 2)
			{
				string key = array2[0];
				string value = array2[1];
				dictionary.Add(key, value);
			}
		}
		return dictionary;
	}

	private List<AlarmTypeGroupColumn> CastAlarmTypeGroupColumns(IDictionary<string, object> input)
	{
		return (from p in input.Where((KeyValuePair<string, object> kv) => kv.Value is string && !kv.Key.StartsWith('_')).Select((KeyValuePair<string, object> kv) =>
			{
				string text = (string)kv.Value;
				return new AlarmTypeGroupColumn
				{
					AlarmTypeGroupName = kv.Key,
					AlarmTypeNames = (from p in text.Split(";")
						where !string.IsNullOrEmpty(p)
						select p).ToList()
				};
			})
			orderby p.AlarmTypeGroupName
			select p).ToList();
	}

	private T? TakePropertyValue<T>(IDictionary<string, object> input, string key)
	{
		if (!input.Remove(key, out var value))
		{
			return default;
		}
		if (value is T)
		{
			return (T)value;
		}
		if (value == null)
		{
			return default;
		}
		if (value is IConvertible && typeof(T).IsAssignableFrom(typeof(IConvertible)))
		{
			return (T)Convert.ChangeType(value, typeof(T));
		}
		return default;
	}
}
