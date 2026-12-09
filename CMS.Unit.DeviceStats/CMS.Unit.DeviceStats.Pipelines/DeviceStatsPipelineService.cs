using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Builder;
using CMS.Framework.DataPipline.DataProcessingUnitImpl;
using CMS.Framework.DataPipline.DataSourceImpl;
using CMS.Framework.DataPipline.Models;
using CMS.Framework.DataPipline.Models.Metadata;
using CMS.Framework.DataPipline.Services;
using CMS.Unit.DeviceStats.Abstractions.Services;
using CMS.Unit.DeviceStats.Models.Dtos;
using CMS.Unit.DeviceStats.Models.Enums;
using CMS.Unit.RuntimeValue.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.DeviceStats.Pipelines;

public class DeviceStatsPipelineService : IDeviceStatsPipelineService
{
	private readonly IServiceScopeFactory _serviceScopeFactory;

	private readonly DataPipelineService _dataPipelineService;

	private readonly DataPipelineBuilder _dataPipelineBuilder;

	private readonly DataPipelineFactory _dataPipelineFactory;

	private readonly IExpressionExecutor _expressionExecutor;

	private IServiceScope? _currentScope;

	public DeviceStatsPipelineService(IServiceScopeFactory serviceScopeFactory, DataPipelineService dataPipelineService, DataPipelineBuilder dataPipelineBuilder, DataPipelineFactory dataPipelineFactory, IExpressionExecutor expressionExecutor)
	{
		_serviceScopeFactory = serviceScopeFactory;
		_dataPipelineService = dataPipelineService;
		_dataPipelineBuilder = dataPipelineBuilder;
		_dataPipelineFactory = dataPipelineFactory;
		_expressionExecutor = expressionExecutor;
	}

	public async Task InitializeAsync()
	{
		InitializeScope();
		InitializeByMinutePipeline();
		InitializeByShiftPipeline();
		DeviceStatsSettingDto settings = await _currentScope.ServiceProvider.GetRequiredService<IDeviceStatsSettingService>().GetSettingAsync();
		await InitializeByRunningStatePipelines(settings);
		InitializeByClearPipeline(settings);
		InitializeByRangePipeline(settings);
	}

	public Task ClearAsync()
	{
		_dataPipelineService.ReleasePipeline("DeviceStats");
		return Task.CompletedTask;
	}

	private void InitializeByMinutePipeline()
	{
		DataPoolBuilder builder = new DataSourceBuilder(_dataPipelineFactory).WithConfig(new SIOTPollingDataSourceConfig(Guid.NewGuid().ToString(), TimeUnit.分, 1, new SIOTMetadataInfo
		{
			MetadataFieldInfos = new List<SIOTMetadataFieldInfo>()
		}, GetCurrentMinute(), isAggregateTable: false)).ToPool().WithConfig(new DeviceStatsDataPoolConfig("ByMinute", string.Empty));
		DataPipeline dataPipelines = _dataPipelineBuilder.BuildDataPipeline(builder);
		_dataPipelineService.InitPipeline("DeviceStats", Guid.NewGuid().ToString(), dataPipelines);
	}

	private async Task InitializeByRunningStatePipelines(DeviceStatsSettingDto settings)
	{
		List<DeviceStateDto> states = (await _currentScope.ServiceProvider.GetRequiredService<IDeviceStateService>().GetAllAsync()).ToList();
		foreach (DeviceStatsInfoDto item in await _currentScope.ServiceProvider.GetRequiredService<IDeviceStatsInfoService>().GetAllAsync())
		{
			HashSet<string> hashSet = new HashSet<string>();
			if (settings.StateVariableType == StateVariableType.Boolean)
			{
				foreach (DeviceStateDto item2 in states)
				{
					item.States.TryGetValue(item2.StateName, out string value);
					if (!string.IsNullOrWhiteSpace(value))
					{
						string[] other = _expressionExecutor.DetectVariables(value);
						hashSet.UnionWith(other);
					}
				}
			}
			else
			{
				item.States.TryGetValue("key", out string value2);
				if (!string.IsNullOrWhiteSpace(value2))
				{
					string[] other2 = _expressionExecutor.DetectVariables(value2);
					hashSet.UnionWith(other2);
				}
			}
			DataPoolBuilder builder = new DataSourceBuilder(_dataPipelineFactory).WithConfig(new SIOTListeningLiteDataSourceConfig(Guid.NewGuid().ToString(), hashSet.ToArray())).ToPool().WithConfig(new DeviceStatsDataPoolConfig(item.Id.ToString(), string.Empty));
			DataPipeline dataPipelines = _dataPipelineBuilder.BuildDataPipeline(builder);
			_dataPipelineService.InitPipeline("DeviceStats", Guid.NewGuid().ToString(), dataPipelines);
		}
	}

	private void InitializeByShiftPipeline()
	{
		string[] variables = new string[2] { "System_Shift", "System_ShiftDate" };
		DataPoolBuilder builder = new DataSourceBuilder(_dataPipelineFactory).WithConfig(new SIOTListeningLiteDataSourceConfig(Guid.NewGuid().ToString(), variables)).ToPool().WithConfig(new DeviceStatsDataPoolConfig("ByShift", string.Empty));
		DataPipeline dataPipelines = _dataPipelineBuilder.BuildDataPipeline(builder);
		_dataPipelineService.InitPipeline("DeviceStats", Guid.NewGuid().ToString(), dataPipelines);
	}

	private void InitializeByClearPipeline(DeviceStatsSettingDto settings)
	{
		string dataClear = settings.DataClear;
		if (!string.IsNullOrWhiteSpace(dataClear))
		{
			DataPoolBuilder builder = new DataSourceBuilder(_dataPipelineFactory).WithConfig(new SIOTListeningLiteDataSourceConfig(Guid.NewGuid().ToString(), _expressionExecutor.DetectVariables(dataClear))).AddProcessingUnit().WithConfig(new SIOTExtractionDataProcessingUnitConfig(Guid.NewGuid().ToString(), _expressionExecutor.DetectVariables(dataClear), isCheckDataQuality: true))
				.AddProcessingUnit()
				.WithConfig(new LogicalJudgmentUnitConifg(Guid.NewGuid().ToString(), dataClear, "", isCalculationOnly: true))
				.AddProcessingUnit()
				.WithConfig(new ChangeEdgeJudgmentUnitConfig(Guid.NewGuid().ToString()))
				.ToPool()
				.WithConfig(new DeviceStatsDataPoolConfig("ByClear", string.Empty));
			DataPipeline dataPipelines = _dataPipelineBuilder.BuildDataPipeline(builder);
			_dataPipelineService.InitPipeline("DeviceStats", Guid.NewGuid().ToString(), dataPipelines);
		}
	}

	private void InitializeByRangePipeline(DeviceStatsSettingDto settings)
	{
		string realTimeRange = settings.RealTimeRange;
		if (!string.IsNullOrWhiteSpace(realTimeRange))
		{
			DataPoolBuilder builder = new DataSourceBuilder(_dataPipelineFactory).WithConfig(new SIOTListeningLiteDataSourceConfig(Guid.NewGuid().ToString(), _expressionExecutor.DetectVariables(realTimeRange))).AddProcessingUnit().WithConfig(new SIOTExtractionDataProcessingUnitConfig(Guid.NewGuid().ToString(), _expressionExecutor.DetectVariables(realTimeRange), isCheckDataQuality: true))
				.AddProcessingUnit()
				.WithConfig(new FormulaCalculationUnitConfig(Guid.NewGuid().ToString(), realTimeRange, "ByRange"))
				.ToPool()
				.WithConfig(new DeviceStatsDataPoolConfig("ByRange", string.Empty));
			DataPipeline dataPipelines = _dataPipelineBuilder.BuildDataPipeline(builder);
			_dataPipelineService.InitPipeline("DeviceStats", Guid.NewGuid().ToString(), dataPipelines);
		}
	}

	private static DateTime GetCurrentMinute()
	{
		DateTime now = DateTime.Now;
		return new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0);
	}

	private void InitializeScope()
	{
		IServiceScope currentScope = _currentScope;
		_currentScope = _serviceScopeFactory.CreateScope();
		currentScope?.Dispose();
	}
}
