using System;
using System.Data;
using System.Diagnostics.Tracing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Diagnostics.Generator.Core.Annotations;

namespace CMS.DataPersistence.Internals;

[EventSource(Name = "cms.dataperisistence")]
[EventSourceGenerate(GenerateSingleton = true)]
internal class DataPerisistenceEventSource : EventSource
{
	public const string EventName = "cms.dataperisistence";

	[EventSourceAccesstorInstance]
	public static readonly DataPerisistenceEventSource Instance = new DataPerisistenceEventSource();

	[Event(1, Level = EventLevel.Informational, Message = "Compiled query sql with, sql {sql}, args {args}")]
	public unsafe void CompiledQueryString(string sql, string args)
	{
		EventData* ptr = stackalloc EventData[2];
		*ptr = new EventData
		{
			DataPointer = ((sql == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sql)))),
			Size = ((sql != null) ? checked((sql.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((args == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(args)))),
			Size = ((args != null) ? checked((args.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(1, null, 2, ptr);
	}

	[Event(2, Level = EventLevel.Informational, Message = "Start execute for database {databaseName} connection state {state}")]
	public unsafe void StartExecute(string databaseName, ConnectionState state)
	{
		EventData* ptr = stackalloc EventData[2];
		*ptr = new EventData
		{
			DataPointer = ((databaseName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(databaseName)))),
			Size = ((databaseName != null) ? checked((databaseName.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = (nint)(&state),
			Size = 4
		};
		WriteEventWithRelatedActivityIdCore(2, null, 2, ptr);
	}

	[Event(3, Level = EventLevel.Error, Message = "Execute fail")]
	public unsafe void ExecuteFail(string? ex)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((ex == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(ex)))),
			Size = ((ex != null) ? checked((ex.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(3, null, 1, ptr);
	}

	[Event(100, Level = EventLevel.Informational, Message = "Query export to dataSet done, with {row} row")]
	public unsafe void QueryExportToDataSetDone(int row)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = (nint)(&row),
			Size = 4
		};
		WriteEventWithRelatedActivityIdCore(100, null, 1, ptr);
	}

	[Event(200, Level = EventLevel.Informational, Message = "Query convert use converter {converter}")]
	public unsafe void QueryConvertStart(string? converter)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((converter == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(converter)))),
			Size = ((converter != null) ? checked((converter.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(200, null, 1, ptr);
	}

	[Event(201, Level = EventLevel.Error, Message = "Query convert fail")]
	public unsafe void QueryConvertFail(string? ex)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((ex == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(ex)))),
			Size = ((ex != null) ? checked((ex.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(201, null, 1, ptr);
	}

	[Event(301, Level = EventLevel.Informational, Message = "Kata count result {count}")]
	public unsafe void KataCountResult(int count)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = (nint)(&count),
			Size = 4
		};
		WriteEventWithRelatedActivityIdCore(301, null, 1, ptr);
	}
}
