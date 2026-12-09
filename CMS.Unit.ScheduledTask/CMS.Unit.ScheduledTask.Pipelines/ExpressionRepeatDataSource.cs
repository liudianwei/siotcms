using System.Collections.Generic;
using System.Linq;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.RuntimeValue.Abstractions;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.ScheduledTask.Pipelines;

public class ExpressionRepeatDataSource : DataSourceBase<ExpressionRepeatDataSourceConfig>, IRunningControl
{
	private readonly IVariableDataCache _variableDataCache;

	private readonly IExpressionExecutor _expressionExecutor;

	private readonly ILogger<ExpressionRepeatDataSource> _logger;

	private readonly string[] _variableNames;

	private bool? _lastExpressionResult;

	public ExpressionRepeatDataSource(ExpressionRepeatDataSourceConfig config, PubSubClient pubSubClient, IVariableDataCache variableDataCache, IExpressionExecutor expressionExecutor, ILogger<ExpressionRepeatDataSource> logger)
		: base(config, pubSubClient)
	{
		_variableDataCache = variableDataCache;
		_expressionExecutor = expressionExecutor;
		_logger = logger;
		_variableNames = _expressionExecutor.DetectVariables(config.Expression);
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public new void Start()
	{
		_lastExpressionResult = CalculateExpressionResult();
		_variableDataCache.TagChanged += OnVariableDataChanged;
		TriggerOnInit();
	}

	public new void Stop()
	{
		_variableDataCache.TagChanged -= OnVariableDataChanged;
	}

	private void OnVariableDataChanged(object? sender, TagChangedEventArgs e)
	{
		if (!IsVariableMatched(e.Changeds))
		{
			return;
		}
		bool? lastExpressionResult = _lastExpressionResult;
		bool? flag = (_lastExpressionResult = CalculateExpressionResult());
		if (Config.ConditionDetail == ConditionDetail.变真)
		{
			if (lastExpressionResult != true && flag == true)
			{
				PublishDataMessage();
			}
			else if (lastExpressionResult == true && flag != true)
			{
				PublishCancelMessage();
			}
		}
		else if (Config.ConditionDetail == ConditionDetail.变假)
		{
			if (lastExpressionResult != false && flag == false)
			{
				PublishDataMessage();
			}
			else if (lastExpressionResult == false && flag != false)
			{
				PublishCancelMessage();
			}
		}
	}

	private bool IsVariableMatched(IReadOnlyList<TagValueChanged> changes)
	{
		foreach (TagValueChanged change in changes)
		{
			if (Enumerable.Contains(_variableNames, change.Name))
			{
				return true;
			}
		}
		return false;
	}

	private void TriggerOnInit()
	{
		if (Config.TriggerOnInitialization)
		{
			if (Config.ConditionDetail == ConditionDetail.变真 && _lastExpressionResult == true)
			{
				PublishDataMessage();
			}
			else if (Config.ConditionDetail == ConditionDetail.变假 && _lastExpressionResult == false)
			{
				PublishDataMessage();
			}
		}
	}

	private bool? CalculateExpressionResult()
	{
		object result = _expressionExecutor.ExecuteAsync(Config.Expression).GetAwaiter().GetResult();
		if (result != null)
		{
			return ObjectConverter.ToBool(result);
		}
		return null;
	}

	private void PublishDataMessage()
	{
		DataMessage dataMessage = new DataMessage(Config);
		dataMessage.AddProcessFlowInfo(this);
		ProcessFlowPayload payload = new ProcessFlowPayload
		{
			Data = new Dictionary<string, object>()
		};
		dataMessage.UpdateProcessFlowInfo(this, payload);
		if (_logger.IsEnabled(LogLevel.Trace))
		{
			_logger.LogTrace("【" + ID + "】Invoked," + dataMessage.ToJsonString());
		}
		PublishDataMessage(dataMessage);
	}

	private void PublishCancelMessage()
	{
		DataMessage dataMessage = new DataMessage(Config);
		dataMessage.AddProcessFlowInfo(this);
		Dictionary<string, object> data = new Dictionary<string, object> { { "RepeatedTaskProcessingUnitCancel", true } };
		ProcessFlowPayload payload = new ProcessFlowPayload
		{
			Data = data
		};
		dataMessage.UpdateProcessFlowInfo(this, payload);
		if (_logger.IsEnabled(LogLevel.Trace))
		{
			_logger.LogTrace("【" + ID + "】Cancel Invoked," + dataMessage.ToJsonString());
		}
		PublishDataMessage(dataMessage);
	}
}
