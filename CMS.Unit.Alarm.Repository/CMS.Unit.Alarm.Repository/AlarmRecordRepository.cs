using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using CMS.DataPersistence.Data;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Project.Abstractions;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.Abstractions.Repository;
using CMS.Unit.Alarm.Models;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using SYC.Threading;
using SqlKata;
using SqlKata.Compilers;
using SqlKata.Execution;

namespace CMS.Unit.Alarm.Repository;

public class AlarmRecordRepository : IAlarmRecordRepository, IQueueCacheable, IDisposable
{
	private readonly ILogger<AlarmRecordRepository> _logger;

	private readonly IDataRuntimeConfig _dataRuntimeConfig;

	private readonly IProjectAccessor _projectAccessor;

	private QueryFactory _alarmRealtimeTablel;

	private QueryFactory _alarmHistoryTable;

	private readonly BackgroundThreadHelper _flushThread;

	private readonly ConcurrentDictionary<string, AlarmRecordOperationRequest> _cacheDictionary = new ConcurrentDictionary<string, AlarmRecordOperationRequest>();

	private readonly int _maxBatchSize = 1000;

	private int _durationMinuteDecimals;

	private int _durationHourDecimals;

	private PubSubClient _pubSubClient;

	public int CurrentQueueLength => _cacheDictionary.Count;

	public AlarmRecordRepository(IDataRuntimeConfig dataRuntimeConfig, IProjectAccessor projectAccessor, IAlarmSaveFrequencyConfigRepository alarmSaveFrequencyConfigRepository, ILogger<AlarmRecordRepository> logger, PubSubClient pubSubClient)
	{
		_dataRuntimeConfig = dataRuntimeConfig ?? throw new ArgumentNullException("dataRuntimeConfig");
		_projectAccessor = projectAccessor ?? throw new ArgumentNullException("projectAccessor");
		_logger = logger ?? throw new ArgumentNullException("logger");
		_pubSubClient = pubSubClient;
		AlarmSaveFrequencyConfig result = alarmSaveFrequencyConfigRepository.GetConfigAsync().GetAwaiter().GetResult();
		int frequency = result.Frequency;
		_durationMinuteDecimals = result.DurationMinuteDecimals;
		_durationHourDecimals = result.DurationHourDecimals;
		_flushThread = new BackgroundThreadHelper(TimeSpan.FromMilliseconds((frequency > 1) ? (frequency * 1000) : 20), FlushThreadFunc);
		_flushThread.Start();
	}

	public void Init()
	{
		IDataSourceProvider? currentProvider = _dataRuntimeConfig.GetCurrentProvider();
		string text = _projectAccessor.GetProjectAsync().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
			.GetResult()
			.Info.Id.ToLower() + "_data";
		_logger.LogInformation("Init database=" + text);
		Compiler compiler = currentProvider.Get<Compiler, int>(0);
		DbConnection dbConnection = _dataRuntimeConfig.GetDbConnection(text);
		_alarmRealtimeTablel = new QueryFactory(dbConnection, compiler);
		DbConnection dbConnection2 = _dataRuntimeConfig.GetDbConnection(text);
		_alarmHistoryTable = new QueryFactory(dbConnection2, compiler);
	}

	public async Task<List<IDictionary<string, object>>> GetRealtimeRecordsAsync(List<string> alarmPointIDs = null)
	{
		Query query = _alarmRealtimeTablel.Query(AlarmTableConst.AlarmRealtimeTableID.ToString());
		if (alarmPointIDs == null)
		{
			query = _alarmRealtimeTablel.Query(AlarmTableConst.AlarmRealtimeTableID.ToString());
		}
		else
		{
			if (alarmPointIDs.Count == 0)
			{
				return new List<IDictionary<string, object>>();
			}
			query = ((alarmPointIDs.Count != 1) ? query.WhereIn(AlarmTableConst.报警点ID, alarmPointIDs) : query.Where(AlarmTableConst.报警点ID, alarmPointIDs.First()));
		}
		return Enumerable.Select((IEnumerable<object>)(await query.GetAsync()), (Func<object, IDictionary<string, object>>)((dynamic p) => new RouteValueDictionary(p))).ToList();
	}

	public void AddHistoryRecord(List<AlarmStateCacheItem> datas)
	{
		datas.ForEach((AlarmStateCacheItem p) =>
		{
			AlarmRecordOperationRequest value = new AlarmRecordOperationRequest
			{
				Data = p,
				Type = AlarmRecordOperationType.AddHistoryRecord
			};
			string dicKey = GetDicKey(p.AlarmPointID, AlarmRecordOperationType.AddHistoryRecord);
			_cacheDictionary[dicKey] = value;
		});
	}

	public void AddRealtimeRecord(List<AlarmStateCacheItem> datas)
	{
		datas.ForEach((AlarmStateCacheItem p) =>
		{
			AlarmRecordOperationRequest value = new AlarmRecordOperationRequest
			{
				Data = p,
				Type = AlarmRecordOperationType.AddRealtimeRecord
			};
			string dicKey = GetDicKey(p.AlarmPointID, AlarmRecordOperationType.AddRealtimeRecord);
			_cacheDictionary[dicKey] = value;
		});
	}

	public void DeleteRealtimeRecord(List<AlarmStateCacheItem> datas)
	{
		datas.ForEach((AlarmStateCacheItem p) =>
		{
			AlarmRecordOperationRequest value = new AlarmRecordOperationRequest
			{
				Data = p,
				Type = AlarmRecordOperationType.DeleteRealtimeRecord
			};
			string dicKey = GetDicKey(p.AlarmPointID, AlarmRecordOperationType.DeleteRealtimeRecord);
			string dicKey2 = GetDicKey(p.AlarmPointID, AlarmRecordOperationType.AddRealtimeRecord);
			if (!_cacheDictionary.TryRemove(dicKey2, out AlarmRecordOperationRequest _))
			{
				_cacheDictionary[dicKey] = value;
			}
		});
	}

	private Dictionary<string, object> Cast(AlarmStateCacheItem input)
	{
		TimeSpan? timeSpan = input.ResumTime - input.AlarmTime;
		Dictionary<string, object> result = new Dictionary<string, object>
		{
			{
				"记录时间",
				DateTime.Now
			},
			{
				AlarmTableConst.报警点ID,
				input.AlarmPointID
			},
			{
				AlarmTableConst.报警时间,
				input.AlarmTime
			},
			{
				AlarmTableConst.恢复时间,
				input.ResumTime
			},
			{
				AlarmTableConst.持续时间,
				timeSpan.HasValue ? ((int)Math.Round(timeSpan.Value.TotalSeconds, 0, MidpointRounding.AwayFromZero)) : 0
			},
			{
				AlarmTableConst.持续时间m,
				(!timeSpan.HasValue) ? 0.0 : Math.Round(timeSpan.Value.TotalMinutes, _durationMinuteDecimals, MidpointRounding.AwayFromZero)
			},
			{
				AlarmTableConst.持续时间h,
				(!timeSpan.HasValue) ? 0.0 : Math.Round(timeSpan.Value.TotalHours, _durationHourDecimals, MidpointRounding.AwayFromZero)
			},
			{
				AlarmTableConst.状态,
				(input.TriggerState == AlarmTriggerState.Active) ? "未恢复" : "已恢复"
			},
			{
				AlarmTableConst.报警组,
				input.AlarmGroupName
			},
			{
				AlarmTableConst.报警名称,
				input.AlarmName
			},
			{
				AlarmTableConst.报警信息,
				input.AlarmContent
			},
			{
				AlarmTableConst.报警级别,
				input.AlarmLevel
			},
			{
				AlarmTableConst.报警值,
				string.Join(',', input.LinkVariableValueMap.Select((KeyValuePair<string, object> kv) => $"{kv.Key}={kv.Value}"))
			},
			{
				AlarmTableConst.备注,
				input.AlarmRemark
			}
		};
		input.AlarmTypeGroupColumns.ForEach((AlarmTypeGroupColumn g) =>
		{
			result.Add(g.AlarmTypeGroupName, string.Join(";", g.AlarmTypeNames));
		});
		foreach (KeyValuePair<string, object> item in input.ProcessValueMap)
		{
			string text = item.Value?.ToString();
			if (text != null)
			{
				if (text.Length > 191)
				{
					string text2 = text;
					text = text.Substring(0, 191);
					_logger.LogWarning("Process Value {0}={1} is too long, truncated to 191 characters.", item.Key, text2);
				}
				result[item.Key] = text;
			}
		}
		return result;
	}

	private void Cast(List<AlarmStateCacheItem> inputs, out List<string> cols, out List<object[]> data)
	{
		List<Dictionary<string, object>> list = inputs.Select((AlarmStateCacheItem p) => Cast(p)).ToList();
		cols = CompleteBlankColumns(list);
		data = new List<object[]>();
		foreach (Dictionary<string, object> item in list)
		{
			object[] array = new object[cols.Count];
			for (int num = 0; num < cols.Count; num++)
			{
				string key = cols[num];
				array[num] = item[key];
			}
			data.Add(array);
		}
	}

	private List<string> CompleteBlankColumns(List<Dictionary<string, object>> input)
	{
		List<string> list = input.SelectMany((Dictionary<string, object> kv) => kv.Keys).Distinct().ToList();
		new List<Dictionary<string, object>>();
		foreach (Dictionary<string, object> item in input)
		{
			foreach (string item2 in list)
			{
				if (!item.ContainsKey(item2))
				{
					item[item2] = null;
				}
			}
		}
		return list;
	}

	public void Dispose()
	{
		_alarmHistoryTable?.Dispose();
		_alarmRealtimeTablel?.Dispose();
	}

	private void FlushThreadFunc()
	{
		Dictionary<string, AlarmRecordOperationRequest> dictionary = new Dictionary<string, AlarmRecordOperationRequest>();
		KeyValuePair<string, AlarmRecordOperationRequest>[] source = _cacheDictionary.ToArray();
		int num = 0;
		foreach (KeyValuePair<string, AlarmRecordOperationRequest> item in source.OrderBy((KeyValuePair<string, AlarmRecordOperationRequest> p) => p.Value.Time))
		{
			if (_cacheDictionary.TryRemove(item.Key, out AlarmRecordOperationRequest value))
			{
				dictionary.TryAdd(item.Key, value);
				if (num++ > _maxBatchSize)
				{
					break;
				}
			}
		}
		List<IGrouping<AlarmRecordOperationType, AlarmRecordOperationRequest>> source2 = (from p in dictionary.Values
			group p by p.Type).ToList();
		IGrouping<AlarmRecordOperationType, AlarmRecordOperationRequest> grouping = source2.FirstOrDefault((IGrouping<AlarmRecordOperationType, AlarmRecordOperationRequest> p) => p.Key == AlarmRecordOperationType.DeleteRealtimeRecord);
		if (grouping != null)
		{
			List<AlarmStateCacheItem> list = grouping.Select((AlarmRecordOperationRequest p) => p.Data).ToList();
			if (list.Count > 0)
			{
				DeleteRealtimeRecordInner(list);
			}
		}
		IGrouping<AlarmRecordOperationType, AlarmRecordOperationRequest> grouping2 = source2.FirstOrDefault((IGrouping<AlarmRecordOperationType, AlarmRecordOperationRequest> p) => p.Key == AlarmRecordOperationType.AddHistoryRecord);
		if (grouping2 != null)
		{
			List<AlarmStateCacheItem> list2 = grouping2.Select((AlarmRecordOperationRequest p) => p.Data).ToList();
			if (list2.Count > 0)
			{
				AddHistoryRecordInner(list2);
			}
		}
		IGrouping<AlarmRecordOperationType, AlarmRecordOperationRequest> grouping3 = source2.FirstOrDefault((IGrouping<AlarmRecordOperationType, AlarmRecordOperationRequest> p) => p.Key == AlarmRecordOperationType.AddRealtimeRecord);
		if (grouping3 != null)
		{
			List<AlarmStateCacheItem> list3 = grouping3.Select((AlarmRecordOperationRequest p) => p.Data).ToList();
			if (list3.Count > 0)
			{
				AddRealtimeRecordInner(list3);
			}
		}
	}

	private void AddHistoryRecordInner(List<AlarmStateCacheItem> datas)
	{
		Cast(datas, out List<string> cols, out List<object[]> data);
		_alarmHistoryTable.Query(AlarmTableConst.AlarmHistoryTableID.ToString()).Insert(cols, data);
		_pubSubClient.Publish(new DataPipelineEvent(_pubSubClient.GetTableChangedTopic(AlarmTableConst.AlarmHistoryTableID.ToString()), null));
	}

	private void AddRealtimeRecordInner(List<AlarmStateCacheItem> datas)
	{
		Cast(datas, out List<string> cols, out List<object[]> data);
		RemoveColumn(ref cols, ref data, AlarmTableConst.恢复时间);
		RemoveColumn(ref cols, ref data, AlarmTableConst.持续时间);
		RemoveColumn(ref cols, ref data, AlarmTableConst.持续时间m);
		RemoveColumn(ref cols, ref data, AlarmTableConst.持续时间h);
		_alarmRealtimeTablel.Query(AlarmTableConst.AlarmRealtimeTableID.ToString()).Insert(cols, data);
		_pubSubClient.Publish(new DataPipelineEvent(_pubSubClient.GetTableChangedTopic(AlarmTableConst.AlarmRealtimeTableID.ToString()), null));
	}

	private void RemoveColumn(ref List<string> cols, ref List<object[]> data, string columnName)
	{
		int index = cols.IndexOf(columnName);
		cols.RemoveAt(index);
		data = data.Select((object[] p) =>
		{
			List<object> list = p.ToList();
			list.RemoveAt(index);
			return list.ToArray();
		}).ToList();
	}

	private void DeleteRealtimeRecordInner(List<AlarmStateCacheItem> data)
	{
		List<string> list = data.Select((AlarmStateCacheItem p) => p.AlarmPointID).Distinct().ToList();
		if (list.Count == 1)
		{
			_alarmRealtimeTablel.Query(AlarmTableConst.AlarmRealtimeTableID.ToString()).Where(AlarmTableConst.报警点ID, list.First()).Delete();
		}
		else
		{
			_alarmRealtimeTablel.Query(AlarmTableConst.AlarmRealtimeTableID.ToString()).WhereIn(AlarmTableConst.报警点ID, list).Delete();
		}
		_pubSubClient.Publish(new DataPipelineEvent(_pubSubClient.GetTableChangedTopic(AlarmTableConst.AlarmRealtimeTableID.ToString()), null));
	}

	private string GetDicKey(string alarmPointID, AlarmRecordOperationType optType)
	{
		return $"{alarmPointID}_{optType}";
	}
}
