using System;
using System.Diagnostics.Tracing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Diagnostics.Generator.Core.Annotations;

namespace CMS.Core.Internals;

[MapToActivity(typeof(CoreActivity), WithEventSourceCall = true)]
[EventSource(Name = "CMS.Core")]
[EventSourceGenerate(GenerateSingleton = true)]
internal class CoreEventSource : EventSource
{
	private static class Keywords
	{
		public const EventKeywords Migration = (EventKeywords)1L;
	}

	public const string EventName = "CMS.Core";

	[EventSourceAccesstorInstance]
	public static readonly CoreEventSource Instance = new CoreEventSource();

	[ActivityTag("projectId", "{0}")]
	[Event(1, Keywords = (EventKeywords)1L)]
	public unsafe void StartMigration(string projectId, string projectPath)
	{
		EventData* ptr = stackalloc EventData[2];
		*ptr = new EventData
		{
			DataPointer = ((projectId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(projectId)))),
			Size = ((projectId != null) ? checked((projectId.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((projectPath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(projectPath)))),
			Size = ((projectPath != null) ? checked((projectPath.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(1, null, 2, ptr);
	}

	[Event(2, Keywords = (EventKeywords)1L)]
	public unsafe void GotPendingMigrationRuntimeDb(string pendingMigrations)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((pendingMigrations == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(pendingMigrations)))),
			Size = ((pendingMigrations != null) ? checked((pendingMigrations.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(2, null, 1, ptr);
	}

	[Event(3, Keywords = (EventKeywords)1L)]
	public unsafe void AppliedMigrationRuntimeDb(string appliedMigrations)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((appliedMigrations == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(appliedMigrations)))),
			Size = ((appliedMigrations != null) ? checked((appliedMigrations.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(3, null, 1, ptr);
	}

	[Event(4, Keywords = (EventKeywords)1L, Level = EventLevel.Error)]
	public unsafe void AppliedMigrationRuntimeDbFail(string exception)
	{
		EventData* ptr = stackalloc EventData[1];
		*ptr = new EventData
		{
			DataPointer = ((exception == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(exception)))),
			Size = ((exception != null) ? checked((exception.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(4, null, 1, ptr);
	}
}
