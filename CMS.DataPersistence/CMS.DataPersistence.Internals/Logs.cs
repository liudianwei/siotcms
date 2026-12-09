using System;
using System.CodeDom.Compiler;
using System.Data;
using System.Diagnostics.Tracing;
using Diagnostics.Generator.Core.Annotations;
using Microsoft.Extensions.Logging;

namespace CMS.DataPersistence.Internals;

[MapToEventSource(typeof(DataPerisistenceEventSource))]
[MapToActivity(typeof(DataPerisistenceActivity), WithEventSourceCall = true, GenerateWithLog = true)]
internal static class Logs
{
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.9.3103")]
	private static readonly Action<ILogger, string, string, Exception?> __CompiledQueryStringCallback = LoggerMessage.Define<string, string>(LogLevel.Information, new EventId(1, "CompiledQueryString"), "Compiled query sql with, sql {sql}, args {args}", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.9.3103")]
	private static readonly Action<ILogger, string, ConnectionState, Exception?> __StartExecuteCallback = LoggerMessage.Define<string, ConnectionState>(LogLevel.Information, new EventId(2, "StartExecute"), "Start execute for database {databaseName} connection state {state}", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.9.3103")]
	private static readonly Action<ILogger, Exception?> __ExecuteFailCallback = LoggerMessage.Define(LogLevel.Error, new EventId(3, "ExecuteFail"), "Execute fail", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.9.3103")]
	private static readonly Action<ILogger, int, Exception?> __QueryExportToDataSetDoneCallback = LoggerMessage.Define<int>(LogLevel.Information, new EventId(100, "QueryExportToDataSetDone"), "Query export to dataSet done, with {row} row", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.9.3103")]
	private static readonly Action<ILogger, string?, Exception?> __QueryConvertStartCallback = LoggerMessage.Define<string>(LogLevel.Information, new EventId(200, "QueryConvertStart"), "Query convert use converter {converter}", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.9.3103")]
	private static readonly Action<ILogger, Exception?> __QueryConvertFailCallback = LoggerMessage.Define(LogLevel.Error, new EventId(201, "QueryConvertFail"), "Query convert fail", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.9.3103")]
	private static readonly Action<ILogger, int, Exception?> __KataCountResultCallback = LoggerMessage.Define<int>(LogLevel.Information, new EventId(301, "KataCountResult"), "Kata count result {count}", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[Event(1)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.9.3103")]
	public static void CompiledQueryString(ILogger logger, string sql, string args)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__CompiledQueryStringCallback(logger, sql, args, null);
		}
	}

	[Event(2)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.9.3103")]
	public static void StartExecute(ILogger logger, string databaseName, ConnectionState state)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__StartExecuteCallback(logger, databaseName, state, null);
		}
	}

	[Event(3)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.9.3103")]
	public static void ExecuteFail(ILogger logger, Exception ex)
	{
		if (logger.IsEnabled(LogLevel.Error))
		{
			__ExecuteFailCallback(logger, ex);
		}
	}

	[Event(100)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.9.3103")]
	public static void QueryExportToDataSetDone(ILogger logger, int row)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__QueryExportToDataSetDoneCallback(logger, row, null);
		}
	}

	[Event(200)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.9.3103")]
	public static void QueryConvertStart(ILogger logger, string? converter)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__QueryConvertStartCallback(logger, converter, null);
		}
	}

	[Event(201)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.9.3103")]
	public static void QueryConvertFail(ILogger logger, Exception ex)
	{
		if (logger.IsEnabled(LogLevel.Error))
		{
			__QueryConvertFailCallback(logger, ex);
		}
	}

	[Event(301)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.9.3103")]
	public static void KataCountResult(ILogger logger, int count)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__KataCountResultCallback(logger, count, null);
		}
	}
}
