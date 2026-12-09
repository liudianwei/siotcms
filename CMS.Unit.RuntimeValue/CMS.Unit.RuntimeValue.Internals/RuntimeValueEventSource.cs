using System;
using System.Diagnostics.Tracing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.RuntimeValue.Models;
using Diagnostics.Generator.Core;
using Diagnostics.Generator.Core.Annotations;

namespace CMS.Unit.RuntimeValue.Internals;

[EventSource(Name = "CMS.RuntimeValue")]
[EventSourceGenerate(GenerateSingleton = true)]
[MapToActivity(typeof(RuntimeValueActivitySource), GenerateWithLog = true, WithEventSourceCall = true)]
internal class RuntimeValueEventSource : EventSource
{
	public class Keywords
	{
		public const EventKeywords Changed = (EventKeywords)1L;

		public const EventKeywords Read = (EventKeywords)2L;

		public const EventKeywords Write = (EventKeywords)4L;
	}

	public class Tags
	{
		public const EventTags IO = (EventTags)1;

		public const EventTags Inner = (EventTags)2;

		public const EventTags Expression = (EventTags)4;

		public const EventTags IOMapping = (EventTags)8;
	}

	public const string EventName = "CMS.RuntimeValue";

	[Counter("runtime-value-changed-total", CounterTypes.PollingCounter, DisplayName = "Total received")]
	private long totalSend;

	[Counter("runtime-value-changed-pre", CounterTypes.IncrementingPollingCounter, DisplayName = "Received", DisplayRateTimeScaleMs = 1000.0)]
	private long incSend;

	[Counter("runtime-value-write-total", CounterTypes.PollingCounter, DisplayName = "Total write")]
	private long totalWrite;

	[Counter("runtime-value-write-pre", CounterTypes.IncrementingPollingCounter, DisplayName = "Write", DisplayRateTimeScaleMs = 1000.0)]
	private long incWrite;

	[Counter("runtime-value-read-total", CounterTypes.PollingCounter, DisplayName = "Total read")]
	private long totalRead;

	[Counter("runtime-value-read-pre", CounterTypes.IncrementingPollingCounter, DisplayName = "Read", DisplayRateTimeScaleMs = 1000.0)]
	private long incRead;

	[Counter("runtime-value-write-fail", CounterTypes.PollingCounter, DisplayName = "Total write fail")]
	private long totalWriteFail;

	[Counter("runtime-value-read-fail", CounterTypes.PollingCounter, DisplayName = "Total read fail")]
	private long totalReadFail;

	[Counter("runtime-value-read-ex-fail", CounterTypes.PollingCounter, DisplayName = "Total read ex fail")]
	private long totalReadExFail;

	[EventSourceAccesstorInstance]
	public static readonly RuntimeValueEventSource Instance = new RuntimeValueEventSource();

	private PollingCounter? totalSendCounter;

	private IncrementingPollingCounter? incSendCounter;

	private PollingCounter? totalWriteCounter;

	private IncrementingPollingCounter? incWriteCounter;

	private PollingCounter? totalReadCounter;

	private IncrementingPollingCounter? incReadCounter;

	private PollingCounter? totalWriteFailCounter;

	private PollingCounter? totalReadFailCounter;

	private PollingCounter? totalReadExFailCounter;

	[ActivityTag("traceId", "{0}")]
	[Event(1, Keywords = (EventKeywords)1L, Level = EventLevel.Informational)]
	public unsafe void BeginProcessChangeData(string traceId)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(1, null, 1, ptr);
		OnBeginProcessChangeData(traceId);
	}

	[Event(2, Keywords = (EventKeywords)1L, Level = EventLevel.Warning)]
	public unsafe void ProcessChangeDunplicateTraceId([ActivityIgnore] string traceId)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(2, null, 1, ptr);
	}

	[Event(3, Keywords = (EventKeywords)1L, Level = EventLevel.Warning)]
	public unsafe void ProcessChangeRequestCancel([ActivityIgnore] string traceId)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(3, null, 1, ptr);
	}

	[Event(4, Keywords = (EventKeywords)1L, Level = EventLevel.Informational)]
	public unsafe void ProcessChangeRequestDechannel([ActivityIgnore] string traceId)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(4, null, 1, ptr);
	}

	[Event(5, Keywords = (EventKeywords)1L, Level = EventLevel.Informational)]
	public unsafe void ProcessChangeRequestBeginConvertTag([ActivityIgnore] string traceId, int tagId, string tagName, int type, string from, int quality)
	{
		EventData* ptr = stackalloc EventData[6];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = (nint)(&tagId),
			Size = 4
		};
		ptr[2] = new EventData
		{
			DataPointer = ((tagName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tagName)))),
			Size = ((tagName != null) ? checked((tagName.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = (nint)(&type),
			Size = 4
		};
		ptr[4] = new EventData
		{
			DataPointer = ((from == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(from)))),
			Size = ((from != null) ? checked((from.Length + 1) * 2) : 0)
		};
		ptr[5] = new EventData
		{
			DataPointer = (nint)(&quality),
			Size = 4
		};
		WriteEventWithRelatedActivityIdCore(5, null, 6, ptr);
	}

	[Event(6, Keywords = (EventKeywords)1L, Level = EventLevel.Informational)]
	public unsafe void ProcessChangeRequestReceivedReadonlyTag([ActivityIgnore] string traceId, int tagId, string tagName)
	{
		EventData* ptr = stackalloc EventData[3];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = (nint)(&tagId),
			Size = 4
		};
		ptr[2] = new EventData
		{
			DataPointer = ((tagName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tagName)))),
			Size = ((tagName != null) ? checked((tagName.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(6, null, 3, ptr);
	}

	[Event(7, Keywords = (EventKeywords)1L, Level = EventLevel.Error)]
	public unsafe void ProcessChangeRequestConvertAnyFail([ActivityIgnore] string traceId, string exception)
	{
		EventData* ptr = stackalloc EventData[2];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((exception == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(exception)))),
			Size = ((exception != null) ? checked((exception.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(7, null, 2, ptr);
	}

	[Event(8, Keywords = (EventKeywords)1L, Level = EventLevel.Warning)]
	public unsafe void ProcessChangeRequestTagNotFound([ActivityIgnore] string traceId, string tagName)
	{
		EventData* ptr = stackalloc EventData[2];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((tagName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tagName)))),
			Size = ((tagName != null) ? checked((tagName.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(8, null, 2, ptr);
	}

	[Event(9, Keywords = (EventKeywords)1L, Level = EventLevel.Warning)]
	public unsafe void ProcessChangeRequestTagToClrFail([ActivityIgnore] string traceId, int tagId, string tagName, string exception)
	{
		EventData* ptr = stackalloc EventData[4];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = (nint)(&tagId),
			Size = 4
		};
		ptr[2] = new EventData
		{
			DataPointer = ((tagName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tagName)))),
			Size = ((tagName != null) ? checked((tagName.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((exception == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(exception)))),
			Size = ((exception != null) ? checked((exception.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(9, null, 4, ptr);
	}

	[Event(10, Keywords = (EventKeywords)1L, Level = EventLevel.Warning)]
	public unsafe void ProcessChangeRequestEndProcessed([ActivityIgnore] string traceId, int gotResultCount)
	{
		EventData* ptr = stackalloc EventData[2];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = (nint)(&gotResultCount),
			Size = 4
		};
		WriteEventWithRelatedActivityIdCore(10, null, 2, ptr);
	}

	[Event(98, Keywords = (EventKeywords)1L, Level = EventLevel.Error)]
	public unsafe void ProcessChangeDataError([ActivityIgnore] string traceId, string exception)
	{
		EventData* ptr = stackalloc EventData[2];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((exception == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(exception)))),
			Size = ((exception != null) ? checked((exception.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(98, null, 2, ptr);
	}

	[Event(99, Keywords = (EventKeywords)1L, Level = EventLevel.Informational)]
	public unsafe void EndProcessChangeData([ActivityIgnore] string traceId)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(99, null, 1, ptr);
	}

	[Event(301, Keywords = (EventKeywords)4L, Level = EventLevel.Informational, Tags = (EventTags)1)]
	public unsafe void PreparedVariables([ActivityIgnore] string traceId, [ActivityIgnore] string tagJson)
	{
		EventData* ptr = stackalloc EventData[2];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((tagJson == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tagJson)))),
			Size = ((tagJson != null) ? checked((tagJson.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(301, null, 2, ptr);
	}

	[Event(302, Keywords = (EventKeywords)4L, Level = EventLevel.Warning, Tags = (EventTags)1)]
	public unsafe void VariableWasNothing([ActivityIgnore] string traceId)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(302, null, 1, ptr);
	}

	[Event(303, Keywords = (EventKeywords)4L, Level = EventLevel.Informational, Tags = (EventTags)2)]
	public unsafe void StartGetLock([ActivityIgnore] string traceId, [ActivityIgnore] string tagJson)
	{
		EventData* ptr = stackalloc EventData[2];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((tagJson == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tagJson)))),
			Size = ((tagJson != null) ? checked((tagJson.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(303, null, 2, ptr);
	}

	[Event(304, Keywords = (EventKeywords)4L, Level = EventLevel.Informational, Tags = (EventTags)2)]
	public unsafe void GotLock([ActivityIgnore] string traceId)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(304, null, 1, ptr);
	}

	[Event(305, Keywords = (EventKeywords)4L, Level = EventLevel.Informational, Tags = (EventTags)2)]
	public unsafe void ReleasedLock([ActivityIgnore] string traceId)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(305, null, 1, ptr);
	}

	[Event(306, Keywords = (EventKeywords)4L, Level = EventLevel.Warning, Tags = (EventTags)2)]
	public unsafe void InnerVairableNotFoundOrReadWriteonly([ActivityIgnore] string traceId, string tagName, ReadWriteMode mode)
	{
		EventData* ptr = stackalloc EventData[3];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((tagName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tagName)))),
			Size = ((tagName != null) ? checked((tagName.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = (nint)(&mode),
			Size = 4
		};
		WriteEventWithRelatedActivityIdCore(306, null, 3, ptr);
	}

	[Event(307, Keywords = (EventKeywords)4L, Level = EventLevel.Informational, Tags = (EventTags)2)]
	public unsafe void InnerSetValue([ActivityIgnore] string traceId, int id, string name, string? oldValue, string? newValue)
	{
		EventData* ptr = stackalloc EventData[5];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = (nint)(&id),
			Size = 4
		};
		ptr[2] = new EventData
		{
			DataPointer = ((name == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(name)))),
			Size = ((name != null) ? checked((name.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((oldValue == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(oldValue)))),
			Size = ((oldValue != null) ? checked((oldValue.Length + 1) * 2) : 0)
		};
		ptr[4] = new EventData
		{
			DataPointer = ((newValue == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(newValue)))),
			Size = ((newValue != null) ? checked((newValue.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(307, null, 5, ptr);
	}

	[Event(308, Keywords = (EventKeywords)4L, Level = EventLevel.Warning, Tags = (EventTags)2)]
	public unsafe void InnerSetValueFail([ActivityIgnore] string traceId, int id, string name, string? oldValue, string? newValue, string? exception)
	{
		EventData* ptr = stackalloc EventData[6];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = (nint)(&id),
			Size = 4
		};
		ptr[2] = new EventData
		{
			DataPointer = ((name == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(name)))),
			Size = ((name != null) ? checked((name.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((oldValue == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(oldValue)))),
			Size = ((oldValue != null) ? checked((oldValue.Length + 1) * 2) : 0)
		};
		ptr[4] = new EventData
		{
			DataPointer = ((newValue == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(newValue)))),
			Size = ((newValue != null) ? checked((newValue.Length + 1) * 2) : 0)
		};
		ptr[5] = new EventData
		{
			DataPointer = ((exception == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(exception)))),
			Size = ((exception != null) ? checked((exception.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(308, null, 6, ptr);
	}

	[ActivityTag("result", "{3}({1}/{2})")]
	[Event(309, Keywords = (EventKeywords)4L, Level = EventLevel.Informational, Tags = (EventTags)2)]
	public unsafe void InnerSetValueComplated([ActivityIgnore] string traceId, int succeed, int total, ReadWriteCodeResult result)
	{
		EventData* ptr = stackalloc EventData[4];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = (nint)(&succeed),
			Size = 4
		};
		ptr[2] = new EventData
		{
			DataPointer = (nint)(&total),
			Size = 4
		};
		ptr[3] = new EventData
		{
			DataPointer = (nint)(&result),
			Size = 1
		};
		WriteEventWithRelatedActivityIdCore(309, null, 4, ptr);
	}

	[Event(310, Keywords = (EventKeywords)6L, Level = EventLevel.Informational, Tags = (EventTags)2)]
	public unsafe void InnerAsSystem([ActivityIgnore] string traceId)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(310, null, 1, ptr);
	}

	[Event(320, Keywords = (EventKeywords)2L, Level = EventLevel.Informational, Tags = (EventTags)4)]
	public unsafe void ExpressionSetVariable([ActivityIgnore] string traceId, string name, string value)
	{
		EventData* ptr = stackalloc EventData[3];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((name == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(name)))),
			Size = ((name != null) ? checked((name.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((value == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(value)))),
			Size = ((value != null) ? checked((value.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(320, null, 3, ptr);
	}

	[Event(321, Keywords = (EventKeywords)2L, Level = EventLevel.Warning, Tags = (EventTags)4)]
	public unsafe void ExpressionEvalFail([ActivityIgnore] string traceId, string tagName, string expression, string exception)
	{
		EventData* ptr = stackalloc EventData[4];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((tagName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tagName)))),
			Size = ((tagName != null) ? checked((tagName.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((expression == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(expression)))),
			Size = ((expression != null) ? checked((expression.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((exception == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(exception)))),
			Size = ((exception != null) ? checked((exception.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(321, null, 4, ptr);
	}

	[Event(322, Keywords = (EventKeywords)2L, Level = EventLevel.Informational, Tags = (EventTags)4)]
	public unsafe void ExpressionEvalSucceed([ActivityIgnore] string traceId, string tagName, string expression, string result)
	{
		EventData* ptr = stackalloc EventData[4];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((tagName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tagName)))),
			Size = ((tagName != null) ? checked((tagName.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((expression == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(expression)))),
			Size = ((expression != null) ? checked((expression.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((result == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(result)))),
			Size = ((result != null) ? checked((result.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(322, null, 4, ptr);
	}

	[Event(323, Keywords = (EventKeywords)2L, Level = EventLevel.Warning, Tags = (EventTags)4)]
	public unsafe void ExpressionNotFound([ActivityIgnore] string traceId, string tagName)
	{
		EventData* ptr = stackalloc EventData[2];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((tagName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tagName)))),
			Size = ((tagName != null) ? checked((tagName.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(323, null, 2, ptr);
	}

	[Event(324, Keywords = (EventKeywords)2L, Level = EventLevel.Warning, Tags = (EventTags)4)]
	public unsafe void ExpressionWrite([ActivityIgnore] string traceId, string tagJson)
	{
		EventData* ptr = stackalloc EventData[2];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((tagJson == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tagJson)))),
			Size = ((tagJson != null) ? checked((tagJson.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(324, null, 2, ptr);
	}

	[Event(325, Keywords = (EventKeywords)2L, Level = EventLevel.Informational, Tags = (EventTags)4)]
	public unsafe void ExpressionReceivedTagChanged([ActivityIgnore] string traceId, string tagJson)
	{
		EventData* ptr = stackalloc EventData[2];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((tagJson == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tagJson)))),
			Size = ((tagJson != null) ? checked((tagJson.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(325, null, 2, ptr);
	}

	[Event(326, Keywords = (EventKeywords)2L, Level = EventLevel.Informational, Tags = (EventTags)4)]
	public unsafe void ExpressionReceivedSkip([ActivityIgnore] string traceId)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(326, null, 1, ptr);
	}

	[Event(327, Keywords = (EventKeywords)2L, Level = EventLevel.Informational, Tags = (EventTags)4)]
	public unsafe void ExpressionReceivedStartCalcValue([ActivityIgnore] string traceId, string names)
	{
		EventData* ptr = stackalloc EventData[2];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((names == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(names)))),
			Size = ((names != null) ? checked((names.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(327, null, 2, ptr);
	}

	[Event(328, Keywords = (EventKeywords)2L, Level = EventLevel.Informational, Tags = (EventTags)4)]
	public unsafe void ExpressionReceivedCalcComplated([ActivityIgnore] string traceId)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((traceId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(traceId)))),
			Size = ((traceId != null) ? checked((traceId.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(328, null, 1, ptr);
	}

	[NonEvent]
	private void OnBeginProcessChangeData(string traceId)
	{
		IncrementTotalSend(1L);
		IncrementIncSend(1L);
	}

	[NonEvent]
	public void IncrementTotalSend(long inc = 1L)
	{
		if (inc == 1)
		{
			Interlocked.Increment(ref totalSend);
		}
		else
		{
			Interlocked.Add(ref totalSend, inc);
		}
	}

	[NonEvent]
	public void SetTotalSend(long value = 0L)
	{
		Interlocked.Exchange(ref totalSend, value);
	}

	[NonEvent]
	public void IncrementIncSend(long inc = 1L)
	{
		if (inc == 1)
		{
			Interlocked.Increment(ref incSend);
		}
		else
		{
			Interlocked.Add(ref incSend, inc);
		}
	}

	[NonEvent]
	public void SetIncSend(long value = 0L)
	{
		Interlocked.Exchange(ref incSend, value);
	}

	[NonEvent]
	public void IncrementTotalWrite(long inc = 1L)
	{
		if (inc == 1)
		{
			Interlocked.Increment(ref totalWrite);
		}
		else
		{
			Interlocked.Add(ref totalWrite, inc);
		}
	}

	[NonEvent]
	public void SetTotalWrite(long value = 0L)
	{
		Interlocked.Exchange(ref totalWrite, value);
	}

	[NonEvent]
	public void IncrementIncWrite(long inc = 1L)
	{
		if (inc == 1)
		{
			Interlocked.Increment(ref incWrite);
		}
		else
		{
			Interlocked.Add(ref incWrite, inc);
		}
	}

	[NonEvent]
	public void SetIncWrite(long value = 0L)
	{
		Interlocked.Exchange(ref incWrite, value);
	}

	[NonEvent]
	public void IncrementTotalRead(long inc = 1L)
	{
		if (inc == 1)
		{
			Interlocked.Increment(ref totalRead);
		}
		else
		{
			Interlocked.Add(ref totalRead, inc);
		}
	}

	[NonEvent]
	public void SetTotalRead(long value = 0L)
	{
		Interlocked.Exchange(ref totalRead, value);
	}

	[NonEvent]
	public void IncrementIncRead(long inc = 1L)
	{
		if (inc == 1)
		{
			Interlocked.Increment(ref incRead);
		}
		else
		{
			Interlocked.Add(ref incRead, inc);
		}
	}

	[NonEvent]
	public void SetIncRead(long value = 0L)
	{
		Interlocked.Exchange(ref incRead, value);
	}

	[NonEvent]
	public void IncrementTotalWriteFail(long inc = 1L)
	{
		if (inc == 1)
		{
			Interlocked.Increment(ref totalWriteFail);
		}
		else
		{
			Interlocked.Add(ref totalWriteFail, inc);
		}
	}

	[NonEvent]
	public void SetTotalWriteFail(long value = 0L)
	{
		Interlocked.Exchange(ref totalWriteFail, value);
	}

	[NonEvent]
	public void IncrementTotalReadFail(long inc = 1L)
	{
		if (inc == 1)
		{
			Interlocked.Increment(ref totalReadFail);
		}
		else
		{
			Interlocked.Add(ref totalReadFail, inc);
		}
	}

	[NonEvent]
	public void SetTotalReadFail(long value = 0L)
	{
		Interlocked.Exchange(ref totalReadFail, value);
	}

	[NonEvent]
	public void IncrementTotalReadExFail(long inc = 1L)
	{
		if (inc == 1)
		{
			Interlocked.Increment(ref totalReadExFail);
		}
		else
		{
			Interlocked.Add(ref totalReadExFail, inc);
		}
	}

	[NonEvent]
	public void SetTotalReadExFail(long value = 0L)
	{
		Interlocked.Exchange(ref totalReadExFail, value);
	}

	protected override void OnEventCommand(EventCommandEventArgs command)
	{
		if (command.Command != EventCommand.Enable)
		{
			return;
		}
		if (totalSendCounter == null)
		{
			totalSendCounter = new PollingCounter("runtime-value-changed-total", this, () => Interlocked.Read(ref totalSend))
			{
				DisplayName = "Total received",
				DisplayUnits = string.Empty
			};
		}
		if (incSendCounter == null)
		{
			incSendCounter = new IncrementingPollingCounter("runtime-value-changed-pre", this, () => Interlocked.Read(ref incSend))
			{
				DisplayName = "Received",
				DisplayUnits = string.Empty,
				DisplayRateTimeScale = TimeSpan.FromMilliseconds(1000.0)
			};
		}
		if (totalWriteCounter == null)
		{
			totalWriteCounter = new PollingCounter("runtime-value-write-total", this, () => Interlocked.Read(ref totalWrite))
			{
				DisplayName = "Total write",
				DisplayUnits = string.Empty
			};
		}
		if (incWriteCounter == null)
		{
			incWriteCounter = new IncrementingPollingCounter("runtime-value-write-pre", this, () => Interlocked.Read(ref incWrite))
			{
				DisplayName = "Write",
				DisplayUnits = string.Empty,
				DisplayRateTimeScale = TimeSpan.FromMilliseconds(1000.0)
			};
		}
		if (totalReadCounter == null)
		{
			totalReadCounter = new PollingCounter("runtime-value-read-total", this, () => Interlocked.Read(ref totalRead))
			{
				DisplayName = "Total read",
				DisplayUnits = string.Empty
			};
		}
		if (incReadCounter == null)
		{
			incReadCounter = new IncrementingPollingCounter("runtime-value-read-pre", this, () => Interlocked.Read(ref incRead))
			{
				DisplayName = "Read",
				DisplayUnits = string.Empty,
				DisplayRateTimeScale = TimeSpan.FromMilliseconds(1000.0)
			};
		}
		if (totalWriteFailCounter == null)
		{
			totalWriteFailCounter = new PollingCounter("runtime-value-write-fail", this, () => Interlocked.Read(ref totalWriteFail))
			{
				DisplayName = "Total write fail",
				DisplayUnits = string.Empty
			};
		}
		if (totalReadFailCounter == null)
		{
			totalReadFailCounter = new PollingCounter("runtime-value-read-fail", this, () => Interlocked.Read(ref totalReadFail))
			{
				DisplayName = "Total read fail",
				DisplayUnits = string.Empty
			};
		}
		if (totalReadExFailCounter == null)
		{
			totalReadExFailCounter = new PollingCounter("runtime-value-read-ex-fail", this, () => Interlocked.Read(ref totalReadExFail))
			{
				DisplayName = "Total read ex fail",
				DisplayUnits = string.Empty
			};
		}
	}
}
