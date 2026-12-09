using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using CMS.EventBus.Abstractions;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.DataProcessingUnitImpl;
using CMS.Framework.DataPipline.DataSourceImpl;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.Abstractions.Event;
using CMS.Unit.Alarm.Abstractions.Services;
using CMS.Unit.Alarm.Models;
using CMS.Unit.RuntimeValue.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Alarm;

public class AlarmProcessor
{
	private readonly IServiceScopeFactory _serviceScopeFactory;

	private readonly IAlarmDataOperator _alarmDataOperator;

	private readonly IVariableDataCache _variableDataCache;

	private readonly IExpressionExecutor _expressionExecutor;

	private readonly IEventBus _eventBus;

	private readonly ILogger<AlarmProcessor> _logger;

	private readonly IDictionary<Guid, AlarmPointInfo> _alarmPoints = new ConcurrentDictionary<Guid, AlarmPointInfo>();

	private readonly IDictionary<string, HashSet<Guid>> _tagAlarmPoints = new ConcurrentDictionary<string, HashSet<Guid>>();

	private readonly ConcurrentDictionary<Guid, byte> _realtimeTouchedAlarmPoints = new ConcurrentDictionary<Guid, byte>();

	private CancellationTokenSource? _processorCancellationTokenSource;

	private Task? _initializationTask;

	private volatile bool _isInitializationRunning;

	public AlarmProcessor(IServiceScopeFactory serviceScopeFactory, IAlarmDataOperator alarmDataOperator, IVariableDataCache variableDataCache, IExpressionExecutor expressionExecutor, IEventBus eventBus, ILogger<AlarmProcessor> logger)
	{
		_serviceScopeFactory = serviceScopeFactory;
		_alarmDataOperator = alarmDataOperator;
		_variableDataCache = variableDataCache;
		_expressionExecutor = expressionExecutor;
		_eventBus = eventBus;
		_logger = logger;
	}

	public async Task StartAsync()
	{
		if (_processorCancellationTokenSource != null)
		{
			throw new InvalidOperationException("AlarmProcessor 已启动");
		}
		using IServiceScope scope = _serviceScopeFactory.CreateScope();
		List<AlarmPoint> list = (await scope.ServiceProvider.GetRequiredService<IAlarmPointRepository>().GetAllAsync()).ToList();
		Guid[] allAlarmPointIds = new Guid[list.Count];
		int num = 0;
		foreach (AlarmPoint item in list)
		{
			allAlarmPointIds[num++] = item.Id;
			string[] tagsFromExpression = TriggerExpressionHelper.GetTagsFromExpression(item.Expression);
			_alarmPoints[item.Id] = new AlarmPointInfo
			{
				Id = item.Id,
				Expression = item.Expression,
				Variables = tagsFromExpression,
				Delay = item.Delay
			};
			string[] array = tagsFromExpression;
			foreach (string key in array)
			{
				if (_tagAlarmPoints.TryGetValue(key, out HashSet<Guid> value))
				{
					value.Add(item.Id);
					continue;
				}
				value = new HashSet<Guid>();
				value.Add(item.Id);
				_tagAlarmPoints[key] = value;
			}
		}
		_variableDataCache.TagChanged += HandleTagValueChanged;
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		_processorCancellationTokenSource = cancellationTokenSource;
		_isInitializationRunning = true;
		_initializationTask = Task.Run(() => RunInitialAlarmStatesAsync(allAlarmPointIds, cancellationTokenSource.Token), CancellationToken.None);
	}

	public async Task StopAsync()
	{
		_variableDataCache.TagChanged -= HandleTagValueChanged;
		CancellationTokenSource cancellationTokenSource = _processorCancellationTokenSource;
		Task initializationTask = _initializationTask;
		_processorCancellationTokenSource = null;
		_initializationTask = null;
		cancellationTokenSource?.Cancel();
		foreach (AlarmPointInfo value in _alarmPoints.Values)
		{
			lock (value.SyncRoot)
			{
				DisposeTimer(value);
			}
		}
		await AwaitBackgroundTaskAsync(initializationTask, "initializationTask");
		cancellationTokenSource?.Dispose();
		_realtimeTouchedAlarmPoints.Clear();
		_isInitializationRunning = false;
		_alarmPoints.Clear();
		_tagAlarmPoints.Clear();
	}

	private void HandleTagValueChanged(object? sender, TagChangedEventArgs e)
	{
		HashSet<Guid> alarmPointIds = GetEffectedAlarmPoints(e);
		if (alarmPointIds.Count == 0)
		{
			return;
		}
		if (_isInitializationRunning)
		{
			foreach (Guid item in alarmPointIds)
			{
				_realtimeTouchedAlarmPoints.TryAdd(item, 0);
			}
		}
		Task.Run(() => HandleAlarmsAsync(alarmPointIds, e.Time));
	}

	private async Task RunInitialAlarmStatesAsync(IReadOnlyCollection<Guid> allAlarmPointIds, CancellationToken cancellationToken)
	{
		DateTime now = DateTime.Now;
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			_logger.LogInformation("开始后台初始化报警状态，报警点数量:{AlarmPointCount}", allAlarmPointIds.Count);
			InitializeAlarmStates(allAlarmPointIds, cancellationToken, now);
			_logger.LogInformation("后台初始化报警状态完成，耗时:{ElapsedMilliseconds}ms，报警点数量:{AlarmPointCount}", stopwatch.ElapsedMilliseconds, allAlarmPointIds.Count);
		}
		catch (OperationCanceledException)
		{
			_logger.LogInformation("后台初始化报警状态被取消，已运行:{ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
		}
		finally
		{
			_isInitializationRunning = false;
			_realtimeTouchedAlarmPoints.Clear();
		}
	}

	private async Task HandleAlarmsAsync(IReadOnlyCollection<Guid> alarmPointIds, DateTime triggerTime)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		_logger.LogInformation("处理报警点状态变更，报警点数量:{AlarmPointCount}", alarmPointIds.Count);
		using IServiceScope scope = _serviceScopeFactory.CreateScope();
		DemoUnit demoUnit = CreateDemoUnit(scope);
		HandleAlarms(alarmPointIds, triggerTime, demoUnit, skipIfRealtimeTouched: false);
		_logger.LogInformation("处理报警点状态变更完成，耗时:{ElapsedMilliseconds}ms，报警点数量:{AlarmPointCount}", stopwatch.ElapsedMilliseconds, alarmPointIds.Count);
	}

	private void InitializeAlarmStates(IEnumerable<Guid> alarmPointIds, CancellationToken cancellationToken, DateTime now)
	{
		using IServiceScope scope = _serviceScopeFactory.CreateScope();
		DemoUnit demoUnit = CreateDemoUnit(scope);
		foreach (Guid alarmPointId in alarmPointIds)
		{
			cancellationToken.ThrowIfCancellationRequested();
			if (!_realtimeTouchedAlarmPoints.ContainsKey(alarmPointId))
			{
				try
				{
					HandleAlarm(alarmPointId, now, demoUnit, skipIfRealtimeTouched: true);
				}
				catch (Exception exception)
				{
					_logger.LogError(exception, "初始化报警点 {AlarmPointId} 状态时发生错误", alarmPointId);
				}
			}
		}
	}

	private void HandleAlarms(IReadOnlyCollection<Guid> alarmPointIds, DateTime triggerTime, DemoUnit demoUnit, bool skipIfRealtimeTouched)
	{
		foreach (Guid alarmPointId in alarmPointIds)
		{
			try
			{
				HandleAlarm(alarmPointId, triggerTime, demoUnit, skipIfRealtimeTouched);
			}
			catch (Exception exception)
			{
				_logger.LogError(exception, "处理报警点 {AlarmPointId} 时发生错误", alarmPointId);
			}
		}
	}

	private void HandleAlarm(Guid alarmPointId, DateTime triggerTime, DemoUnit demoUnit, bool skipIfRealtimeTouched)
	{
		if (!_alarmPoints.TryGetValue(alarmPointId, out AlarmPointInfo value))
		{
			return;
		}
		lock (value.SyncRoot)
		{
			if (IsProcessorStopping() || (skipIfRealtimeTouched && _realtimeTouchedAlarmPoints.ContainsKey(alarmPointId)))
			{
				return;
			}
			var (value2, expressionParameters) = _expressionExecutor.ExecuteAndReturnInfoAsync(value.Expression).GetAwaiter().GetResult();
			if (!IsProcessorStopping() && (!skipIfRealtimeTouched || !_realtimeTouchedAlarmPoints.ContainsKey(alarmPointId)))
			{
				bool flag = ObjectConverter.ToBool(value2);
				Dictionary<string, object> triggerVariableValueMap = CreateTriggerVariableValueMap(value, expressionParameters);
				if (value.Delay <= 0)
				{
					SetAlarmTriggerState(alarmPointId, flag, triggerVariableValueMap, demoUnit, triggerTime);
					return;
				}
				if (!flag && value.DelayTimer == null)
				{
					SetAlarmTriggerState(alarmPointId, flag, triggerVariableValueMap, demoUnit, triggerTime);
					return;
				}
				if (flag)
				{
					StartTimer(value, triggerTime, triggerVariableValueMap, demoUnit);
					return;
				}
				DisposeTimer(value);
				_logger.LogInformation("报警点 {AlarmPointId} 持续计时于 {CancelTime} 被取消", alarmPointId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
			}
		}
	}

	private void SetAlarmTriggerState(Guid alarmPointId, bool currentState, Dictionary<string, object> triggerVariableValueMap, DemoUnit demoUnit, DateTime? triggerTime = null)
	{
		AlarmTriggerState alarmTriggerState = (currentState ? AlarmTriggerState.Active : AlarmTriggerState.Inactive);
		if (!_alarmDataOperator.SetAlarmTriggerState(alarmPointId.ToString(), alarmTriggerState, out AlarmStateCacheItem stateCacheItem, isForceIgnoreToHistoryTable: false, demoUnit, triggerVariableValueMap, triggerTime))
		{
			_logger.LogDebug("Handle AlarmPoint TriggerStatus Skipped. alarmPointID:{AlarmPointId} currentTriggerState:{CurrentTriggerState} time:{Time}", alarmPointId, alarmTriggerState, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
			return;
		}
		_logger.LogInformation("Handle AlarmPoint TriggerStatus Changed. alarmPointID:{AlarmPointId} currentTriggerState:{CurrentTriggerState} time:{Time}", alarmPointId, alarmTriggerState, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
		_eventBus.Publish(new VariableAlarmEvent
		{
			AlarmPointID = alarmPointId.ToString(),
			TriggerState = alarmTriggerState,
			AlarmStateCache = stateCacheItem
		});
	}

	private HashSet<Guid> GetEffectedAlarmPoints(TagChangedEventArgs e)
	{
		HashSet<Guid> hashSet = new HashSet<Guid>();
		if (_tagAlarmPoints.Count == 0)
		{
			return hashSet;
		}
		foreach (TagValueChanged changed in e.Changeds)
		{
			if (_tagAlarmPoints.TryGetValue(changed.Name, out HashSet<Guid> value))
			{
				hashSet.UnionWith(value);
			}
		}
		return hashSet;
	}

	private DemoUnit CreateDemoUnit(IServiceScope scope)
	{
		ILogger<DemoUnit> requiredService = scope.ServiceProvider.GetRequiredService<ILogger<DemoUnit>>();
		return new DemoUnit(new DemoUnitConfig(Guid.NewGuid().ToString(), null), requiredService);
	}

	private Dictionary<string, object> CreateTriggerVariableValueMap(AlarmPointInfo alarmPoint, Dictionary<string, object?>? expressionParameters)
	{
		if (alarmPoint.Variables.Length == 0)
		{
			return new Dictionary<string, object>();
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>(alarmPoint.Variables.Length, StringComparer.Ordinal);
		string[] variables = alarmPoint.Variables;
		foreach (string text in variables)
		{
			if (expressionParameters == null || !expressionParameters.TryGetValue(text, out object value))
			{
				value = _variableDataCache.GetEntity(text)?.Value;
			}
			dictionary[text] = value;
		}
		return dictionary;
	}

	private void StartTimer(AlarmPointInfo alarmPoint, DateTime triggerTime, Dictionary<string, object> triggerVariableValueMap, DemoUnit demoUnit)
	{
		if (alarmPoint.DelayTimer == null)
		{
			double num = (double)(alarmPoint.Delay * 1000) - (DateTime.Now - triggerTime).TotalMilliseconds;
			if (num <= 0.0)
			{
				num = 1.0;
			}
			System.Timers.Timer timer = new System.Timers.Timer(num);
			timer.AutoReset = false;
			timer.Elapsed += (object? _, ElapsedEventArgs args) =>
			{
				OnTimedEvent(timer, args, alarmPoint, triggerVariableValueMap, demoUnit);
			};
			timer.Start();
			alarmPoint.DelayTimer = timer;
			_logger.LogInformation("报警点 {AlarmPointId} 持续计时开始于 {StartTime}", alarmPoint.Id, triggerTime.ToString("yyyy-MM-dd HH:mm:ss.fff"));
		}
	}

	private void DisposeTimer(AlarmPointInfo alarmPoint)
	{
		if (alarmPoint.DelayTimer != null)
		{
			alarmPoint.DelayTimer.Stop();
			alarmPoint.DelayTimer.Dispose();
			alarmPoint.DelayTimer = null;
		}
	}

	private void OnTimedEvent(System.Timers.Timer timer, ElapsedEventArgs e, AlarmPointInfo alarmPoint, Dictionary<string, object> triggerVariableValueMap, DemoUnit demoUnit)
	{
		lock (alarmPoint.SyncRoot)
		{
			if (alarmPoint.DelayTimer == timer)
			{
				if (IsProcessorStopping())
				{
					DisposeTimer(alarmPoint);
					return;
				}
				DateTime signalTime = e.SignalTime;
				_logger.LogInformation("持续时长报警点 于 {TriggerTime} 被触发", signalTime.ToString("yyyy-MM-dd HH:mm:ss.fff"));
				SetAlarmTriggerState(alarmPoint.Id, currentState: true, triggerVariableValueMap, demoUnit, signalTime);
				DisposeTimer(alarmPoint);
			}
		}
	}

	private bool IsProcessorStopping()
	{
		if (_processorCancellationTokenSource != null)
		{
			return _processorCancellationTokenSource.IsCancellationRequested;
		}
		return true;
	}

	private async Task AwaitBackgroundTaskAsync(Task? task, string taskName)
	{
		if (task == null)
		{
			return;
		}
		try
		{
			await task.ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "等待后台任务 {TaskName} 结束时发生错误", taskName);
		}
	}
}
