using System;
using System.Diagnostics.Tracing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Diagnostics.Generator.Core.Annotations;

namespace CMS.Unit.Data.Internal;

[EventSource(Name = "cms.data")]
[EventSourceGenerate(GenerateSingleton = true)]
internal class DataEventSource : EventSource
{
	public const string EventName = "cms.data";

	[EventSourceAccesstorInstance]
	public static readonly DataEventSource Instance = new DataEventSource();

	[Event(1, Keywords = (EventKeywords)1L, Level = EventLevel.Informational, Message = "Start to export business table {tableName} to csv")]
	public unsafe void ExportCsvStart(string? tableName)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((tableName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tableName)))),
			Size = ((tableName != null) ? checked((tableName.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(1, null, 1, ptr);
	}

	[Event(2, Keywords = (EventKeywords)1L, Level = EventLevel.Error, Message = "Fail to export business table {tableName} to csv")]
	public unsafe void ExportCsvFail(string? tableName, string? exception)
	{
		EventData* ptr = stackalloc EventData[2];
		*ptr = new EventData
		{
			DataPointer = ((tableName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tableName)))),
			Size = ((tableName != null) ? checked((tableName.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((exception == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(exception)))),
			Size = ((exception != null) ? checked((exception.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(2, null, 2, ptr);
	}

	[Event(3, Keywords = (EventKeywords)1L, Level = EventLevel.Warning, Message = "Fail to export business table {tableName} to csv, because table not found")]
	public unsafe void ExportCsvTableNotFound(string? tableName)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((tableName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tableName)))),
			Size = ((tableName != null) ? checked((tableName.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(3, null, 1, ptr);
	}

	[Event(4, Keywords = (EventKeywords)1L, Level = EventLevel.Informational, Message = "Start to export bussiness, sql is {sql}")]
	public unsafe void ExportCsvExecutingSql(string sql)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((sql == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sql)))),
			Size = ((sql != null) ? checked((sql.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(4, null, 1, ptr);
	}

	[Event(5, Keywords = (EventKeywords)1L, Level = EventLevel.Informational, Message = "Succeed to export bussiness {tableName}, data count {count}")]
	public unsafe void ExportCsvDone(string? tableName, int count)
	{
		EventData* ptr = stackalloc EventData[2];
		*ptr = new EventData
		{
			DataPointer = ((tableName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tableName)))),
			Size = ((tableName != null) ? checked((tableName.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = (nint)(&count),
			Size = 4
		};
		WriteEventWithRelatedActivityIdCore(5, null, 2, ptr);
	}

	[Event(100, Keywords = (EventKeywords)1L, Level = EventLevel.Informational, Message = "Begin import {csvFile} to table {tableName}")]
	public unsafe void ImportCsvStart(string? tableName, string? csvFile)
	{
		EventData* ptr = stackalloc EventData[2];
		*ptr = new EventData
		{
			DataPointer = ((tableName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tableName)))),
			Size = ((tableName != null) ? checked((tableName.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((csvFile == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(csvFile)))),
			Size = ((csvFile != null) ? checked((csvFile.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(100, null, 2, ptr);
	}

	[Event(101, Keywords = (EventKeywords)1L, Level = EventLevel.Warning, Message = "Import csv but the table {tableName} not found")]
	public unsafe void ImportCsvTableNotFound(string? tableName)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((tableName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tableName)))),
			Size = ((tableName != null) ? checked((tableName.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(101, null, 1, ptr);
	}

	[Event(102, Keywords = (EventKeywords)1L, Level = EventLevel.Warning, Message = "Import csv but the csv file no data")]
	public void ImportCsvFileNoData()
	{
		WriteEvent(102);
	}

	[Event(103, Keywords = (EventKeywords)1L, Level = EventLevel.Warning, Message = "Import csv but the column not match {tableColumn} != {csvColumn}")]
	public unsafe void ImportCsvColumnNotMatch(int tableColumn, int csvColumn)
	{
		EventData* ptr = stackalloc EventData[2];
		*ptr = new EventData
		{
			DataPointer = (nint)(&tableColumn),
			Size = 4
		};
		ptr[1] = new EventData
		{
			DataPointer = (nint)(&csvColumn),
			Size = 4
		};
		WriteEventWithRelatedActivityIdCore(103, null, 2, ptr);
	}

	[Event(104, Keywords = (EventKeywords)1L, Level = EventLevel.Informational, Message = "Import csv commit {count} inserted")]
	public unsafe void ImportCsvCommited(int count)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = (nint)(&count),
			Size = 4
		};
		WriteEventWithRelatedActivityIdCore(104, null, 1, ptr);
	}

	[Event(105, Keywords = (EventKeywords)1L, Level = EventLevel.Informational, Message = "Import csv fail")]
	public unsafe void ImportCsvFail(string? ex)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((ex == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(ex)))),
			Size = ((ex != null) ? checked((ex.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(105, null, 1, ptr);
	}

	[Event(106, Keywords = (EventKeywords)1L, Level = EventLevel.Warning, Message = "Import csv fail with sql generate fail {sql}")]
	public unsafe void ImportCsvFailWithSql(string sql)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((sql == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sql)))),
			Size = ((sql != null) ? checked((sql.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(106, null, 1, ptr);
	}

	[Event(200, Keywords = (EventKeywords)1L, Level = EventLevel.Informational, Message = "Query read from sql {sql}")]
	public unsafe void QueryReadFromSql(string sql)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((sql == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sql)))),
			Size = ((sql != null) ? checked((sql.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(200, null, 1, ptr);
	}

	[Event(201, Keywords = (EventKeywords)1L, Level = EventLevel.Informational, Message = "Query read got count {count}")]
	public unsafe void QueryGotData(int count)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = (nint)(&count),
			Size = 4
		};
		WriteEventWithRelatedActivityIdCore(201, null, 1, ptr);
	}

	[Event(202, Keywords = (EventKeywords)1L, Level = EventLevel.Error, Message = "Query read fail")]
	public unsafe void QueryFail(string? ex)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((ex == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(ex)))),
			Size = ((ex != null) ? checked((ex.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(202, null, 1, ptr);
	}

	[Event(300, Keywords = (EventKeywords)1L, Level = EventLevel.Error, Message = "Delete business fail")]
	public unsafe void ExecuteModifyFail(string? ex)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((ex == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(ex)))),
			Size = ((ex != null) ? checked((ex.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(300, null, 1, ptr);
	}

	[Event(301, Keywords = (EventKeywords)1L, Level = EventLevel.Informational, Message = "Execute modify done, affect {count}")]
	public unsafe void ExecuteModifyDone(int count)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = (nint)(&count),
			Size = 4
		};
		WriteEventWithRelatedActivityIdCore(301, null, 1, ptr);
	}

	[Event(302, Keywords = (EventKeywords)1L, Level = EventLevel.Informational, Message = "Execute delete modify with sql {sql}")]
	public unsafe void ExecuteModifyDeleteSql(string sql)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((sql == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sql)))),
			Size = ((sql != null) ? checked((sql.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(302, null, 1, ptr);
	}

	[Event(303, Keywords = (EventKeywords)1L, Level = EventLevel.Informational, Message = "Execute update modify with sql {sql}")]
	public unsafe void ExecuteModifyUpdateSql(string sql)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((sql == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sql)))),
			Size = ((sql != null) ? checked((sql.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(303, null, 1, ptr);
	}

	[Event(304, Keywords = (EventKeywords)1L, Level = EventLevel.Informational, Message = "Execute insert modify with sql {sql}")]
	public unsafe void ExecuteModifyInsertSql(string sql)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((sql == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sql)))),
			Size = ((sql != null) ? checked((sql.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(304, null, 1, ptr);
	}

	[Event(305, Keywords = (EventKeywords)1L, Level = EventLevel.Warning, Message = "Execute insert modify table {tableName} not found")]
	public unsafe void ExecuteModifyTableNotFound(string tableName)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((tableName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tableName)))),
			Size = ((tableName != null) ? checked((tableName.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(305, null, 1, ptr);
	}

	[Event(306, Keywords = (EventKeywords)1L, Level = EventLevel.Warning, Message = "Execute insert modify table {tableName} column {column} not found")]
	public unsafe void ExecuteModifyTableColumnNotFound(string tableName, string column)
	{
		EventData* ptr = stackalloc EventData[2];
		*ptr = new EventData
		{
			DataPointer = ((tableName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tableName)))),
			Size = ((tableName != null) ? checked((tableName.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((column == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(column)))),
			Size = ((column != null) ? checked((column.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(306, null, 2, ptr);
	}

	[Event(400, Keywords = (EventKeywords)1L, Level = EventLevel.Error, Message = "Update table {tableName} not found")]
	public unsafe void UpdateTableNotFound(string tableName)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((tableName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tableName)))),
			Size = ((tableName != null) ? checked((tableName.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(400, null, 1, ptr);
	}

	[Event(401, Keywords = (EventKeywords)1L, Level = EventLevel.Error, Message = "Update table {tableName} column {column} not found")]
	public unsafe void UpdateTableColumnNotFound(string tableName, string column)
	{
		EventData* ptr = stackalloc EventData[2];
		*ptr = new EventData
		{
			DataPointer = ((tableName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tableName)))),
			Size = ((tableName != null) ? checked((tableName.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((column == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(column)))),
			Size = ((column != null) ? checked((column.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(401, null, 2, ptr);
	}

	[Event(402, Keywords = (EventKeywords)1L, Level = EventLevel.Error, Message = "Update table fail")]
	public unsafe void UpdateTableFail(string? exception)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((exception == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(exception)))),
			Size = ((exception != null) ? checked((exception.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(402, null, 1, ptr);
	}

	[Event(403, Keywords = (EventKeywords)1L, Level = EventLevel.Informational, Message = "Update table with sql {sql}")]
	public unsafe void UpdateTableWithSql(string sql)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((sql == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sql)))),
			Size = ((sql != null) ? checked((sql.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(403, null, 1, ptr);
	}

	[Event(404, Keywords = (EventKeywords)1L, Level = EventLevel.Informational, Message = "Update table done, affect {affect}")]
	public unsafe void UpdateTableDone(int affect)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = (nint)(&affect),
			Size = 4
		};
		WriteEventWithRelatedActivityIdCore(404, null, 1, ptr);
	}

	[Event(500, Keywords = (EventKeywords)1L, Level = EventLevel.Error, Message = "Delete table {tableName} not found")]
	public unsafe void DeleteTableNotFound(string tableName)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((tableName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tableName)))),
			Size = ((tableName != null) ? checked((tableName.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(500, null, 1, ptr);
	}

	[Event(502, Keywords = (EventKeywords)1L, Level = EventLevel.Error, Message = "Delete table fail")]
	public unsafe void DeleteTableFail(string? exception)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((exception == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(exception)))),
			Size = ((exception != null) ? checked((exception.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(502, null, 1, ptr);
	}

	[Event(503, Keywords = (EventKeywords)1L, Level = EventLevel.Informational, Message = "Delete table with query sql {sql}")]
	public unsafe void DeleteTableWithQuerySql(string sql)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((sql == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sql)))),
			Size = ((sql != null) ? checked((sql.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(503, null, 1, ptr);
	}

	[Event(504, Keywords = (EventKeywords)1L, Level = EventLevel.Informational, Message = "Delete table found, found will delete data {count}")]
	public unsafe void DeleteTableFoundData(int count)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = (nint)(&count),
			Size = 4
		};
		WriteEventWithRelatedActivityIdCore(504, null, 1, ptr);
	}

	[Event(505, Keywords = (EventKeywords)1L, Level = EventLevel.Informational, Message = "Delete table found, executing delete sql {sql}")]
	public unsafe void DeleteTableExecutingDelete(string sql)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((sql == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sql)))),
			Size = ((sql != null) ? checked((sql.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(505, null, 1, ptr);
	}

	[Event(510, Keywords = (EventKeywords)1L, Level = EventLevel.Informational, Message = "Delete table done")]
	public void DeleteTableDone()
	{
		WriteEvent(510);
	}

	[Event(600, Keywords = (EventKeywords)1L, Level = EventLevel.Informational, Message = "Get data with sql {sql}")]
	public unsafe void GetDataStartWithSql(string sql)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((sql == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sql)))),
			Size = ((sql != null) ? checked((sql.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(600, null, 1, ptr);
	}

	[Event(601, Keywords = (EventKeywords)1L, Level = EventLevel.Informational, Message = "Get data no data")]
	public void GetDataNoData()
	{
		WriteEvent(601);
	}

	[Event(602, Keywords = (EventKeywords)1L, Level = EventLevel.Informational, Message = "Get data done, result has {count}")]
	public unsafe void GetDataDone(int count)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = (nint)(&count),
			Size = 4
		};
		WriteEventWithRelatedActivityIdCore(602, null, 1, ptr);
	}

	[Event(700, Keywords = (EventKeywords)1L, Level = EventLevel.Informational, Message = "Is duplicate with sql {sql}")]
	public unsafe void IsDuplicateWithSql(string sql)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((sql == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sql)))),
			Size = ((sql != null) ? checked((sql.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(700, null, 1, ptr);
	}

	[Event(701, Keywords = (EventKeywords)1L, Level = EventLevel.Informational, Message = "Is duplicate result {exists}")]
	public unsafe void IsDuplicateResult(bool exists)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = (nint)(&exists),
			Size = 1
		};
		WriteEventWithRelatedActivityIdCore(701, null, 1, ptr);
	}

	[Event(702, Keywords = (EventKeywords)1L, Level = EventLevel.Error, Message = "Is duplicate fail")]
	public unsafe void IsDuplicateFail(string? ex)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((ex == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(ex)))),
			Size = ((ex != null) ? checked((ex.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(702, null, 1, ptr);
	}

	[Event(703, Keywords = (EventKeywords)1L, Level = EventLevel.Warning, Message = "Is duplicate table {tableName} not found")]
	public unsafe void IsDuplicateTableNotFound(string tableName)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((tableName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tableName)))),
			Size = ((tableName != null) ? checked((tableName.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(703, null, 1, ptr);
	}

	[Event(704, Keywords = (EventKeywords)1L, Level = EventLevel.Warning, Message = "Is duplicate table column {tableName}.{column} not found")]
	public unsafe void IsDuplicateTableColumnNotFound(string tableName, string column)
	{
		EventData* ptr = stackalloc EventData[2];
		*ptr = new EventData
		{
			DataPointer = ((tableName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tableName)))),
			Size = ((tableName != null) ? checked((tableName.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((column == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(column)))),
			Size = ((column != null) ? checked((column.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(704, null, 2, ptr);
	}
}
