using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.DataPipline.DataSourceImpl;
using CMS.Framework.DataPipline.Models;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.TimeSeries;
using CMS.Unit.HistoricArchive.Models;
using CMS.Unit.HistoricArchive.Models.Enums;
using CMS.Unit.HistoricArchive.Repository.Abstractions;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.VariableTimingData;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.HistoricArchive.Services;

public sealed class HistoricArchiveBackgroundService : IDisposable
{
	private record PollingArchiveState(string Id, ReadOnlyMemory<Var> Vars, int Interval, TimeUnit Unit, bool NotArchiveNull, DateTime EffectiveDateTime, bool IsFill)
	{
		public bool Active { get; set; } = true;

		public DateTime? ExpectedDateTime { get; set; }
	}

	private record ListenArchiveState(string Id, Var Var, ListenArchiveStateDetail Detail);

	private record ListenArchiveStateDetail(bool EnableDeadZone, DeadZoneType DeadZoneType, decimal DeadZoneThreshold, bool EnableMinInterval, int MinIntervalValue, TimeUnit MinIntervalUnit, bool EnableMaxInterval, int MaxIntervalValue, TimeUnit MaxIntervalUnit);

	private record PollingStorageState(IEnumerable<Var> Vars, int RetentionValue, TimeUnit RetentionUnit, bool BackupBeforeClear, string? BackupPath);

	private record Var(long Id, string Name, string ColumnName);

	private readonly ConcurrentDictionary<string, Timer> _dicArchiveTimer;

	private readonly ConcurrentDictionary<string, ListenArchiveState> _dicArchiveListener;

	private readonly ConcurrentDictionary<string, Timer> _dicStorageTimer;

	private readonly ILogger<HistoricArchiveBackgroundService> _logger;

	private readonly IServiceScopeFactory _serviceScopeFactory;

	private readonly IVariableDataCache _variableDataCache;

	private readonly VariableTimingDataServiceBox _variableTimingDataServiceBox;

	public HistoricArchiveBackgroundService(ILogger<HistoricArchiveBackgroundService> logger, IServiceScopeFactory serviceScopeFactory, IVariableDataCache variableDataCache, VariableTimingDataServiceBox variableTimingDataServiceBox)
	{
		_dicArchiveTimer = new ConcurrentDictionary<string, Timer>();
		_dicArchiveListener = new ConcurrentDictionary<string, ListenArchiveState>();
		_dicStorageTimer = new ConcurrentDictionary<string, Timer>();
		_logger = logger;
		_serviceScopeFactory = serviceScopeFactory;
		_variableDataCache = variableDataCache;
		_variableTimingDataServiceBox = variableTimingDataServiceBox;
	}

	public async Task StartAsync()
	{
		using (IServiceScope scope = _serviceScopeFactory.CreateScope())
		{
			IVarArchiveMappingRepository requiredService = scope.ServiceProvider.GetRequiredService<IVarArchiveMappingRepository>();
			IHistoricGroupRepository historicGroupRepository = scope.ServiceProvider.GetRequiredService<IHistoricGroupRepository>();
			IVariableQueryService variableQueryService = scope.ServiceProvider.GetRequiredService<IVariableQueryService>();
			IEnumerable<VarArchiveMapping> allMappings = await requiredService.GetAllAsync();
			IEnumerable<HistoricGroup> allGroups = await historicGroupRepository.GetAllAsync();
			HashSet<int> allMappingIds = allMappings.Select((VarArchiveMapping o) => (int)o.VarId).ToHashSet();
			Dictionary<int, VarTag> allTags = (await variableQueryService.FindTagListAsync()).Where((VarTag x) => allMappingIds.Contains(x.Id)).ToDictionary((VarTag x) => x.Id, (VarTag x) => x);
			await _variableTimingDataServiceBox.InfluxTimeSeriesOperator.InitAsync(_variableTimingDataServiceBox.DengineIdentity);
			_variableTimingDataServiceBox.TimeSeriesOperator?.EnsureTableCreated(allMappings.Select((VarArchiveMapping o) => o.VarId.ToString()));
			Dictionary<Guid, List<VarArchiveMapping>> dictionary = (from o in allMappings
				where o.MapToHistoricGroup
				group o by o.HistoricGroupId).ToDictionary((IGrouping<Guid, VarArchiveMapping> k) => k.Key, (IGrouping<Guid, VarArchiveMapping> y) => y.ToList());
			IEnumerable<VarArchiveMapping> enumerable = allMappings.Where((VarArchiveMapping o) => !o.MapToHistoricGroup);
			List<VarTag> list = new List<VarTag>();
			foreach (KeyValuePair<Guid, List<VarArchiveMapping>> groupMapping in dictionary)
			{
				HistoricGroup historicGroup = allGroups.FirstOrDefault((HistoricGroup o) => o.Id == groupMapping.Key);
				if (historicGroup != null && historicGroup.ArchiveSetting != null && historicGroup.ArchiveSetting.EnableArchive && historicGroup.ArchiveSetting.EnableDeadZone)
				{
					int[] varIds = groupMapping.Value.Select((VarArchiveMapping o) => (int)o.VarId).ToArray();
					list.AddRange(allTags.Values.Where((VarTag o) => Enumerable.Contains(varIds, o.Id)));
				}
			}
			foreach (VarArchiveMapping item in enumerable)
			{
				if (allTags.TryGetValue((int)item.VarId, out var value) && item.ArchiveSetting != null && item.ArchiveSetting.EnableArchive && item.ArchiveSetting.EnableDeadZone)
				{
					list.Add(value);
				}
			}
			if (list.Any())
			{
				_variableTimingDataServiceBox.TimeSeriesOperator?.InitLastItems(list.ToDictionary((VarTag k) => k.Id.ToString(), (VarTag v) => GetValueColumn(v.DataType, (v.Type != VariableType.IO) ? ((double?)null) : v.ToInfo().GetConfig<IOVariableConfig>()?.Zoom)));
			}
			foreach (KeyValuePair<Guid, List<VarArchiveMapping>> groupMapping2 in dictionary)
			{
				HistoricGroup historicGroup2 = allGroups.FirstOrDefault((HistoricGroup o) => o.Id == groupMapping2.Key);
				if (historicGroup2 != null)
				{
					int[] varIds2 = groupMapping2.Value.Select((VarArchiveMapping o) => (int)o.VarId).ToArray();
					VarTag[] varTags = allTags.Values.Where((VarTag o) => Enumerable.Contains(varIds2, o.Id)).ToArray();
					Setup(groupMapping2.Key.ToString(), historicGroup2.ArchiveSetting, varTags);
					Setup(groupMapping2.Key.ToString(), historicGroup2.StorageSetting, varTags);
				}
			}
			foreach (VarArchiveMapping item2 in enumerable)
			{
				if (allTags.TryGetValue((int)item2.VarId, out var value2))
				{
					Setup(item2.Id.ToString(), item2.ArchiveSetting, new VarTag[1] { value2 });
				}
			}
		}
		_variableDataCache.TagChanged += ListenRecordCallBack;
	}

	public void Stop()
	{
		Dispose();
	}

	public bool Setup(string id, ArchiveSetting? archiveSetting, IEnumerable<VarTag>? varTags)
	{
		if (archiveSetting == null || varTags == null || !varTags.Any())
		{
			return false;
		}
		bool enableArchive = archiveSetting.EnableArchive;
		ArchiveType archiveType = archiveSetting.ArchiveType;
		if (enableArchive)
		{
			switch (archiveType)
			{
			case ArchiveType.定时记录:
				return SetupPollingRecord(id, varTags.Select((VarTag o) => new Var(o.Id, o.Name, GetValueColumn(o.DataType, (o.Type != VariableType.IO) ? ((double?)null) : o.ToInfo().GetConfig<IOVariableConfig>()?.Zoom))), archiveSetting.IntervalValue, archiveSetting.IntervalUnit, archiveSetting.NotArchiveNull, isFill: false);
			case ArchiveType.变化记录:
			{
				bool flag = true;
				ListenArchiveStateDetail detail = new ListenArchiveStateDetail(archiveSetting.EnableDeadZone, archiveSetting.DeadZoneType, decimal.Parse(archiveSetting.DeadZoneThreshold.ToString()), archiveSetting.EnableMinInterval, archiveSetting.MinIntervalValue, archiveSetting.MinIntervalUnit, archiveSetting.EnableMaxInterval, archiveSetting.MaxIntervalValue, archiveSetting.MaxIntervalUnit);
				foreach (VarTag varTag in varTags)
				{
					if (_dicArchiveListener.ContainsKey(varTag.Name))
					{
						_dicArchiveListener.TryRemove(varTag.Name, out ListenArchiveState _);
					}
					flag = flag && _dicArchiveListener.TryAdd(varTag.Name, new ListenArchiveState(id, new Var(varTag.Id, varTag.Name, GetValueColumn(varTag.DataType, (varTag.Type != VariableType.IO) ? ((double?)null) : varTag.ToInfo().GetConfig<IOVariableConfig>()?.Zoom)), detail));
				}
				if (archiveSetting.EnableMaxInterval)
				{
					flag = flag && SetupPollingRecord(id, varTags.Select((VarTag o) => new Var(o.Id, o.Name, GetValueColumn(o.DataType, (o.Type != VariableType.IO) ? ((double?)null) : o.ToInfo().GetConfig<IOVariableConfig>()?.Zoom))), 1, TimeUnit.秒, archiveSetting.NotArchiveNull, isFill: true);
				}
				return flag;
			}
			}
		}
		return false;
	}

	public bool Setup(string id, StorageSetting? storageSetting, IEnumerable<VarTag>? varTags)
	{
		if (storageSetting == null || varTags == null || !varTags.Any())
		{
			return false;
		}
		if (!storageSetting.EnableClear)
		{
			return false;
		}
		return SetupPollingStorage(id, varTags.Select((VarTag o) => new Var(o.Id, o.Name, GetValueColumn(o.DataType, (o.Type != VariableType.IO) ? ((double?)null) : o.ToInfo().GetConfig<IOVariableConfig>()?.Zoom))), storageSetting.RetentionValue, storageSetting.RetentionUnit, storageSetting.BackupBeforeClear, storageSetting.BackupPath);
	}

	public void Dispose()
	{
		foreach (string key in _dicArchiveTimer.Keys)
		{
			_dicArchiveTimer.TryRemove(key, out Timer value);
			value?.Dispose();
			value = null;
		}
		_variableDataCache.TagChanged -= ListenRecordCallBack;
		foreach (string key2 in _dicArchiveListener.Keys)
		{
			_dicArchiveListener.TryRemove(key2, out ListenArchiveState value2);
			value2 = null;
		}
		foreach (string key3 in _dicStorageTimer.Keys)
		{
			_dicStorageTimer.TryRemove(key3, out Timer value3);
			value3?.Dispose();
			value3 = null;
		}
	}

	private bool SetupPollingRecord(string id, IEnumerable<Var> vars, int interval, TimeUnit unit, bool notArchiveNull, bool isFill)
	{
		DateTime now = DateTime.Now;
		(TimeSpan, TimeSpan)? dueTimeAndPeriod = SIOTPollingDataSource.GetDueTimeAndPeriod(now, now, interval, unit);
		if (!dueTimeAndPeriod.HasValue)
		{
			return false;
		}
		TimeSpan dueTime = dueTimeAndPeriod.Value.Item1;
		TimeSpan period = dueTimeAndPeriod.Value.Item2;
		bool active = SIOTPollingDataSource.TimerTimeSpanAdjustment(ref dueTime, ref period);
		if (_dicArchiveTimer.ContainsKey(id))
		{
			_dicArchiveTimer.TryGetValue(id, out Timer value);
			value?.Dispose();
		}
		return _dicArchiveTimer.TryAdd(id, new Timer(PollingRecordCallBack, new PollingArchiveState(id, vars.ToArray(), interval, unit, notArchiveNull, now, isFill)
		{
			Active = active
		}, dueTime, period));
	}

	private bool SetupPollingStorage(string id, IEnumerable<Var> vars, int retentionValue, TimeUnit retentionUnit, bool backupBeforeClear, string? backupPath)
	{
		if (_dicStorageTimer.ContainsKey(id))
		{
			_dicStorageTimer.TryGetValue(id, out Timer value);
			value?.Dispose();
		}
		return _dicStorageTimer.TryAdd(id, new Timer(PollingStorageCallBack, new PollingStorageState(vars, retentionValue, retentionUnit, backupBeforeClear, backupPath), TimeSpan.FromDays(1.0), TimeSpan.FromDays(1.0)));
	}

	private void PollingRecordCallBack(object? state)
	{
		try
		{
			PollingArchiveState pollingArchiveState = (PollingArchiveState)state;
			if (pollingArchiveState == null)
			{
				return;
			}
			DateTime now = DateTime.Now;
			DateTime dateTime = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second);
			if (pollingArchiveState.Active)
			{
				ReadOnlyMemory<Var> readOnlyMemory = pollingArchiveState.Vars;
				if (readOnlyMemory.Length > 0)
				{
					List<VariableInsertItem> list = new List<VariableInsertItem>();
					int num = 0;
					while (true)
					{
						int num2 = num;
						readOnlyMemory = pollingArchiveState.Vars;
						if (num2 >= readOnlyMemory.Length)
						{
							break;
						}
						readOnlyMemory = pollingArchiveState.Vars;
						readOnlyMemory = readOnlyMemory.Slice(num, 1);
						Var var = readOnlyMemory.Span[0];
						object obj = null;
						int? dataQuality = null;
						if (pollingArchiveState.IsFill)
						{
							if (!_dicArchiveListener.TryGetValue(var.Name, out ListenArchiveState value))
							{
								goto IL_028d;
							}
							VariableInsertItem lastInsertItem = _variableTimingDataServiceBox.TimeSeriesOperator.GetLastInsertItem(var.Id.ToString());
							DateTime dateTime2;
							if (lastInsertItem == null)
							{
								_variableDataCache.Raws.TryGetValue(var.Name, out IVariableValue value2);
								if (value2 == null || !value2.UpdateTime.HasValue)
								{
									goto IL_028d;
								}
								dateTime2 = value2.UpdateTime.Value;
								obj = value2.Value;
								dataQuality = (int?)value2.DataQuality;
							}
							else
							{
								dateTime2 = lastInsertItem.Time;
								obj = lastInsertItem.Value;
								dataQuality = lastInsertItem.DataQuality;
							}
							TimeSpan timeSpan = dateTime - dateTime2;
							TimeSpan timeSpan2 = CalcTimeSpan(value.Detail.MaxIntervalValue, value.Detail.MaxIntervalUnit) ?? TimeSpan.MinValue;
							if (timeSpan < timeSpan2)
							{
								goto IL_028d;
							}
						}
						else
						{
							_variableDataCache.Raws.TryGetValue(var.Name, out IVariableValue value3);
							if (value3 == null)
							{
								goto IL_028d;
							}
							obj = value3.Value;
							dataQuality = (int)(value3.DataQuality ?? DataQuality.Other);
						}
						VariableInsertItem item = new VariableInsertItem
						{
							Time = dateTime,
							Variable = var.Id.ToString(),
							Value = obj,
							DataQuality = dataQuality,
							ColumnName = var.ColumnName
						};
						list.Add(item);
						goto IL_028d;
						IL_028d:
						num++;
					}
					_variableTimingDataServiceBox.TimeSeriesOperator?.Insert(list);
				}
			}
			UpdateArchiveTimer(pollingArchiveState, now);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex.ToString());
		}
	}

	private void UpdateArchiveTimer(PollingArchiveState archiveState, DateTime now)
	{
		if (!_dicArchiveTimer.TryGetValue(archiveState.Id, out Timer value))
		{
			return;
		}
		(TimeSpan, TimeSpan)? dueTimeAndPeriod = SIOTPollingDataSource.GetDueTimeAndPeriod(now, archiveState.EffectiveDateTime, archiveState.Interval, archiveState.Unit);
		if (!dueTimeAndPeriod.HasValue)
		{
			value?.Dispose();
			_dicArchiveTimer.TryRemove(archiveState.Id, out Timer _);
			value = null;
			return;
		}
		TimeSpan dueTime = dueTimeAndPeriod.Value.Item1;
		TimeSpan period = dueTimeAndPeriod.Value.Item2;
		archiveState.Active = SIOTPollingDataSource.TimerTimeSpanAdjustment(ref dueTime, ref period);
		if (archiveState.Unit == TimeUnit.秒)
		{
			TimeSpan ts = TimeSpan.Zero;
			if (archiveState.ExpectedDateTime.HasValue && archiveState.ExpectedDateTime.Value < now)
			{
				ts = archiveState.ExpectedDateTime.Value - now;
				if (dueTime.Add(ts) < TimeSpan.Zero)
				{
					ts = TimeSpan.Zero;
				}
			}
			if (dueTime != TimeSpan.Zero)
			{
				archiveState.ExpectedDateTime = now.Add(dueTime.Add(ts));
			}
			else
			{
				archiveState.ExpectedDateTime = null;
			}
			value?.Change(dueTime.Add(ts), period);
		}
		else
		{
			value?.Change(dueTime, period);
		}
	}

	private void PollingStorageCallBack(object? state)
	{
		try
		{
			PollingStorageState pollingStorageState = (PollingStorageState)state;
			if (pollingStorageState == null)
			{
				return;
			}
			using IServiceScope serviceScope = _serviceScopeFactory.CreateScope();
			HistoryDataService requiredService = serviceScope.ServiceProvider.GetRequiredService<HistoryDataService>();
			if (pollingStorageState.BackupBeforeClear && !string.IsNullOrWhiteSpace(pollingStorageState.BackupPath))
			{
				if (!Directory.Exists(pollingStorageState.BackupPath))
				{
					Directory.CreateDirectory(pollingStorageState.BackupPath);
				}
				using FileStream stream = File.OpenWrite(Path.Combine(pollingStorageState.BackupPath, "Archive_Backup-" + DateTime.Now.ToString("yyyyMMddHH") + ".csv"));
				using StreamWriter textWriter = new StreamWriter(stream, Encoding.GetEncoding("gb2312"));
				requiredService.BackupDataAsync(textWriter, pollingStorageState.Vars.Select((Var o) => o.Id.ToString())).GetAwaiter().GetResult();
			}
			requiredService.DeleteDataAsync(pollingStorageState.Vars.Select((Var o) => o.Id.ToString()), null, GetRetainDateTime(DateTime.Now, pollingStorageState.RetentionValue, pollingStorageState.RetentionUnit)).GetAwaiter().GetResult();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex.ToString());
		}
	}

	private void ListenRecordCallBack(object? sender, TagChangedEventArgs e)
	{
		try
		{
			if (!_dicArchiveListener.Any())
			{
				return;
			}
			DateTime now = DateTime.Now;
			List<VariableInsertItem> list = new List<VariableInsertItem>();
			foreach (TagValueChanged changed in e.Changeds)
			{
				if (!_dicArchiveListener.ContainsKey(changed.Name))
				{
					continue;
				}
				ListenArchiveState listenArchiveState = _dicArchiveListener[changed.Name];
				bool flag = !listenArchiveState.Detail.EnableDeadZone;
				bool flag2 = !listenArchiveState.Detail.EnableMinInterval;
				if (listenArchiveState.Detail.EnableDeadZone)
				{
					switch (listenArchiveState.Detail.DeadZoneType)
					{
					case DeadZoneType.绝对值:
					{
						VariableInsertItem lastInsertItem2 = _variableTimingDataServiceBox.TimeSeriesOperator.GetLastInsertItem(listenArchiveState.Var.Id.ToString());
						decimal result3;
						decimal result4;
						if (lastInsertItem2 == null)
						{
							flag = true;
						}
						else if (decimal.TryParse(changed.New?.Value?.ToString(), out result3) && decimal.TryParse(lastInsertItem2.Value?.ToString(), out result4))
						{
							if (Math.Abs(result3 - result4) > listenArchiveState.Detail.DeadZoneThreshold)
							{
								flag = true;
							}
						}
						else
						{
							flag = true;
						}
						break;
					}
					case DeadZoneType.百分比:
					{
						VariableInsertItem lastInsertItem = _variableTimingDataServiceBox.TimeSeriesOperator.GetLastInsertItem(listenArchiveState.Var.Id.ToString());
						decimal result;
						decimal result2;
						if (lastInsertItem == null)
						{
							flag = true;
						}
						else if (decimal.TryParse(changed.New?.Value?.ToString(), out result) && decimal.TryParse(lastInsertItem.Value?.ToString(), out result2))
						{
							if (Math.Abs(result - result2) > Math.Abs(result2) * listenArchiveState.Detail.DeadZoneThreshold / 100m)
							{
								flag = true;
							}
						}
						else
						{
							flag = true;
						}
						break;
					}
					}
				}
				if (listenArchiveState.Detail.EnableMinInterval)
				{
					VariableInsertItem lastInsertItem3 = _variableTimingDataServiceBox.TimeSeriesOperator.GetLastInsertItem(listenArchiveState.Var.Id.ToString());
					if (lastInsertItem3 == null)
					{
						flag2 = true;
					}
					else
					{
						TimeSpan timeSpan = now - lastInsertItem3.Time;
						TimeSpan timeSpan2 = CalcTimeSpan(listenArchiveState.Detail.MinIntervalValue, listenArchiveState.Detail.MinIntervalUnit) ?? TimeSpan.MaxValue;
						if (timeSpan > timeSpan2)
						{
							flag2 = true;
						}
					}
				}
				if (flag & flag2)
				{
					_ = changed?.New?.Tag?.DataType;
					VariableInsertItem variableInsertItem = new VariableInsertItem
					{
						Time = now,
						Variable = listenArchiveState.Var.Id.ToString(),
						Value = changed.New?.Value,
						DataQuality = (int)(changed.New?.DataQuality ?? DataQuality.Other)
					};
					double? zoom;
					if (changed?.New?.Tag == null || (object)changed == null || changed.New?.Tag.Type != VariableType.IO)
					{
						zoom = null;
					}
					else if ((object)changed == null)
					{
						zoom = null;
					}
					else
					{
						IVariableValue? variableValue = changed.New;
						zoom = ((variableValue == null) ? ((double?)null) : variableValue.Tag.GetConfig<IOVariableConfig>()?.Zoom);
					}
					variableInsertItem.Zoom = zoom;
					variableInsertItem.ColumnName = listenArchiveState.Var.ColumnName;
					VariableInsertItem item = variableInsertItem;
					list.Add(item);
				}
			}
			_variableTimingDataServiceBox.TimeSeriesOperator?.Insert(list);
			list = null;
		}
		catch (Exception ex)
		{
			_logger.LogError(ex.ToString());
		}
	}

	private string GetValueColumn(VariableDataType type, double? zoom)
	{
		if (!VariableDataType.FloatTypes.HasFlag(type) && zoom.HasValue && zoom.ToString().Contains('0'))
		{
			return "fval";
		}
		if (VariableDataType.SaveAsLongTypes.HasFlag(type))
		{
			return "lval";
		}
		if (VariableDataType.UInt64.HasFlag(type))
		{
			return "uval";
		}
		if (VariableDataType.FloatTypes.HasFlag(type))
		{
			return "fval";
		}
		if (VariableDataType.DateTimeTypes.HasFlag(type))
		{
			return "tval";
		}
		if (VariableDataType.StringTypes.HasFlag(type))
		{
			return "sval";
		}
		throw new NotSupportedException(type.ToString());
	}

	private TimeSpan? CalcTimeSpan(int interval, TimeUnit timeUnit)
	{
		return timeUnit switch
		{
			TimeUnit.秒 => (TimeSpan?)TimeSpan.FromSeconds(interval), 
			TimeUnit.分 => TimeSpan.FromMinutes(interval), 
			TimeUnit.时 => TimeSpan.FromHours(interval), 
			_ => null, 
		};
	}

	private DateTime GetRetainDateTime(DateTime dateTime, int retentionValue, TimeUnit retentionUnit)
	{
		if (retentionValue <= 0)
		{
			return dateTime;
		}
		return retentionUnit switch
		{
			TimeUnit.秒 => dateTime.AddSeconds(-retentionValue), 
			TimeUnit.分 => dateTime.AddMinutes(-retentionValue), 
			TimeUnit.时 => dateTime.AddHours(-retentionValue), 
			TimeUnit.日 => dateTime.AddDays(-retentionValue), 
			TimeUnit.月 => dateTime.AddMonths(-retentionValue), 
			TimeUnit.年 => dateTime.AddYears(-retentionValue), 
			_ => dateTime, 
		};
	}
}
