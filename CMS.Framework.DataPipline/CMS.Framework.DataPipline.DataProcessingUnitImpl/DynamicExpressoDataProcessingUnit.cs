using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Services;
using DynamicExpresso;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.DataPipline.DataProcessingUnitImpl;

public abstract class DynamicExpressoDataProcessingUnit<T> : DataProcessingUnitBase<T>, IRunningControl where T : DynamicExpressoDataProcessingUnitConfig
{
	protected readonly Interpreter _interpreter;

	private DynamicExpressResultLastValueShareCache _shareCache;

	protected object _lastValueShareLocker => _shareCache.GetLocker(Config.LastValueShareKey);

	protected Dictionary<string, object> _lastFlowDynamicParamMap
	{
		get
		{
			return _shareCache.GetValue(Config.LastValueShareKey);
		}
		set
		{
			_shareCache.SetValue(Config.LastValueShareKey, value);
		}
	}

	public DynamicExpressoDataProcessingUnit(T config, DynamicExpressResultLastValueShareCache shareCache, ILogger<DynamicExpressoDataProcessingUnit<T>> logger)
		: base(config, (ILogger<DataProcessingUnitBase<T>>)logger)
	{
		_shareCache = shareCache ?? throw new ArgumentNullException("shareCache");
		_interpreter = new Interpreter();
		_interpreter.SetDefaultNumberType(DefaultNumberType.Decimal);
		_interpreter.SetVariable("this", new ProcessingMethods());
	}

	protected virtual void SetExpressionVariable(string name, object? value)
	{
		decimal result;
		if (value == null)
		{
			_interpreter.SetVariable(name, null);
		}
		else if (value is decimal value2)
		{
			_interpreter.SetVariable(name, value2);
		}
		else if (value is bool value3)
		{
			_interpreter.SetVariable(name, value3);
		}
		else if (value is string value4)
		{
			_interpreter.SetVariable(name, value4);
		}
		else if (value is DateTime value5)
		{
			_interpreter.SetVariable(name, value5);
		}
		else if (decimal.TryParse(value?.ToString(), NumberStyles.Float, CultureInfo.CurrentCulture, out result))
		{
			_interpreter.SetVariable(name, result);
		}
		else
		{
			_interpreter.SetVariable(name, value);
		}
	}

	protected bool? ExecuteExpression(string expression)
	{
		try
		{
			return _interpreter.Eval<bool>(expression, Array.Empty<Parameter>());
		}
		catch (Exception)
		{
			return null;
		}
	}

	protected void SetExpressionPreVariable(string name, object value)
	{
		SetExpressionVariable(GetPreVariableName(name), value);
	}

	protected string ReplaceExpression(string expression)
	{
		expression = ReplaceExpression_ChangeFunction(expression);
		expression = ReplaceExpression_TRUEDIFF_Function(expression);
		expression = ReplaceExpression_PREVALUE_Function(expression);
		return expression;
	}

	private string ReplaceExpression_TRUEDIFF_Function(string expression)
	{
		return new Regex("TRUEDIFF\\(\\s*([\\w\\d_]+)\\s*\\)").Replace(expression, (Match match) =>
		{
			string value = match.Groups[1].Value;
			return $"PRE_{value} == null || {value} == null ? 0 : (((decimal){value}) - ((decimal)PRE_{value}) < 0 ? 0 : (((decimal){value}) - ((decimal)PRE_{value})))";
		});
	}

	private string ReplaceExpression_PREVALUE_Function(string expression)
	{
		return new Regex("PREVALUE\\(\\s*([\\w\\d_]+)\\s*\\)").Replace(expression, (Match match) =>
		{
			string value = match.Groups[1].Value;
			return "PRE_" + value;
		});
	}

	private string ReplaceExpression_ChangeFunction(string expression)
	{
		return new Regex("Change\\(\\s*(.*?)\\s*,\\s*(.*?)\\s*\\)").Replace(expression, (Match match) =>
		{
			string value = match.Groups[1].Value;
			string value2 = match.Groups[2].Value;
			return $"{value} - PRE_{value} >= 0 ? {value} - PRE_{value} : ({value} - PRE_{value})+ {value2}";
		});
	}

	private string GetPreVariableName(string varName)
	{
		return "PRE_" + varName;
	}

	public void Start()
	{
		_shareCache.ApplicationCahceKey(Config.LastValueShareKey);
	}

	public void Stop()
	{
		_shareCache.ReleaseCahceKey(Config.LastValueShareKey);
	}
}
