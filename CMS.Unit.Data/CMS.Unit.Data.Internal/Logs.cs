using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Tracing;
using Diagnostics.Generator.Core.Annotations;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Data.Internal;

[MapToEventSource(typeof(DataEventSource))]
[MapToActivity(typeof(DataActivity), WithEventSourceCall = true, GenerateWithLog = true)]
internal static class Logs
{
	internal static class Keyworks
	{
		public const EventKeywords Business = (EventKeywords)1L;
	}

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	private readonly struct __ImportCsvStartStruct(string? tableName, string? csvFile) : IReadOnlyList<KeyValuePair<string, object?>>, IEnumerable<KeyValuePair<string, object?>>, IEnumerable, IReadOnlyCollection<KeyValuePair<string, object?>>
	{
		private readonly string? _tableName = tableName;

		private readonly string? _csvFile = csvFile;

		public static readonly Func<__ImportCsvStartStruct, Exception?, string> Format = (__ImportCsvStartStruct state, Exception? ex) => state.ToString();

		public int Count => 3;

		public KeyValuePair<string, object?> this[int index] => index switch
		{
			0 => new KeyValuePair<string, object>("tableName", _tableName), 
			1 => new KeyValuePair<string, object>("csvFile", _csvFile), 
			2 => new KeyValuePair<string, object>("{OriginalFormat}", "Begin import {csvFile} to table {tableName}"), 
			_ => throw new IndexOutOfRangeException("index"), 
		};

		public override string ToString()
		{
			string csvFile = _csvFile;
			string tableName = _tableName;
			return "Begin import " + csvFile + " to table " + tableName;
		}

		public IEnumerator<KeyValuePair<string, object?>> GetEnumerator()
		{
			for (int i = 0; i < 3; i++)
			{
				yield return this[i];
			}
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, string?, Exception?> __ExportCsvStartCallback = LoggerMessage.Define<string>(LogLevel.Information, new EventId(1, "ExportCsvStart"), "Start to export business table {tableName} to csv", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, string?, Exception?> __ExportCsvFailCallback = LoggerMessage.Define<string>(LogLevel.Error, new EventId(2, "ExportCsvFail"), "Fail to export business table {tableName} to csv", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, string?, Exception?> __ExportCsvTableNotFoundCallback = LoggerMessage.Define<string>(LogLevel.Warning, new EventId(3, "ExportCsvTableNotFound"), "Fail to export business table {tableName} to csv, because table not found", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, string, Exception?> __ExportCsvExecutingSqlCallback = LoggerMessage.Define<string>(LogLevel.Information, new EventId(4, "ExportCsvExecutingSql"), "Start to export bussiness, sql is {sql}", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, string?, int, Exception?> __ExportCsvDoneCallback = LoggerMessage.Define<string, int>(LogLevel.Information, new EventId(5, "ExportCsvDone"), "Succeed to export bussiness {tableName}, data count {count}", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, string?, Exception?> __ImportCsvTableNotFoundCallback = LoggerMessage.Define<string>(LogLevel.Warning, new EventId(101, "ImportCsvTableNotFound"), "Import csv but the table {tableName} not found", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, Exception?> __ImportCsvFileNoDataCallback = LoggerMessage.Define(LogLevel.Warning, new EventId(102, "ImportCsvFileNoData"), "Import csv but the csv file no data", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, int, int, Exception?> __ImportCsvColumnNotMatchCallback = LoggerMessage.Define<int, int>(LogLevel.Warning, new EventId(103, "ImportCsvColumnNotMatch"), "Import csv but the column not match {tableColumn} != {csvColumn}", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, int, Exception?> __ImportCsvCommitedCallback = LoggerMessage.Define<int>(LogLevel.Information, new EventId(104, "ImportCsvCommited"), "Import csv commit {count} inserted", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, Exception?> __ImportCsvFailCallback = LoggerMessage.Define(LogLevel.Information, new EventId(105, "ImportCsvFail"), "Import csv fail", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, string, Exception?> __ImportCsvFailWithSqlCallback = LoggerMessage.Define<string>(LogLevel.Warning, new EventId(106, "ImportCsvFailWithSql"), "Import csv fail with sql generate fail {sql}", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, string, Exception?> __QueryReadFromSqlCallback = LoggerMessage.Define<string>(LogLevel.Information, new EventId(200, "QueryReadFromSql"), "Query read from sql {sql}", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, int, Exception?> __QueryGotDataCallback = LoggerMessage.Define<int>(LogLevel.Information, new EventId(201, "QueryGotData"), "Query read got count {count}", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, Exception?> __QueryFailCallback = LoggerMessage.Define(LogLevel.Error, new EventId(202, "QueryFail"), "Query read fail", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, Exception?> __ExecuteModifyFailCallback = LoggerMessage.Define(LogLevel.Error, new EventId(300, "ExecuteModifyFail"), "Delete business fail", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, int, Exception?> __ExecuteModifyDoneCallback = LoggerMessage.Define<int>(LogLevel.Information, new EventId(301, "ExecuteModifyDone"), "Execute modify done, affect {count}", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, string, Exception?> __ExecuteModifyDeleteSqlCallback = LoggerMessage.Define<string>(LogLevel.Information, new EventId(302, "ExecuteModifyDeleteSql"), "Execute delete modify with sql {sql}", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, string, Exception?> __ExecuteModifyUpdateSqlCallback = LoggerMessage.Define<string>(LogLevel.Information, new EventId(303, "ExecuteModifyUpdateSql"), "Execute update modify with sql {sql}", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, string, Exception?> __ExecuteModifyInsertSqlCallback = LoggerMessage.Define<string>(LogLevel.Information, new EventId(304, "ExecuteModifyInsertSql"), "Execute insert modify with sql {sql}", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, string, Exception?> __ExecuteModifyTableNotFoundCallback = LoggerMessage.Define<string>(LogLevel.Warning, new EventId(305, "ExecuteModifyTableNotFound"), "Execute insert modify table {tableName} not found", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, string, string, Exception?> __ExecuteModifyTableColumnNotFoundCallback = LoggerMessage.Define<string, string>(LogLevel.Warning, new EventId(306, "ExecuteModifyTableColumnNotFound"), "Execute insert modify table {tableName} column {column} not found", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, string, Exception?> __UpdateTableNotFoundCallback = LoggerMessage.Define<string>(LogLevel.Error, new EventId(400, "UpdateTableNotFound"), "Update table {tableName} not found", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, string, string, Exception?> __UpdateTableColumnNotFoundCallback = LoggerMessage.Define<string, string>(LogLevel.Error, new EventId(401, "UpdateTableColumnNotFound"), "Update table {tableName} column {column} not found", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, Exception?> __UpdateTableFailCallback = LoggerMessage.Define(LogLevel.Error, new EventId(402, "UpdateTableFail"), "Update table fail", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, string, Exception?> __UpdateTableWithSqlCallback = LoggerMessage.Define<string>(LogLevel.Information, new EventId(403, "UpdateTableWithSql"), "Update table with sql {sql}", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, int, Exception?> __UpdateTableDoneCallback = LoggerMessage.Define<int>(LogLevel.Information, new EventId(404, "UpdateTableDone"), "Update table done, affect {affect}", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, string, Exception?> __DeleteTableNotFoundCallback = LoggerMessage.Define<string>(LogLevel.Error, new EventId(500, "DeleteTableNotFound"), "Delete table {tableName} not found", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, Exception?> __DeleteTableFailCallback = LoggerMessage.Define(LogLevel.Error, new EventId(502, "DeleteTableFail"), "Delete table fail", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, string, Exception?> __DeleteTableWithQuerySqlCallback = LoggerMessage.Define<string>(LogLevel.Information, new EventId(503, "DeleteTableWithQuerySql"), "Delete table with query sql {sql}", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, int, Exception?> __DeleteTableFoundDataCallback = LoggerMessage.Define<int>(LogLevel.Information, new EventId(504, "DeleteTableFoundData"), "Delete table found, found will delete data {count}", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, string, Exception?> __DeleteTableExecutingDeleteCallback = LoggerMessage.Define<string>(LogLevel.Information, new EventId(505, "DeleteTableExecutingDelete"), "Delete table found, executing delete sql {sql}", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, Exception?> __DeleteTableDoneCallback = LoggerMessage.Define(LogLevel.Information, new EventId(510, "DeleteTableDone"), "Delete table done", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, string, Exception?> __GetDataStartWithSqlCallback = LoggerMessage.Define<string>(LogLevel.Information, new EventId(600, "GetDataStartWithSql"), "Get data with sql {sql}", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, Exception?> __GetDataNoDataCallback = LoggerMessage.Define(LogLevel.Information, new EventId(601, "GetDataNoData"), "Get data no data", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, int, Exception?> __GetDataDoneCallback = LoggerMessage.Define<int>(LogLevel.Information, new EventId(602, "GetDataDone"), "Get data done, result has {count}", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, string, Exception?> __IsDuplicateWithSqlCallback = LoggerMessage.Define<string>(LogLevel.Information, new EventId(700, "IsDuplicateWithSql"), "Is duplicate with sql {sql}", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, bool, Exception?> __IsDuplicateResultCallback = LoggerMessage.Define<bool>(LogLevel.Information, new EventId(701, "IsDuplicateResult"), "Is duplicate result {exists}", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, Exception?> __IsDuplicateFailCallback = LoggerMessage.Define(LogLevel.Error, new EventId(702, "IsDuplicateFail"), "Is duplicate fail", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, string, Exception?> __IsDuplicateTableNotFoundCallback = LoggerMessage.Define<string>(LogLevel.Warning, new EventId(703, "IsDuplicateTableNotFound"), "Is duplicate table {tableName} not found", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	private static readonly Action<ILogger, string, string, Exception?> __IsDuplicateTableColumnNotFoundCallback = LoggerMessage.Define<string, string>(LogLevel.Warning, new EventId(704, "IsDuplicateTableColumnNotFound"), "Is duplicate table column {tableName}.{column} not found", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[Event(1, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void ExportCsvStart(ILogger logger, string? tableName)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__ExportCsvStartCallback(logger, tableName, null);
		}
	}

	[Event(2, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void ExportCsvFail(ILogger logger, string? tableName, Exception exception)
	{
		if (logger.IsEnabled(LogLevel.Error))
		{
			__ExportCsvFailCallback(logger, tableName, exception);
		}
	}

	[Event(3, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void ExportCsvTableNotFound(ILogger logger, string? tableName)
	{
		if (logger.IsEnabled(LogLevel.Warning))
		{
			__ExportCsvTableNotFoundCallback(logger, tableName, null);
		}
	}

	[Event(4, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void ExportCsvExecutingSql(ILogger logger, string sql)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__ExportCsvExecutingSqlCallback(logger, sql, null);
		}
	}

	[Event(5, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void ExportCsvDone(ILogger logger, string? tableName, int count)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__ExportCsvDoneCallback(logger, tableName, count, null);
		}
	}

	[Event(100, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void ImportCsvStart(ILogger logger, string? tableName, string? csvFile)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			logger.Log(LogLevel.Information, new EventId(100, "ImportCsvStart"), new __ImportCsvStartStruct(tableName, csvFile), null, __ImportCsvStartStruct.Format);
		}
	}

	[Event(101, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void ImportCsvTableNotFound(ILogger logger, string? tableName)
	{
		if (logger.IsEnabled(LogLevel.Warning))
		{
			__ImportCsvTableNotFoundCallback(logger, tableName, null);
		}
	}

	[Event(102, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void ImportCsvFileNoData(ILogger logger)
	{
		if (logger.IsEnabled(LogLevel.Warning))
		{
			__ImportCsvFileNoDataCallback(logger, null);
		}
	}

	[Event(103, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void ImportCsvColumnNotMatch(ILogger logger, int tableColumn, int csvColumn)
	{
		if (logger.IsEnabled(LogLevel.Warning))
		{
			__ImportCsvColumnNotMatchCallback(logger, tableColumn, csvColumn, null);
		}
	}

	[Event(104, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void ImportCsvCommited(ILogger logger, int count)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__ImportCsvCommitedCallback(logger, count, null);
		}
	}

	[Event(105, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void ImportCsvFail(ILogger logger, Exception ex)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__ImportCsvFailCallback(logger, ex);
		}
	}

	[Event(106, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void ImportCsvFailWithSql(ILogger logger, string sql)
	{
		if (logger.IsEnabled(LogLevel.Warning))
		{
			__ImportCsvFailWithSqlCallback(logger, sql, null);
		}
	}

	[Event(200, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void QueryReadFromSql(ILogger logger, string sql)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__QueryReadFromSqlCallback(logger, sql, null);
		}
	}

	[Event(201, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void QueryGotData(ILogger logger, int count)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__QueryGotDataCallback(logger, count, null);
		}
	}

	[Event(202, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void QueryFail(ILogger logger, Exception ex)
	{
		if (logger.IsEnabled(LogLevel.Error))
		{
			__QueryFailCallback(logger, ex);
		}
	}

	[Event(300, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void ExecuteModifyFail(ILogger logger, Exception ex)
	{
		if (logger.IsEnabled(LogLevel.Error))
		{
			__ExecuteModifyFailCallback(logger, ex);
		}
	}

	[Event(301, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void ExecuteModifyDone(ILogger logger, int count)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__ExecuteModifyDoneCallback(logger, count, null);
		}
	}

	[Event(302, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void ExecuteModifyDeleteSql(ILogger logger, string sql)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__ExecuteModifyDeleteSqlCallback(logger, sql, null);
		}
	}

	[Event(303, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void ExecuteModifyUpdateSql(ILogger logger, string sql)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__ExecuteModifyUpdateSqlCallback(logger, sql, null);
		}
	}

	[Event(304, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void ExecuteModifyInsertSql(ILogger logger, string sql)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__ExecuteModifyInsertSqlCallback(logger, sql, null);
		}
	}

	[Event(305, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void ExecuteModifyTableNotFound(ILogger logger, string tableName)
	{
		if (logger.IsEnabled(LogLevel.Warning))
		{
			__ExecuteModifyTableNotFoundCallback(logger, tableName, null);
		}
	}

	[Event(306, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void ExecuteModifyTableColumnNotFound(ILogger logger, string tableName, string column)
	{
		if (logger.IsEnabled(LogLevel.Warning))
		{
			__ExecuteModifyTableColumnNotFoundCallback(logger, tableName, column, null);
		}
	}

	[Event(400, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void UpdateTableNotFound(ILogger logger, string tableName)
	{
		if (logger.IsEnabled(LogLevel.Error))
		{
			__UpdateTableNotFoundCallback(logger, tableName, null);
		}
	}

	[Event(401, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void UpdateTableColumnNotFound(ILogger logger, string tableName, string column)
	{
		if (logger.IsEnabled(LogLevel.Error))
		{
			__UpdateTableColumnNotFoundCallback(logger, tableName, column, null);
		}
	}

	[Event(402, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void UpdateTableFail(ILogger logger, Exception exception)
	{
		if (logger.IsEnabled(LogLevel.Error))
		{
			__UpdateTableFailCallback(logger, exception);
		}
	}

	[Event(403, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void UpdateTableWithSql(ILogger logger, string sql)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__UpdateTableWithSqlCallback(logger, sql, null);
		}
	}

	[Event(404, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void UpdateTableDone(ILogger logger, int affect)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__UpdateTableDoneCallback(logger, affect, null);
		}
	}

	[Event(500, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void DeleteTableNotFound(ILogger logger, string tableName)
	{
		if (logger.IsEnabled(LogLevel.Error))
		{
			__DeleteTableNotFoundCallback(logger, tableName, null);
		}
	}

	[Event(502, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void DeleteTableFail(ILogger logger, Exception exception)
	{
		if (logger.IsEnabled(LogLevel.Error))
		{
			__DeleteTableFailCallback(logger, exception);
		}
	}

	[Event(503, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void DeleteTableWithQuerySql(ILogger logger, string sql)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__DeleteTableWithQuerySqlCallback(logger, sql, null);
		}
	}

	[Event(504, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void DeleteTableFoundData(ILogger logger, int count)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__DeleteTableFoundDataCallback(logger, count, null);
		}
	}

	[Event(505, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void DeleteTableExecutingDelete(ILogger logger, string sql)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__DeleteTableExecutingDeleteCallback(logger, sql, null);
		}
	}

	[Event(510, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void DeleteTableDone(ILogger logger)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__DeleteTableDoneCallback(logger, null);
		}
	}

	[Event(600, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void GetDataStartWithSql(ILogger logger, string sql)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__GetDataStartWithSqlCallback(logger, sql, null);
		}
	}

	[Event(601, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void GetDataNoData(ILogger logger)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__GetDataNoDataCallback(logger, null);
		}
	}

	[Event(602, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void GetDataDone(ILogger logger, int count)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__GetDataDoneCallback(logger, count, null);
		}
	}

	[Event(700, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void IsDuplicateWithSql(ILogger logger, string sql)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__IsDuplicateWithSqlCallback(logger, sql, null);
		}
	}

	[Event(701, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void IsDuplicateResult(ILogger logger, bool exists)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__IsDuplicateResultCallback(logger, exists, null);
		}
	}

	[Event(702, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void IsDuplicateFail(ILogger logger, Exception ex)
	{
		if (logger.IsEnabled(LogLevel.Error))
		{
			__IsDuplicateFailCallback(logger, ex);
		}
	}

	[Event(703, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void IsDuplicateTableNotFound(ILogger logger, string tableName)
	{
		if (logger.IsEnabled(LogLevel.Warning))
		{
			__IsDuplicateTableNotFoundCallback(logger, tableName, null);
		}
	}

	[Event(704, Keywords = (EventKeywords)1L)]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "8.0.12.6609")]
	public static void IsDuplicateTableColumnNotFound(ILogger logger, string tableName, string column)
	{
		if (logger.IsEnabled(LogLevel.Warning))
		{
			__IsDuplicateTableColumnNotFoundCallback(logger, tableName, column, null);
		}
	}
}
