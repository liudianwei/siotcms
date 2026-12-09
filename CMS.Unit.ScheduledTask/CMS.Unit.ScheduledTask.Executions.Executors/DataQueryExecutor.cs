using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.Unit.Data.Abstractions;
using CMS.Unit.Data.Abstractions.DataSetProviders;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.ScheduledTask.Abstractions;
using CMS.Unit.ScheduledTask.Executions.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.ScheduledTask.Executions.Executors;

public class DataQueryExecutor : ActionExecutorBase
{
	private readonly IExpressionExecutor _expressionExecutor;

	private readonly IDataService _dataService;

	private readonly IVariableTypeDeterminer _variableTypeDeterminer;

	private readonly ILogger<DataQueryExecutor> _logger;

	private readonly ILanguageRoot _languageRoot;

	private readonly IFilingTableService _filingTableService;

	private Dictionary<string, object?> _output;

	public DataQueryExecutor(IExpressionExecutor expressionExecutor, IDataService dataService, IVariableTypeDeterminer variableTypeDeterminer, ILogger<DataQueryExecutor> logger, ILanguageRoot languageRoot, IFilingTableService filingTableService)
	{
		_expressionExecutor = expressionExecutor;
		_dataService = dataService;
		_variableTypeDeterminer = variableTypeDeterminer;
		_logger = logger;
		_languageRoot = languageRoot;
		_filingTableService = filingTableService;
	}

	protected override async Task ExecuteInternalAsync(Node node)
	{
		ActionExecutorTrack track = AppendNewTrack("[调用]系统.查询写入变量");
		List<Argument> arguments = ExecutorHelper.ValidateArguments(node);
		Dictionary<string, object?> input = new Dictionary<string, object>();
		track.SetInput(input);
		GetProviderDataRequest request;
		IDictionary<string, string> variables;
		DataOperationConfig config;
		(request, variables, config) = await ResolveRequest(arguments[0]);
		track.SetTitle("[调用]系统.查询写入变量(\"" + ((await GetOrAddAsync(_filingTableService, request.DataSetId))?.Name ?? request.DataSetId) + "\")");
		input["FieldList"] = variables.Select((KeyValuePair<string, string> e) => new
		{
			FieldName = e.Key,
			Value = e.Value
		}).ToList();
		input["FilterList"] = request.Filters?.ConvertAll((GetDataRequestFilters e) => new
		{
			FieldName = config.FilterList?.FirstOrDefault((FilterField f) => f.Id == e.FieldName)?.FieldName,
			Value = e.Values?.FirstOrDefault(),
			Condition = ActionExecutorBase.GetDescription(e.Control)
		});
		input["SortList"] = request.SortFields?.ConvertAll((CMS.DataPersistence.DynamicExpression.GroupMapScene.SortField e) => new
		{
			FieldName = config.SortList?.FirstOrDefault((SortField f) => f.Id == e.FieldName)?.FieldName,
			Sort = ActionExecutorBase.GetDescription(e.Sort)
		});
		string resultVariableName = await GetResultVariableName(arguments);
		_output = new Dictionary<string, object> { { "执行结果", false } };
		track.SetOutput(_output);
		List<IDictionary<string, string?>> queryResult;
		try
		{
			queryResult = (await _dataService.SelectAsync(request)).ToList();
		}
		catch (Exception ex)
		{
			track.SetException(ex.Message);
			await WriteActionResult(resultVariableName, ex.Message);
			return;
		}
		if (queryResult.Count == 0)
		{
			track.SetWarningOutput("查询结果为空");
			await WriteActionResult(resultVariableName, "1");
			return;
		}
		Dictionary<string, object?> values = new Dictionary<string, object>();
		IDictionary<string, string> dictionary = queryResult[0];
		_output["查询结果"] = dictionary;
		foreach (KeyValuePair<string, string> item in variables)
		{
			if (dictionary.TryGetValue(item.Key, out var value))
			{
				values[item.Value] = value;
			}
			else
			{
				values[item.Value] = null;
			}
		}
		Guid traceId = Guid.NewGuid();
		ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>> readWriteResult = await _variableTypeDeterminer.WriteVariableAsync(values, traceId);
		if (ActionExecutorHelper.Successed(readWriteResult))
		{
			_output["执行结果"] = true;
		}
		else
		{
			track.Fail();
		}
		Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
		foreach (KeyValuePair<string, object> item2 in values)
		{
			dictionary2.Add(item2.Key, ActionExecutorHelper.GetWriteTagResult(track, item2.Key, item2.Value, _languageRoot, _variableTypeDeterminer, readWriteResult));
		}
		_output["结果写入"] = dictionary2;
		ExecutorHelper.LogWriteResult(_logger, readWriteResult, values, traceId);
		await WriteActionResult(resultVariableName, "0");
	}

	private async Task<(GetProviderDataRequest, IDictionary<string, string>, DataOperationConfig)> ResolveRequest(Argument argument)
	{
		DataOperationConfig config = ExecutorHelper.GetArgumentExpressionValue<DataOperationConfig>(argument, _logger);
		Dictionary<string, string> variables = new Dictionary<string, string>();
		foreach (Field field in config.FieldList)
		{
			variables[field.FieldName] = field.Value;
		}
		return (await DataOperationHelper.ToDataRequest(config, _expressionExecutor), variables, config);
	}

	private async Task<string?> GetResultVariableName(List<Argument> arguments)
	{
		if (arguments.Count < 4)
		{
			return null;
		}
		string expression = arguments[3].Expression;
		if (string.IsNullOrWhiteSpace(expression))
		{
			return null;
		}
		return await ExecutorHelper.DetectVariableName(expression, _variableTypeDeterminer.Cache, _expressionExecutor);
	}

	private async Task WriteActionResult(string? variable, string? value)
	{
		if (string.IsNullOrEmpty(variable))
		{
			_logger.LogInformation("查询写入变量执行器没有指定执行结果变量名，执行结果为 {Value}", value);
			return;
		}
		Guid traceId = Guid.NewGuid();
		Dictionary<string, object?> values = new Dictionary<string, object> { { variable, value } };
		ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>> readWriteResult = await _variableTypeDeterminer.WriteVariableAsync(values, traceId);
		_output["执行结果下发"] = new Dictionary<string, object> { 
		{
			variable,
			ActionExecutorHelper.GetWriteTagResult(Track, variable, value, _languageRoot, _variableTypeDeterminer, readWriteResult)
		} };
		ExecutorHelper.LogWriteResult(_logger, readWriteResult, values, traceId);
	}
}
