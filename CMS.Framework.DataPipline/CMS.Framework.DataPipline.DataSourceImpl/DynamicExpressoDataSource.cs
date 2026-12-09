using System;
using System.Globalization;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.DataProcessingUnitImpl;
using DynamicExpresso;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.DataPipline.DataSourceImpl;

public abstract class DynamicExpressoDataSource<T> : DataSourceBase<T> where T : IDataSourceConfig
{
	private readonly ILogger _logger;

	protected readonly Interpreter _interpreter;

	protected DynamicExpressoDataSource(T config, PubSubClient pubSubClient, ILogger<DynamicExpressoDataSource<T>> logger)
		: base(config, pubSubClient)
	{
		_logger = logger ?? throw new ArgumentNullException("logger");
		_interpreter = new Interpreter();
		_interpreter.SetVariable("this", new ProcessingMethods());
		_interpreter.SetDefaultNumberType(DefaultNumberType.Decimal);
	}

	protected void SetExpressionVariable(string name, object? value)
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
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "Execute expression failed");
			return null;
		}
	}

	protected object? ExecuteExpressionForObject(string expression)
	{
		try
		{
			return _interpreter.Eval(expression);
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "Execute expression for object failed");
			return null;
		}
	}
}
