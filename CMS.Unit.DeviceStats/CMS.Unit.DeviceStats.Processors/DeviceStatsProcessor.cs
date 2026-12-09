using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMS.Extensions.Variable;
using CMS.Framework.DataPipline;
using CMS.Framework.Exceptions;
using CMS.Unit.Base.Core;
using CMS.Unit.Base.Core.Models;
using CMS.Unit.DeviceStats.Abstractions.Services;
using CMS.Unit.DeviceStats.Models.Dtos;
using CMS.Unit.DeviceStats.Models.Dtos.Data;
using CMS.Unit.DeviceStats.Models.Enums;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.DeviceStats.Processors;

public class DeviceStatsProcessor : IDeviceStatsProcessor
{
	private readonly IServiceScopeFactory _serviceScopeFactory;

	private readonly VariableService _variableService;

	private readonly IVariableDataCache _variableDataCache;

	private readonly ILogger<DeviceStatsProcessor> _logger;

	private readonly IExpressionExecutor _expressionExecutor;

	private readonly IStateReasonCache _stateReasonCache;

	private const double MaxMinuteDuration = 1.5;

	private static DeviceStatsSettingDto _setting = null;

	private static List<DeviceStateDto> _states = null;

	private static DeviceStateDto _runningState = null;

	private static List<DeviceStatsInfoDto> _statsInfos = null;

	private static List<DeviceTypeDto> _deviceTypes = null;

	private static List<StateTypeDto> _stateTypes = null;

	private static List<Shift> _shifts = null;

	private static ShiftOrDatePlan _shiftPlan = null;

	private static ShiftOrDatePlan _datePlan = null;

	private static string _statsRange = "1";

	private static readonly IDictionary<Guid, StateItem> StateItems = new ConcurrentDictionary<Guid, StateItem>();

	private static readonly IDictionary<Guid, StatsItem> OeeItems = new ConcurrentDictionary<Guid, StatsItem>();

	private static readonly IDictionary<Guid, RealtimeStatsItem> RealtimeItems = new ConcurrentDictionary<Guid, RealtimeStatsItem>();

	private static readonly IDictionary<Guid, IDictionary<string, object?>> OeeAggCache = new ConcurrentDictionary<Guid, IDictionary<string, object>>();

	private static readonly IDictionary<string, StateExpression> StateExpressions = new Dictionary<string, StateExpression>();

	private static readonly List<string> PeriodColumns = new List<string>();

	private static readonly List<string> OeeColumns = new List<string>();

	private static string? _currentShift;

	private static DateTime? _currentShiftDate;

	private static readonly ConcurrentDictionary<Guid, SemaphoreSlim> IdLocks = new ConcurrentDictionary<Guid, SemaphoreSlim>();

	private static readonly SemaphoreSlim ShiftSemaphore = new SemaphoreSlim(1, 1);

	public DeviceStatsProcessor(VariableService variableService, ILogger<DeviceStatsProcessor> logger, IServiceScopeFactory serviceScopeFactory, IVariableDataCache variableDataCache, IExpressionExecutor expressionExecutor, IStateReasonCache stateReasonCache)
	{
		_variableService = variableService;
		_logger = logger;
		_serviceScopeFactory = serviceScopeFactory;
		_variableDataCache = variableDataCache;
		_expressionExecutor = expressionExecutor;
		_stateReasonCache = stateReasonCache;
	}

	public async Task InitializeAsync()
	{
		using IServiceScope scope = _serviceScopeFactory.CreateScope();
		await scope.ServiceProvider.GetRequiredService<IDataService>().UpdatePeriodBaseIsCurrentStateAsync();
		_setting = await scope.ServiceProvider.GetRequiredService<IDeviceStatsSettingService>().GetSettingAsync();
		_states = (await scope.ServiceProvider.GetRequiredService<IDeviceStateService>().GetAllAsync()).ToList();
		_deviceTypes = (await scope.ServiceProvider.GetRequiredService<IDeviceTypeService>().GetAllAsync()).ToList();
		_statsInfos = (await scope.ServiceProvider.GetRequiredService<IDeviceStatsInfoService>().GetAllAsync()).ToList();
		_shifts = (await scope.ServiceProvider.GetRequiredService<IShiftRepository>().GetAllAsync()).ToList();
		_stateTypes = (await scope.ServiceProvider.GetRequiredService<IStateTypeService>().GetAllAsync()).ToList();
		_runningState = GetRunningState();
		_statsRange = ((ObjectConverter.ToString(await _expressionExecutor.ExecuteAsync(_setting.RealTimeRange)) == "0") ? "0" : "1");
		InitializeColumns();
		await InitializeItemsAsync(scope);
		InitializeShiftPlan(_currentShiftDate);
		await WriteVariableAsync(DateTime.Now);
	}

	public async Task ProcessByStopAsync()
	{
		if (_statsInfos.Count == 0)
		{
			return;
		}
		using IServiceScope scope = _serviceScopeFactory.CreateScope();
		DateTime now = DateTime.Now;
		if (_setting.State)
		{
			foreach (StateItem stateItem in StateItems.Values)
			{
				await UpdatePeriodBaseAsync(stateItem, now, scope, isCurrentState: false);
				UpdatePeriodShiftAsync(stateItem, now, scope);
				stateItem.LastSaveTime = now;
			}
		}
		await UpdateRealtimeOeeStats(now);
	}

	public async Task ProcessByMinuteAsync()
	{
		using IServiceScope scope = _serviceScopeFactory.CreateScope();
		DateTime now = DateTime.Now;
		if (now.Hour == 0 && now.Minute == 0 && now.Second == 0 && string.IsNullOrWhiteSpace(_currentShift))
		{
			InitializeShiftPlan(now);
		}
		if (_setting.State)
		{
			foreach (StateItem stateItem in StateItems.Values)
			{
				bool flag = await UpdatePeriodBaseAsync(stateItem, now, scope);
				UpdatePeriodShiftAsync(stateItem, now, scope);
				stateItem.LastSaveTime = now;
				if (flag)
				{
					RealtimeStatsItem realtimeStatsItem = RealtimeItems[stateItem.DeviceId];
					double totalMinutes = (stateItem.LastSaveTime - stateItem.StateTime).TotalMinutes;
					realtimeStatsItem.StatePeriods[stateItem.State] += (decimal)totalMinutes;
					realtimeStatsItem.CurrentStartTime = now;
					stateItem.StateTime = now;
				}
			}
		}
		await UpdateRealtimeOeeStats(now);
		await WriteVariableAsync(now);
	}

	public async Task ProcessByRunningStateAsync(Guid id)
	{
		SemaphoreSlim semaphore = IdLocks.GetOrAdd(id, (Guid _) => new SemaphoreSlim(1, 1));
		await semaphore.WaitAsync();
		try
		{
			await RunningStateChanging(id);
		}
		finally
		{
			semaphore.Release();
		}
	}

	public async Task ProcessByShiftAsync()
	{
		await ShiftSemaphore.WaitAsync();
		try
		{
			await ShiftChanging();
		}
		finally
		{
			ShiftSemaphore.Release();
		}
	}

	public async Task ProcessByClearAsync()
	{
		using (_serviceScopeFactory.CreateScope())
		{
			DateTime now = DateTime.Now;
			await UpdateRealtimeOeeStats(now);
			foreach (RealtimeStatsItem value in RealtimeItems.Values)
			{
				value.OutputValue = 0m;
				value.DefectValue = 0m;
			}
			await WriteVariableAsync(now, writeState: false);
		}
	}

	public async Task ProcessByRangeAsync(string rangeFlag)
	{
		if (rangeFlag != "0")
		{
			rangeFlag = "1";
		}
		if (_statsRange == rangeFlag)
		{
			return;
		}
		using IServiceScope scope = _serviceScopeFactory.CreateScope();
		_statsRange = rangeFlag;
		DateTime now = DateTime.Now;
		foreach (RealtimeStatsItem value in RealtimeItems.Values)
		{
			StateItem stateItem = StateItems[value.DeviceId];
			await ResetByHistory(stateItem.DeviceName, value, now, scope);
		}
		await WriteVariableAsync(now);
	}

	private async Task InitializeItemsAsync(IServiceScope scope)
	{
		StateItems.Clear();
		OeeItems.Clear();
		RealtimeItems.Clear();
		StateExpressions.Clear();
		foreach (DeviceStatsInfoDto statsInfo2 in _statsInfos)
		{
			string runningStateExpression = GetRunningStateExpression(statsInfo2);
			if (string.IsNullOrWhiteSpace(runningStateExpression))
			{
				_logger.LogWarning("设备{DeviceName}的运行状态表达式为空，将不统计此设备。", statsInfo2.Name);
				continue;
			}
			if (_setting.StateVariableType == StateVariableType.Boolean)
			{
				foreach (DeviceStateDto state in _states)
				{
					if (statsInfo2.States.TryGetValue(state.StateName, out string value) && !string.IsNullOrWhiteSpace(value))
					{
						StateExpression value2 = new StateExpression
						{
							DeviceId = statsInfo2.Id.Value,
							State = state.StateName,
							Expression = value,
							Variables = _expressionExecutor.DetectVariables(value)
						};
						StateExpressions[statsInfo2.Id.Value.ToString() + state.StateName] = value2;
					}
				}
			}
			else
			{
				StateExpression value3 = new StateExpression
				{
					DeviceId = statsInfo2.Id.Value,
					Expression = runningStateExpression,
					Variables = _expressionExecutor.DetectVariables(runningStateExpression)
				};
				StateExpressions[statsInfo2.Id.Value.ToString()] = value3;
			}
			StateItems[statsInfo2.Id.Value] = new StateItem
			{
				DeviceId = statsInfo2.Id.Value,
				DeviceName = statsInfo2.Name
			};
			RealtimeItems[statsInfo2.Id.Value] = new RealtimeStatsItem
			{
				DeviceId = statsInfo2.Id.Value
			};
			if (_setting.Oee)
			{
				OeeItems[statsInfo2.Id.Value] = new StatsItem
				{
					DeviceId = statsInfo2.Id.Value
				};
			}
		}
		_currentShift = ObjectConverter.ToString(await _expressionExecutor.ExecuteAsync("System_Shift"));
		_currentShiftDate = NormalizeShiftDate(ObjectConverter.ToDateTime(await _expressionExecutor.ExecuteAsync("System_ShiftDate")));
		List<List<object?>> periodList = new List<List<object>>();
		DateTime now = DateTime.Now;
		foreach (StateItem item in StateItems.Values)
		{
			DeviceStatsInfoDto statsInfo = GetStatsInfo(item.DeviceId);
			StateItem stateItem = item;
			stateItem.State = await ComputeState(statsInfo);
			item.StateTime = now;
			item.LastSaveTime = now;
			List<object> list = await CreatePeriodData(item, statsInfo);
			periodList.Add(list);
			await CreateStateReasonIfNotExists(list, scope);
			RealtimeStatsItem realtimeItem = RealtimeItems[item.DeviceId];
			await ResetByHistory(item.DeviceName, realtimeItem, now, scope);
			object outputObject = await _expressionExecutor.ExecuteAsync(statsInfo.Output ?? string.Empty);
			object value4 = await _expressionExecutor.ExecuteAsync(statsInfo.Defect ?? string.Empty);
			realtimeItem.OutputValue = ObjectConverter.ToDecimal(outputObject, 0m);
			realtimeItem.DefectValue = ObjectConverter.ToDecimal(value4, 0m);
			if (_setting.Oee)
			{
				StatsItem item2 = OeeItems[item.DeviceId];
				ResetStatsItem(item2, now);
			}
		}
		if (_setting.State)
		{
			await scope.ServiceProvider.GetRequiredService<IDataService>().InsertPeriodBaseAsync(PeriodColumns, periodList);
		}
	}

	private void InitializeShiftPlan(DateTime? now = null)
	{
		DateTime dateStart = GetDateStart(now);
		if (string.IsNullOrWhiteSpace(_currentShift))
		{
			_shiftPlan = new ShiftOrDatePlan
			{
				StartTime = dateStart,
				FullPlanMinutes = 1440,
				TimeRate = 1m
			};
			_datePlan = _shiftPlan;
			return;
		}
		Shift shift = _shifts.First((Shift s) => s.Name == _currentShift);
		int num = ShiftOrDatePlan.ShiftMinutes(shift.StartTime, shift.EndTime);
		DateTime shiftTime = ShiftOrDatePlan.GetShiftTime(dateStart, shift.StartTime);
		int num2 = 0;
		foreach (Shift shift2 in _shifts)
		{
			num2 += ShiftOrDatePlan.ShiftMinutes(shift2.StartTime, shift2.EndTime);
		}
		decimal timeRate = (decimal)num / (decimal)num2;
		_shiftPlan = new ShiftOrDatePlan
		{
			StartTime = shiftTime,
			FullPlanMinutes = num,
			TimeRate = timeRate
		};
		string startTime = _shifts.First().StartTime;
		DateTime shiftTime2 = ShiftOrDatePlan.GetShiftTime(dateStart, startTime);
		_datePlan = new ShiftOrDatePlan
		{
			StartTime = shiftTime2,
			FullPlanMinutes = num2,
			TimeRate = 1m
		};
	}

	private void InitializeColumns()
	{
		PeriodColumns.Clear();
		OeeColumns.Clear();
		PeriodColumns.Add("记录时间");
		PeriodColumns.Add("设备名称");
		OeeColumns.Add("记录时间");
		OeeColumns.Add("设备名称");
		foreach (DeviceTypeDto deviceType in _deviceTypes)
		{
			PeriodColumns.Add(deviceType.Name);
			OeeColumns.Add(deviceType.Name);
		}
		PeriodColumns.Add("开始时间");
		PeriodColumns.Add("结束时间");
		PeriodColumns.Add("累计时长(min)");
		PeriodColumns.Add("设备状态");
		PeriodColumns.Add("状态类别");
		PeriodColumns.Add("状态原因");
		PeriodColumns.Add("班次");
		PeriodColumns.Add("班次日期");
		PeriodColumns.Add("是否当前状态");
		OeeColumns.Add("统计时间");
		OeeColumns.Add("产量");
		OeeColumns.Add("良品数");
		OeeColumns.Add("不良数");
		OeeColumns.Add("实际运行时间(min)");
		OeeColumns.Add("班次");
		OeeColumns.Add("班次日期");
	}

	private List<object?> CreateBaseData(DeviceStatsInfoDto info, DateTime? now = null)
	{
		List<object> list = new List<object>
		{
			now ?? DateTime.Now,
			info.Name
		};
		foreach (DeviceTypeDto deviceType in _deviceTypes)
		{
			info.TypeItems.TryGetValue(deviceType.Name, out string value);
			list.Add(value);
		}
		return list;
	}

	private async Task<List<object?>> CreatePeriodData(StateItem stateItem, DeviceStatsInfoDto info, bool isCurrentState = true, DateTime? endTime = null, double period = 0.0, string? shift = null, DateTime? shiftDate = null)
	{
		(string, string) tuple = await GetStateReason(stateItem.State, info);
		List<object?> list = CreateBaseData(info);
		list.Add(stateItem.StateTime);
		list.Add(endTime ?? stateItem.LastSaveTime);
		list.Add(period);
		list.Add(stateItem.State);
		list.Add(tuple.Item1);
		list.Add(tuple.Item2);
		list.Add(shift ?? _currentShift);
		list.Add(shiftDate ?? _currentShiftDate);
		list.Add(isCurrentState ? "是" : "否");
		return list;
	}

	private IReadOnlyDictionary<string, IVariableValue?> ReadVariablesAsync(HashSet<string> variables)
	{
		Dictionary<string, IVariableValue> dictionary = new Dictionary<string, IVariableValue>();
		if (variables.Count == 0)
		{
			return dictionary;
		}
		foreach (string variable in variables)
		{
			dictionary[variable] = _variableDataCache.GetEntity(variable);
		}
		return dictionary;
	}

	private void ResetStatsItem(StatsItem item, DateTime? now = null)
	{
		item.CurrentStartTime = now ?? DateTime.Now;
		item.StatePeriods.Clear();
		item.StatePeriods[string.Empty] = 0m;
		foreach (DeviceStateDto state in _states)
		{
			item.StatePeriods[state.StateName] = 0m;
		}
	}

	private async Task ResetByHistory(string deviceName, RealtimeStatsItem realtimeItem, DateTime now, IServiceScope scope)
	{
		IDataService dataService = scope.ServiceProvider.GetRequiredService<IDataService>();
		IDictionary<string, decimal> periods;
		IDictionary<string, object> dictionary;
		if (_statsRange == "0")
		{
			periods = await dataService.GetPeriodAsync(deviceName, _currentShift, _currentShiftDate);
			dictionary = await dataService.GetShiftOeeAsync(deviceName, _currentShift, _currentShiftDate);
			OeeAggCache[realtimeItem.DeviceId] = dictionary ?? new Dictionary<string, object>();
		}
		else
		{
			periods = await dataService.GetPeriodAsync(deviceName, _currentShiftDate);
			dictionary = await dataService.GetDateOeeAsync(deviceName, _currentShiftDate);
			OeeAggCache[realtimeItem.DeviceId] = dictionary ?? new Dictionary<string, object>();
		}
		ResetStatsItem(realtimeItem, realtimeItem.LastSaveTime ?? now);
		foreach (KeyValuePair<string, decimal> item in periods)
		{
			realtimeItem.StatePeriods[item.Key] = item.Value;
		}
		if (dictionary == null)
		{
			realtimeItem.Output = 0m;
			realtimeItem.Defect = 0m;
		}
		else
		{
			realtimeItem.Output = Convert.ToDecimal(dictionary["产量"]);
			realtimeItem.Defect = Convert.ToDecimal(dictionary["不良数"]);
		}
	}

	private DeviceStateDto GetRunningState()
	{
		return _states.FirstOrDefault((DeviceStateDto s) => s.SystemName == "运行") ?? throw new CMSArgumentException("未找到设备状态中的运行状态定义");
	}

	private string? GetRunningStateExpression(DeviceStatsInfoDto info)
	{
		IDictionary<string, string> states = info.States;
		if (_setting.StateVariableType == StateVariableType.Boolean)
		{
			if (states.TryGetValue(_runningState.StateName, out var value))
			{
				return value;
			}
			return null;
		}
		if (states.TryGetValue("key", out var value2))
		{
			return value2;
		}
		return null;
	}

	private async Task<string> ComputeState(DeviceStatsInfoDto info)
	{
		if (_setting.StateVariableType == StateVariableType.Integer)
		{
			StateExpression stateExpression = StateExpressions[info.Id.Value.ToString()];
			string text = (await _expressionExecutor.ExecuteAsync(stateExpression.Expression))?.ToString();
			foreach (DeviceStateDto state in _states)
			{
				if (state.Value == text)
				{
					return state.StateName;
				}
			}
			return string.Empty;
		}
		List<StateExpression> deviceStateExpressions = new List<StateExpression>();
		foreach (DeviceStateDto state2 in _states)
		{
			StateExpression stateExpression2 = StateExpressions[info.Id.Value.ToString() + state2.StateName];
			if (ObjectConverter.ToBool(await _expressionExecutor.ExecuteAsync(stateExpression2.Expression)))
			{
				deviceStateExpressions.Add(stateExpression2);
			}
		}
		if (deviceStateExpressions.Count == 0)
		{
			return string.Empty;
		}
		if (deviceStateExpressions.Count == 1)
		{
			return deviceStateExpressions[0].State;
		}
		string result = string.Empty;
		DateTime dateTime = DateTime.MinValue;
		HashSet<string> variables = deviceStateExpressions.SelectMany((StateExpression d) => d.Variables).ToHashSet();
		IReadOnlyDictionary<string, IVariableValue> readOnlyDictionary = ReadVariablesAsync(variables);
		foreach (StateExpression item in deviceStateExpressions)
		{
			string[] variables2 = item.Variables;
			foreach (string key in variables2)
			{
				if (readOnlyDictionary.TryGetValue(key, out var value) && value != null && value.UpdateTime.HasValue && value.UpdateTime.Value > dateTime)
				{
					result = item.State;
					dateTime = value.UpdateTime.Value;
				}
			}
		}
		return result;
	}

	private decimal ComputeActualRunningPeriod(StatsItem statsItem, StateItem stateItem, DateTime now)
	{
		decimal num = ComputeActualStatePeriod(_runningState.StateName, statsItem, stateItem, now);
		if ((double)num > 1.5)
		{
			num = statsItem.StatePeriods[_runningState.StateName];
		}
		return num;
	}

	private decimal ComputeActualStatePeriod(string state, StatsItem statsItem, StateItem stateItem, DateTime now)
	{
		if (state == stateItem.State)
		{
			return statsItem.GetActualStatePeriod(state, now);
		}
		return statsItem.GetActualStatePeriod(state);
	}

	private DeviceStatsInfoDto GetStatsInfo(Guid id)
	{
		return _statsInfos.First((DeviceStatsInfoDto a) => a.Id == id);
	}

	private async Task<bool> UpdatePeriodBaseAsync(StateItem stateItem, DateTime now, IServiceScope scope, bool isCurrentState = true)
	{
		IDataService dataService = scope.ServiceProvider.GetRequiredService<IDataService>();
		DeviceStatsInfoDto statsInfo = GetStatsInfo(stateItem.DeviceId);
		if (ComputePeriod(stateItem, now, out var period, out var endTime))
		{
			Dictionary<string, object> data = new Dictionary<string, object> { { "是否当前状态", "否" } };
			await dataService.UpdatePeriodBaseAsync(data, stateItem.DeviceName, stateItem.State, stateItem.StateTime);
			_logger.LogWarning("与上次更新时间超过1.5分钟，将新建状态时长记录，开始时间为：{StartTime}", stateItem.StateTime);
			List<object> item = await CreatePeriodData(stateItem, statsInfo);
			List<List<object>> dataList = new List<List<object>> { item };
			await dataService.InsertPeriodBaseAsync(PeriodColumns, dataList);
			return true;
		}
		Dictionary<string, object> data2 = new Dictionary<string, object>
		{
			{ "结束时间", endTime },
			{ "累计时长(min)", period },
			{
				"是否当前状态",
				isCurrentState ? "是" : "否"
			}
		};
		if (await dataService.UpdatePeriodBaseAsync(data2, stateItem.DeviceName, stateItem.State, stateItem.StateTime) == 0)
		{
			_logger.LogWarning("更新当前状态时长基础数据失败，调整为新建，开始时间为：{StartTime}", stateItem.StateTime);
			List<object> item2 = await CreatePeriodData(stateItem, statsInfo, isCurrentState: true, endTime, period);
			List<List<object>> dataList2 = new List<List<object>> { item2 };
			await dataService.InsertPeriodBaseAsync(PeriodColumns, dataList2);
		}
		return false;
	}

	private void UpdatePeriodShiftAsync(StateItem stateItem, DateTime now, IServiceScope scope)
	{
		GroupIdentity groupIdentity = new GroupIdentity
		{
			Shift = _currentShift,
			ShiftDate = _currentShiftDate,
			DeviceName = stateItem.DeviceName,
			State = stateItem.State
		};
		scope.ServiceProvider.GetRequiredService<IDataService>().UpdatePeriodAggAsync(groupIdentity, now, _deviceTypes);
	}

	private async Task UpdateRealtimeOeeStats(DateTime now, bool resetRealtime = false, bool fromShiftChange = false)
	{
		List<List<object?>> oeeList = new List<List<object>>();
		List<(GroupIdentity Group, Planning Plan)> oeeAggList = new List<(GroupIdentity, Planning)>();
		foreach (RealtimeStatsItem realtimeItem in RealtimeItems.Values)
		{
			DeviceStatsInfoDto statsInfo = GetStatsInfo(realtimeItem.DeviceId);
			decimal? currentOutputValue = ObjectConverter.ToDecimal(await _expressionExecutor.ExecuteAsync(statsInfo.Output ?? string.Empty));
			decimal? num = ObjectConverter.ToDecimal(await _expressionExecutor.ExecuteAsync(statsInfo.Defect ?? string.Empty));
			decimal? num2 = ((!currentOutputValue.HasValue) ? new decimal?(0m) : (currentOutputValue - realtimeItem.OutputValue));
			num2 = ((num2 < (decimal?)0m) ? new decimal?(0m) : num2);
			decimal? num3 = ((!num.HasValue) ? new decimal?(0m) : (num - realtimeItem.DefectValue));
			num3 = ((num3 < (decimal?)0m) ? new decimal?(0m) : num3);
			if (currentOutputValue.HasValue)
			{
				realtimeItem.OutputValue = currentOutputValue;
			}
			if (num.HasValue)
			{
				realtimeItem.DefectValue = num;
			}
			realtimeItem.Output += num2;
			realtimeItem.Defect += num3;
			realtimeItem.LastSaveTime = now;
			if (_setting.Oee)
			{
				StatsItem oeeItem = OeeItems[realtimeItem.DeviceId];
				List<object> list = CreateBaseData(statsInfo);
				list.Add(now);
				list.Add(num2);
				list.Add((num2 - num3 < (decimal?)0m) ? new decimal?(0m) : (num2 - num3));
				list.Add((num3 > num2) ? num2 : num3);
				StateItem stateItem = StateItems[realtimeItem.DeviceId];
				list.Add(ComputeActualRunningPeriod(oeeItem, stateItem, now));
				list.Add(_currentShift);
				list.Add(_currentShiftDate);
				oeeList.Add(list);
				GroupIdentity groupIdentity = new GroupIdentity
				{
					DeviceId = stateItem.DeviceId,
					Shift = _currentShift,
					ShiftDate = _currentShiftDate,
					DeviceName = statsInfo.Name,
					State = stateItem.State
				};
				object poObject = await _expressionExecutor.ExecuteAsync(statsInfo.PlanOutput ?? string.Empty);
				object value = await _expressionExecutor.ExecuteAsync(statsInfo.CycleTime ?? string.Empty);
				Planning item = new Planning
				{
					PlanOutput = ObjectConverter.ToDecimal(poObject, 0m).Value,
					CycleTime = ObjectConverter.ToDecimal(value, 0m).Value
				};
				oeeAggList.Add((groupIdentity, item));
				ResetStatsItem(oeeItem, now);
			}
			if (resetRealtime)
			{
				ResetStatsItem(realtimeItem, now);
				realtimeItem.Output = 0m;
				realtimeItem.Defect = 0m;
			}
		}
		if (!_setting.Oee)
		{
			return;
		}
		IDataService dataService = _serviceScopeFactory.CreateScope().ServiceProvider.GetRequiredService<IDataService>();
		if (!fromShiftChange)
		{
			await dataService.InsertOeeBaseAsync(OeeColumns, oeeList);
		}
		else
		{
			List<List<object>> list2 = new List<List<object>>();
			int index = OeeColumns.IndexOf("产量");
			foreach (List<object> item3 in oeeList)
			{
				decimal? num4 = item3[index] as decimal?;
				if (num4.HasValue && num4.Value > 0m)
				{
					list2.Add(item3);
				}
			}
			if (list2.Count > 0)
			{
				await dataService.InsertOeeBaseAsync(OeeColumns, list2);
			}
		}
		foreach (var item4 in oeeAggList)
		{
			GroupIdentity groupIdentity = item4.Group;
			Planning item2 = item4.Plan;
			Planning datePlanning = new Planning
			{
				CycleTime = item2.CycleTime,
				PlanOutput = item2.PlanOutput,
				ShiftPlan = _datePlan
			};
			item2.ShiftPlan = _shiftPlan;
			IDictionary<string, object?> shiftAggOee = await dataService.UpdateOeeShiftAsync(groupIdentity, item2, now, _deviceTypes);
			IDictionary<string, object> value2 = await dataService.UpdateOeeDateAsync(groupIdentity, datePlanning, now, _deviceTypes);
			if (_statsRange == "0")
			{
				OeeAggCache[groupIdentity.DeviceId] = shiftAggOee;
			}
			else
			{
				OeeAggCache[groupIdentity.DeviceId] = value2;
			}
		}
	}

	private bool IsShiftEqual(string? shift1, string? shift2)
	{
		if (string.IsNullOrWhiteSpace(shift1) && string.IsNullOrWhiteSpace(shift2))
		{
			return true;
		}
		return shift1 == shift2;
	}

	private bool IsShiftDateEqual(DateTime? date1, DateTime? date2)
	{
		if (!date1.HasValue && !date2.HasValue)
		{
			return true;
		}
		if (!date1.HasValue || !date2.HasValue)
		{
			return false;
		}
		return date1.Value.Date == date2.Value.Date;
	}

	private async Task WriteVariableAsync(DateTime now, bool writeState = true, bool writeOee = true)
	{
		if (!_setting.State && !_setting.Oee)
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (RealtimeStatsItem value in RealtimeItems.Values)
		{
			foreach (KeyValuePair<string, object> item in ComputeWritingVariableValues(now, value, writeState, writeOee))
			{
				if (!dictionary.ContainsKey(item.Key))
				{
					dictionary[item.Key] = item.Value;
				}
			}
		}
		await WriteVariableAsync(dictionary);
	}

	private async Task WriteVariableAsync(Dictionary<string, object?> values)
	{
		if (values.Count == 0)
		{
			_logger.LogWarning("设备运行统计没有需要下发的变量值");
			return;
		}
		ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>> readWriteResult = await _variableService.WriteValueAsync(values);
		if (_logger.IsEnabled(LogLevel.Information))
		{
			string text = string.Join(", ", values.Select((KeyValuePair<string, object> x) => $"{x.Key}={x.Value}"));
			_logger.LogInformation("设备运行统计变量已下发{Result}：{Values}", readWriteResult.Code.ToString(), text);
		}
	}

	private Dictionary<string, object?> ComputeWritingVariableValues(DateTime now, RealtimeStatsItem realtimeItem, bool writeState = true, bool writeOee = true)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		DeviceStatsInfoDto statsInfo = GetStatsInfo(realtimeItem.DeviceId);
		StateItem stateItem = StateItems[realtimeItem.DeviceId];
		if (_setting.State & writeState)
		{
			foreach (DeviceStateDto state in _states)
			{
				if (statsInfo.StatePeriods.TryGetValue(state.StateName, out string value) && !string.IsNullOrWhiteSpace(value))
				{
					decimal num = ComputeActualStatePeriod(state.StateName, realtimeItem, stateItem, now);
					dictionary[value] = num;
				}
			}
		}
		if (_setting.Oee & writeOee)
		{
			if (!OeeAggCache.TryGetValue(realtimeItem.DeviceId, out IDictionary<string, object> value2))
			{
				AddInitializeOeeItemsToWrite(statsInfo, dictionary);
				return dictionary;
			}
			if (value2.Count == 0)
			{
				AddInitializeOeeItemsToWrite(statsInfo, dictionary);
				return dictionary;
			}
			AddOeeItemToWrite(statsInfo.TimeUtilization, GetOeeItem(value2, "时间利用率"), dictionary);
			AddOeeItemToWrite(statsInfo.PerformanceUtilization, GetOeeItem(value2, "性能利用率"), dictionary);
			AddOeeItemToWrite(statsInfo.PassRate, GetOeeItem(value2, "合格率"), dictionary);
			AddOeeItemToWrite(statsInfo.Oee, GetOeeItem(value2, "OEE"), dictionary);
			AddOeeItemToWrite(statsInfo.AchievingRate, GetOeeItem(value2, "达成率"), dictionary);
		}
		return dictionary;
	}

	private void AddOeeItemToWrite(string? variable, object? value, Dictionary<string, object?> values)
	{
		if (!string.IsNullOrWhiteSpace(variable))
		{
			values[variable] = value;
		}
	}

	private void AddInitializeOeeItemsToWrite(DeviceStatsInfoDto statsInfo, Dictionary<string, object?> values)
	{
		AddOeeItemToWrite(statsInfo.TimeUtilization, 0m, values);
		AddOeeItemToWrite(statsInfo.PerformanceUtilization, 0m, values);
		AddOeeItemToWrite(statsInfo.PassRate, 0m, values);
		AddOeeItemToWrite(statsInfo.Oee, 0m, values);
		AddOeeItemToWrite(statsInfo.AchievingRate, 0m, values);
	}

	private DateTime GetDateStart(DateTime? date = null)
	{
		DateTime valueOrDefault = date.GetValueOrDefault();
		if (!date.HasValue)
		{
			valueOrDefault = DateTime.Now;
			date = valueOrDefault;
		}
		return new DateTime(date.Value.Year, date.Value.Month, date.Value.Day, 0, 0, 0);
	}

	private object? GetOeeItem(IDictionary<string, object?> oeeAgg, string field, object? defaultValue = null)
	{
		if (oeeAgg.TryGetValue(field, out object value) && value != null)
		{
			return value;
		}
		return defaultValue;
	}

	private async Task<(string, string)> GetStateReason(string state, DeviceStatsInfoDto deviceInfo)
	{
		string stateType = string.Empty;
		string stateReason = string.Empty;
		if (!_setting.StateReason)
		{
			return (stateType, stateReason);
		}
		stateType = "未标识";
		DeviceStateDto stateDto = _states.FirstOrDefault((DeviceStateDto x) => x.StateName == state);
		if (stateDto != null && !string.IsNullOrWhiteSpace(deviceInfo.StateType))
		{
			string text = ObjectConverter.ToString(await _expressionExecutor.ExecuteAsync(deviceInfo.StateType));
			foreach (StateTypeDto stateType2 in _stateTypes)
			{
				if (stateType2.Value == text)
				{
					if (stateType2.StateId == stateDto.Id.Value)
					{
						stateType = stateType2.Name;
					}
					break;
				}
			}
		}
		if (stateType == "未标识")
		{
			return (stateType, stateReason);
		}
		if (!string.IsNullOrWhiteSpace(deviceInfo.StateReason))
		{
			string text2 = ObjectConverter.ToString(await _expressionExecutor.ExecuteAsync(deviceInfo.StateReason));
			if (!string.IsNullOrWhiteSpace(text2))
			{
				stateReason = text2;
			}
		}
		return (stateType, stateReason);
	}

	private async Task CreateStateReasonIfNotExists(List<object?> periodData, IServiceScope scope)
	{
		string text = periodData[periodData.Count - 4]?.ToString();
		string stateType = periodData[periodData.Count - 5]?.ToString();
		if (!(stateType == "未标识") && !string.IsNullOrWhiteSpace(text))
		{
			StateTypeDto stateTypeDto = _stateTypes.FirstOrDefault((StateTypeDto t) => t.Name == stateType);
			if (stateTypeDto != null && !_stateReasonCache.Exists(stateTypeDto.Id.Value, text))
			{
				StateReasonDto dto = new StateReasonDto
				{
					TypeId = stateTypeDto.Id.Value,
					Name = text
				};
				await scope.ServiceProvider.GetRequiredService<IStateReasonService>().CreateAsync(dto);
			}
		}
	}

	private bool ComputePeriod(StateItem stateItem, DateTime now, out double period, out DateTime endTime)
	{
		period = (now - stateItem.StateTime).TotalMinutes;
		endTime = now;
		bool result = false;
		if ((now - stateItem.LastSaveTime).TotalMinutes > 1.5)
		{
			period = (stateItem.LastSaveTime - stateItem.StateTime).TotalMinutes;
			endTime = stateItem.LastSaveTime;
			result = true;
		}
		return result;
	}

	private async Task RunningStateChanging(Guid id)
	{
		using IServiceScope scope = _serviceScopeFactory.CreateScope();
		DateTime now = DateTime.Now;
		DeviceStatsInfoDto statsInfo = GetStatsInfo(id);
		string state = await ComputeState(statsInfo);
		StateItem stateItem = StateItems[id];
		if (!(stateItem.State == state))
		{
			RealtimeStatsItem realtimeItem = RealtimeItems[stateItem.DeviceId];
			realtimeItem.UpdateStatePeriod(stateItem.State, now);
			if (_setting.Oee)
			{
				realtimeItem.UpdateStatePeriod(stateItem.State, now);
			}
			if (_setting.State)
			{
				await UpdatePeriodBaseAsync(stateItem, now, scope, isCurrentState: false);
				UpdatePeriodShiftAsync(stateItem, now, scope);
				stateItem.LastSaveTime = now;
			}
			stateItem.State = state;
			stateItem.StateTime = now;
			stateItem.LastSaveTime = now;
			if (_setting.State)
			{
				List<object?> periodData = await CreatePeriodData(stateItem, statsInfo);
				List<List<object>> dataList = new List<List<object>> { periodData };
				await scope.ServiceProvider.GetRequiredService<IDataService>().InsertPeriodBaseAsync(PeriodColumns, dataList);
				await CreateStateReasonIfNotExists(periodData, scope);
			}
			if (_setting.State || _setting.Oee)
			{
				Dictionary<string, object> values = ComputeWritingVariableValues(now, realtimeItem, writeState: true, writeOee: false);
				await WriteVariableAsync(values);
			}
		}
	}

	private async Task ShiftChanging()
	{
		DateTime now = DateTime.Now;
		string newShift;
		DateTime? newShiftDate;
		try
		{
			newShift = ObjectConverter.ToString(await _expressionExecutor.ExecuteAsync("System_Shift"));
			newShiftDate = NormalizeShiftDate(ObjectConverter.ToDateTime(await _expressionExecutor.ExecuteAsync("System_ShiftDate")));
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "读取班次变量失败，忽略本次班次切换触发，沿用上一次班次。CurrentShift={CurrentShift}, CurrentShiftDate={CurrentShiftDate}", _currentShift, _currentShiftDate);
			return;
		}
		if (!IsValidShiftDate(newShiftDate) || !IsValidShiftName(_currentShift, newShift))
		{
			_logger.LogWarning("检测到班次变量异常，忽略本次班次切换触发，沿用上一次班次。CurrentShift={CurrentShift}, CurrentShiftDate={CurrentShiftDate}, NewShift={NewShift}, NewShiftDate={NewShiftDate}", _currentShift, _currentShiftDate, newShift, newShiftDate);
		}
		else
		{
			if (IsShiftEqual(_currentShift, newShift) && IsShiftDateEqual(_currentShiftDate, newShiftDate))
			{
				return;
			}
			using IServiceScope scope = _serviceScopeFactory.CreateScope();
			if (_setting.State)
			{
				foreach (StateItem stateItem in StateItems.Values)
				{
					await UpdatePeriodBaseAsync(stateItem, now, scope, isCurrentState: false);
					UpdatePeriodShiftAsync(stateItem, now, scope);
					stateItem.LastSaveTime = now;
				}
			}
			foreach (StateItem value in StateItems.Values)
			{
				value.StateTime = now;
				value.LastSaveTime = now;
			}
			if (_setting.State)
			{
				List<List<object?>> periodList = new List<List<object>>();
				foreach (StateItem value2 in StateItems.Values)
				{
					value2.StateTime = now;
					value2.LastSaveTime = now;
					DeviceStatsInfoDto statsInfo = GetStatsInfo(value2.DeviceId);
					List<object> list = await CreatePeriodData(value2, statsInfo, isCurrentState: true, null, 0.0, newShift, newShiftDate);
					periodList.Add(list);
					await CreateStateReasonIfNotExists(list, scope);
				}
				await scope.ServiceProvider.GetRequiredService<IDataService>().InsertPeriodBaseAsync(PeriodColumns, periodList);
			}
			bool resetRealtime = false;
			if (_statsRange == "0")
			{
				resetRealtime = true;
			}
			else if (_statsRange == "1")
			{
				resetRealtime = !IsShiftDateEqual(_currentShiftDate, newShiftDate);
			}
			await UpdateRealtimeOeeStats(now, resetRealtime, fromShiftChange: true);
			await WriteVariableAsync(now);
			_currentShift = newShift;
			_currentShiftDate = newShiftDate;
			InitializeShiftPlan(newShiftDate);
		}
	}

	private static DateTime? NormalizeShiftDate(DateTime? shiftDate)
	{
		return shiftDate?.Date;
	}

	private static bool IsValidShiftDate(DateTime? shiftDate)
	{
		if (!shiftDate.HasValue)
		{
			return false;
		}
		return shiftDate.Value.Year >= 2000;
	}

	private bool IsValidShiftName(string? currentShift, string? newShift)
	{
		bool flag = !string.IsNullOrWhiteSpace(currentShift);
		bool flag2 = !string.IsNullOrWhiteSpace(newShift);
		if (flag && !flag2)
		{
			return false;
		}
		if (flag2)
		{
			return _shifts.Any((Shift s) => s.Name == newShift);
		}
		return true;
	}
}
