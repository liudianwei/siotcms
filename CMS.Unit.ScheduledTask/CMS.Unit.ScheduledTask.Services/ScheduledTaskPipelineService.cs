using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS.ConfigDb;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Builder;
using CMS.Framework.DataPipline.DataProcessingUnitImpl;
using CMS.Framework.DataPipline.DataSourceImpl;
using CMS.Framework.DataPipline.Models;
using CMS.Framework.DataPipline.Models.Metadata;
using CMS.Framework.DataPipline.Services;
using CMS.Unit.Data.Core.DataSourceImpl;
using CMS.Unit.ScheduledTask.Abstractions;
using CMS.Unit.ScheduledTask.Executions;
using CMS.Unit.ScheduledTask.Models.Entities;
using CMS.Unit.ScheduledTask.Models.Enums;
using CMS.Unit.ScheduledTask.Pipelines;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.ScheduledTask.Services;

public class ScheduledTaskPipelineService : IScheduledTaskPipelineService
{
	private readonly IServiceScopeFactory _serviceScopeFactory;

	private readonly DataPipelineService _dataPipelineService;

	private readonly DataPipelineBuilder _dataPipelineBuilder;

	private readonly DataPipelineFactory _dataPipelineFactory;

	private readonly ILogger<ScheduledTaskPipelineService> _logger;

	private IServiceScope? _currentScope;

	public ScheduledTaskPipelineService(IServiceScopeFactory serviceScopeFactory, DataPipelineService dataPipelineService, DataPipelineBuilder dataPipelineBuilder, DataPipelineFactory dataPipelineFactory, ILogger<ScheduledTaskPipelineService> logger)
	{
		_serviceScopeFactory = serviceScopeFactory;
		_dataPipelineService = dataPipelineService;
		_dataPipelineBuilder = dataPipelineBuilder;
		_dataPipelineFactory = dataPipelineFactory;
		_logger = logger;
	}

	public async Task InitializeAsync()
	{
		InitializeScope();
		await CreatePipelines();
	}

	public Task ClearAsync()
	{
		_dataPipelineService.ReleasePipeline("ScheduledTask");
		TaskExecutor.ClearCache();
		return Task.CompletedTask;
	}

	private async Task CreatePipelines()
	{
		foreach (CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask item in await (from x in _currentScope.ServiceProvider.GetRequiredService<ConfigDbContext>().ScheduledTasks
			where x.Enabled && (int)x.NodeType == 1
			where (int)x.TriggerType != 0 && (int)x.TriggerType != 7
			select x).ToListAsync())
		{
			try
			{
				CreatePipeline(item);
			}
			catch (Exception exception)
			{
				_logger.LogError(exception, "创建计划任务管道失败，ID={0}，名称={1}", item.Id, item.Name);
			}
		}
	}

	private void CreatePipeline(CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask task)
	{
		if (string.IsNullOrWhiteSpace(task.ActionDsl))
		{
			_logger.LogWarning("创建管道失败，动作DSL为空，任务ID={0}，名称={1}", task.Id, task.Name);
			return;
		}
		IDataSourceConfig dataSourceConfig = CreateDataSource(task);
		if (dataSourceConfig == null)
		{
			_logger.LogWarning("创建管道数据源失败，任务ID={0}，名称={1}", task.Id, task.Name);
			return;
		}
		DataSourceBuilder dataSourceBuilder = new DataSourceBuilder(_dataPipelineFactory).WithConfig(dataSourceConfig);
		DataProcessingUnitBuilder dataProcessingUnitBuilder = ((!task.Trigger.FrequencyCheck) ? dataSourceBuilder.AddProcessingUnit().WithConfig(new StartLogProcessingUnitConfig(Guid.NewGuid().ToString(), task.Id)).AddProcessingUnit()
			.WithConfig(new TaskExecutionProcessingUnitConfig(Guid.NewGuid().ToString(), task.ActionDsl, task.Id))
			.AddProcessingUnit()
			.WithConfig(new DebugDataProcessingUnitConfig(Guid.NewGuid().ToString(), task.Id, $"{task.TriggerType}->{task.Name}", task.TriggerType.GetHashCode())) : dataSourceBuilder.AddProcessingUnit().WithConfig(new RepeatedTaskProcessingUnitConfig(Guid.NewGuid().ToString(), task.Trigger.FrequencyUnit, task.Trigger.FrequencyValue, task.Trigger.FrequencyTimes, task.Trigger.FrequencyEndCondition)).AddProcessingUnit()
			.WithConfig(new StartLogProcessingUnitConfig(Guid.NewGuid().ToString(), task.Id))
			.AddProcessingUnit()
			.WithConfig(new TaskExecutionProcessingUnitConfig(Guid.NewGuid().ToString(), task.ActionDsl, task.Id))
			.AddProcessingUnit()
			.WithConfig(new DebugDataProcessingUnitConfig(Guid.NewGuid().ToString(), task.Id, $"{task.TriggerType}->{task.Name}", task.TriggerType.GetHashCode())));
		DataPoolBuilder builder = dataProcessingUnitBuilder.ToPool().WithConfig(new UpdateLogDataPoolConfig(Guid.NewGuid().ToString()));
		DataPipeline dataPipelines = _dataPipelineBuilder.BuildDataPipeline(builder);
		_dataPipelineService.InitPipeline("ScheduledTask", Guid.NewGuid().ToString(), dataPipelines);
	}

	private IDataSourceConfig? CreateDataSource(CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask task)
	{
		if (task.Trigger == null)
		{
			return null;
		}
		switch (task.TriggerType)
		{
		case TriggerType.定时器:
			return new SIOTPollingDataSourceConfig(Guid.NewGuid().ToString(), task.Trigger.FrequencyUnit, task.Trigger.FrequencyValue, new SIOTMetadataInfo
			{
				ID = Guid.NewGuid().ToString(),
				Type = "SIOT",
				MetadataFieldInfos = new List<SIOTMetadataFieldInfo>()
			}, GetEffectiveTime(task.Trigger), isAggregateTable: false, task.Trigger.MatchAll ? task.Trigger.Condition : null);
		case TriggerType.定时计划:
		{
			string text = ToCronExpression(task.Trigger);
			if (text == null)
			{
				return null;
			}
			return new CronJobDataSourceConfig(Guid.NewGuid().ToString(), text);
		}
		case TriggerType.变量变化:
			if (task.Trigger.FrequencyCheck)
			{
				return new ExpressionRepeatDataSourceConfig(Guid.NewGuid().ToString(), task.Trigger.Condition, task.Trigger.ConditionDetail, task.Trigger.InitOnStart);
			}
			return new SIOTListeningDataSourceConfig(Guid.NewGuid().ToString(), new SIOTMetadataInfo
			{
				ID = Guid.NewGuid().ToString(),
				Type = "SIOT",
				MetadataFieldInfos = new List<SIOTMetadataFieldInfo>()
			}, task.Trigger.Condition, task.Trigger.ConditionDetail, null, TimeUnit.Unknow, isFillMetadataVariableValue: false, isListenToTableVariable: false, task.Trigger.InitOnStart);
		case TriggerType.报警事件:
			if (task.Trigger.FrequencyCheck)
			{
				return new AlarmRepeatDataSourceConfig(Guid.NewGuid().ToString(), task.Trigger.AlarmPointIds.Select((Guid p) => p.ToString()).ToArray(), task.Trigger.AlarmState.Value, task.Trigger.AlarmMatchMode.GetValueOrDefault(), task.Trigger.InitOnStart);
			}
			return new VariableAlarmListeningDataSourceConfig(Guid.NewGuid().ToString(), task.Trigger.AlarmPointIds.Select((Guid p) => p.ToString()).ToArray(), task.Trigger.AlarmState, task.Trigger.AlarmMatchMode.GetValueOrDefault(), null, TimeUnit.Unknow, new SIOTMetadataInfo
			{
				ID = Guid.NewGuid().ToString(),
				Type = "SIOT",
				MetadataFieldInfos = new List<SIOTMetadataFieldInfo>()
			}, task.Trigger.InitOnStart);
		case TriggerType.外设事件:
			return null;
		case TriggerType.服务启动:
			return new OnceDataSourceConfig(Guid.NewGuid().ToString());
		default:
			return null;
		}
	}

	private string? ToCronExpression(ScheduledTrigger trigger)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string[] array = trigger.SpecifiedTime.Split(':');
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(3, 3, stringBuilder2);
		handler.AppendFormatted(array[2]);
		handler.AppendLiteral(" ");
		handler.AppendFormatted(array[1]);
		handler.AppendLiteral(" ");
		handler.AppendFormatted(array[0]);
		handler.AppendLiteral(" ");
		stringBuilder2.Append(ref handler);
		switch (trigger.FrequencyUnit)
		{
		case TimeUnit.日:
			stringBuilder.Append("* * ?");
			break;
		case TimeUnit.周:
			stringBuilder.Append("? * ");
			stringBuilder.Append(string.Join(',', trigger.SpecifiedDays));
			stringBuilder.Append(" *");
			break;
		case TimeUnit.月:
		{
			StringBuilder stringBuilder3 = new StringBuilder();
			if (trigger.SpecifiedDays != null && trigger.SpecifiedDays.Length != 0)
			{
				stringBuilder3.Append(string.Join(',', trigger.SpecifiedDays));
			}
			if (trigger.LastDayOfMonth)
			{
				if (stringBuilder3.Length > 0)
				{
					stringBuilder3.Append(',');
				}
				stringBuilder3.Append('L');
			}
			stringBuilder.Append(stringBuilder3).Append("* ? *");
			break;
		}
		default:
			_logger.LogWarning("定时计划不支持的时间单位 {0}", trigger.FrequencyUnit.ToString());
			return null;
		}
		return stringBuilder.ToString();
	}

	private static DateTime GetEffectiveTime(ScheduledTrigger trigger)
	{
		DateTime now = DateTime.Now;
		if (trigger.DesignatedTimeCheck && !string.IsNullOrWhiteSpace(trigger.DesignatedTime))
		{
			string[] array = trigger.DesignatedTime.Split(':');
			if (array.Length == 3 && int.TryParse(array[0], out var result) && int.TryParse(array[1], out var result2) && int.TryParse(array[2], out var result3))
			{
				return new DateTime(now.Year, now.Month, now.Day, result, result2, result3);
			}
		}
		return now;
	}

	private void InitializeScope()
	{
		IServiceScope currentScope = _currentScope;
		_currentScope = _serviceScopeFactory.CreateScope();
		currentScope?.Dispose();
	}
}
