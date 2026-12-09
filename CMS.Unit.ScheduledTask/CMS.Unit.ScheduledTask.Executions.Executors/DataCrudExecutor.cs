using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.Framework.DataPipline;
using CMS.Unit.Data.Abstractions;
using CMS.Unit.Data.Abstractions.DataSetProviders;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.ScheduledTask.Abstractions;
using CMS.Unit.ScheduledTask.Executions.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.ScheduledTask.Executions.Executors;

public class DataCrudExecutor : ActionExecutorBase
{
	private readonly IExpressionExecutor _expressionExecutor;

	private readonly IDataService _dataService;

	private readonly IVariableTypeDeterminer _variableTypeDeterminer;

	private readonly ILogger<DataCrudExecutor> _logger;

	private readonly IFilingTableService _filingTableService;

	private readonly ILanguageRoot _languageRoot;

	private Dictionary<string, object?> _input;

	private Dictionary<string, object?> _output;

	public const string TableId = "TableId";

	public DataCrudExecutor(IExpressionExecutor expressionExecutor, IDataService dataService, IVariableTypeDeterminer variableTypeDeterminer, ILogger<DataCrudExecutor> logger, IFilingTableService filingTableService, ILanguageRoot languageRoot)
	{
		_expressionExecutor = expressionExecutor;
		_dataService = dataService;
		_variableTypeDeterminer = variableTypeDeterminer;
		_logger = logger;
		_filingTableService = filingTableService;
		_languageRoot = languageRoot;
	}

	protected override async Task ExecuteInternalAsync(Node node)
	{
		ActionExecutorTrack track = AppendNewTrack("[调用]系统.表数据操作");
		track.EnabledWriteToDataDebug();
		List<Argument> arguments = ExecutorHelper.ValidateArguments(node);
		string resultVariableName = await GetResultVariableName(arguments);
		(int, GetProviderDataRequest, IDictionary<string, string>, DataOperationConfig) tuple = await ResolveRequest(arguments[0]);
		int operation = tuple.Item1;
		GetProviderDataRequest request = tuple.Item2;
		IDictionary<string, string?> values = tuple.Item3;
		DataOperationConfig config = tuple.Item4;
		FilingTable filingTable = await GetOrAddAsync(_filingTableService, request.DataSetId);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 2);
		defaultInterpolatedStringHandler.AppendLiteral("[调用]系统.表数据操作(\"");
		defaultInterpolatedStringHandler.AppendFormatted(filingTable?.Name ?? request.DataSetId);
		defaultInterpolatedStringHandler.AppendLiteral("\",\"");
		defaultInterpolatedStringHandler.AppendFormatted(operation switch
		{
			3 => (object?)"删除数据", 
			2 => "修改数据", 
			1 => "新增数据", 
			_ => operation, 
		});
		defaultInterpolatedStringHandler.AppendLiteral("\")");
		track.SetTitle(defaultInterpolatedStringHandler.ToStringAndClear());
		_input = new Dictionary<string, object>();
		track.SetInput(_input);
		_output = new Dictionary<string, object> { { "执行结果", false } };
		track.SetOutput(_output);
		try
		{
			int num = await Execute(operation, request, values, config);
			int num2 = 0;
			if (num < 0)
			{
				num2 = num * -1;
			}
			else if (num == 0)
			{
				num2 = 1;
			}
			GetDisplay(num2);
			_output["执行描述"] = GetDisplay(num2);
			if ((uint)num2 <= 1u)
			{
				_output["执行结果"] = true;
			}
			else
			{
				track.SetException(GetDisplay(num2));
			}
			await WriteActionResult(resultVariableName, num2.ToString());
		}
		catch (Exception ex)
		{
			AppendContext("TableId", request.DataSetId);
			await WriteActionResult(resultVariableName, ex.Message);
			throw;
		}
	}

	private async Task<int> Execute(int operation, GetProviderDataRequest request, IDictionary<string, string?> values, DataOperationConfig config)
	{
		int result;
		switch (operation)
		{
		case 1:
			_input["FieldList"] = values.Select((KeyValuePair<string, string> e) => new
			{
				FieldName = config.FieldList?.FirstOrDefault((Field f) => f.Id == e.Key)?.FieldName,
				Value = e.Value
			});
			result = await _dataService.InsertAsync(request.ProviderKey, request.DataSetId, values);
			break;
		case 2:
		{
			_input["FieldList"] = values.Select((KeyValuePair<string, string> e) => new
			{
				FieldName = config.FieldList?.FirstOrDefault((Field f) => f.Id == e.Key)?.FieldName,
				Value = e.Value
			});
			_input["FilterList"] = request.Filters?.ConvertAll((GetDataRequestFilters e) => new
			{
				FieldName = config.FilterList?.FirstOrDefault((FilterField f) => f.Id == e.FieldName)?.FieldName,
				Value = e.Values?.FirstOrDefault(),
				Condition = ActionExecutorBase.GetDescription(e.Control)
			});
			UpdateProviderRequest request2 = new UpdateProviderRequest
			{
				Request = request,
				Updates = values
			};
			result = await _dataService.UpdateAsync(request2);
			break;
		}
		case 3:
			_input["FilterList"] = request.Filters?.ConvertAll((GetDataRequestFilters e) => new
			{
				FieldName = config.FilterList?.FirstOrDefault((FilterField f) => f.Id == e.FieldName)?.FieldName,
				Value = e.Values?.FirstOrDefault(),
				Condition = ActionExecutorBase.GetDescription(e.Control)
			});
			if (config.CountChecked)
			{
				_input["Count"] = config.Count;
			}
			result = await _dataService.DeleteAsync(request);
			break;
		default:
			throw new NotSupportedException($"不支持的操作类型：{operation}");
		}
		return result;
	}

	private async Task WriteActionResult(string? variable, string? value)
	{
		if (string.IsNullOrEmpty(variable))
		{
			_logger.LogInformation("数据表操作执行器没有指定执行结果变量名，执行结果为 {Value}", value);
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

	private async Task<(int, GetProviderDataRequest, IDictionary<string, string?>, DataOperationConfig)> ResolveRequest(Argument argument)
	{
		DataOperationConfig config = ExecutorHelper.GetArgumentExpressionValue<DataOperationConfig>(argument, _logger);
		Dictionary<string, string?> values = new Dictionary<string, string>();
		foreach (Field field in config.FieldList)
		{
			Dictionary<string, string?> dictionary = values;
			string id = field.Id;
			dictionary[id] = await ExecuteExpression(field.Value);
		}
		GetProviderDataRequest item = await DataOperationHelper.ToDataRequest(config, _expressionExecutor);
		return (config.Operation, item, values, config);
	}

	private async Task<string?> ExecuteExpression(string expression)
	{
		if (string.IsNullOrWhiteSpace(expression))
		{
			return null;
		}
		object obj = await _expressionExecutor.ExecuteAsync(expression);
		if (obj == null)
		{
			return null;
		}
		return ObjectConverter.ToString(obj);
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

	private string GetDisplay(int result)
	{
		return result switch
		{
			0 => "执行成功", 
			1 => "无匹配数据", 
			2 => "唯一性字段重复", 
			3 => "必填字段为空", 
		};
	}
}
