using System;
using System.Diagnostics.Tracing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Diagnostics.Generator.Core.Annotations;

namespace CMS.Data.Stressing;

[EventSourceGenerate(GenerateSingleton = true)]
[EventSource(Name = "CMS-Stress")]
internal class StressEventSource : EventSource
{
	internal static class Keywords
	{
		public const EventKeywords Backup = (EventKeywords)1L;

		public const EventKeywords Restore = (EventKeywords)2L;
	}

	[EventSourceAccesstorInstance]
	public static readonly StressEventSource Instance = new StressEventSource();

	[Event(1, Level = EventLevel.Informational, Keywords = (EventKeywords)1L)]
	public unsafe void BeginBackup(string id, string targetPath)
	{
		EventData* ptr = stackalloc EventData[2];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((targetPath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(targetPath)))),
			Size = ((targetPath != null) ? checked((targetPath.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(1, null, 2, ptr);
	}

	[Event(2, Level = EventLevel.Informational, Keywords = (EventKeywords)1L)]
	public unsafe void BackupProjectInfo(string id, string targetPath, string projectName, string projectVersion, string projectId)
	{
		EventData* ptr = stackalloc EventData[5];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((targetPath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(targetPath)))),
			Size = ((targetPath != null) ? checked((targetPath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((projectName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(projectName)))),
			Size = ((projectName != null) ? checked((projectName.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((projectVersion == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(projectVersion)))),
			Size = ((projectVersion != null) ? checked((projectVersion.Length + 1) * 2) : 0)
		};
		ptr[4] = new EventData
		{
			DataPointer = ((projectId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(projectId)))),
			Size = ((projectId != null) ? checked((projectId.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(2, null, 5, ptr);
	}

	[Event(3, Level = EventLevel.Informational, Keywords = (EventKeywords)1L)]
	public unsafe void SqliteCoping(string id, string targetPath, string sourcePath, string destPath)
	{
		EventData* ptr = stackalloc EventData[4];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((targetPath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(targetPath)))),
			Size = ((targetPath != null) ? checked((targetPath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((sourcePath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sourcePath)))),
			Size = ((sourcePath != null) ? checked((sourcePath.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((destPath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(destPath)))),
			Size = ((destPath != null) ? checked((destPath.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(3, null, 4, ptr);
	}

	[Event(4, Level = EventLevel.Informational, Keywords = (EventKeywords)1L)]
	public unsafe void SqliteCopyed(string id, string targetPath, string sourcePath, string destPath)
	{
		EventData* ptr = stackalloc EventData[4];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((targetPath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(targetPath)))),
			Size = ((targetPath != null) ? checked((targetPath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((sourcePath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sourcePath)))),
			Size = ((sourcePath != null) ? checked((sourcePath.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((destPath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(destPath)))),
			Size = ((destPath != null) ? checked((destPath.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(4, null, 4, ptr);
	}

	[Event(5, Level = EventLevel.Error, Keywords = (EventKeywords)1L)]
	public unsafe void SqliteCopyError(string id, string targetPath, string sourcePath, string destPath, string exception)
	{
		EventData* ptr = stackalloc EventData[5];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((targetPath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(targetPath)))),
			Size = ((targetPath != null) ? checked((targetPath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((sourcePath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sourcePath)))),
			Size = ((sourcePath != null) ? checked((sourcePath.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((destPath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(destPath)))),
			Size = ((destPath != null) ? checked((destPath.Length + 1) * 2) : 0)
		};
		ptr[4] = new EventData
		{
			DataPointer = ((exception == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(exception)))),
			Size = ((exception != null) ? checked((exception.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(5, null, 5, ptr);
	}

	[Event(6, Level = EventLevel.Informational, Keywords = (EventKeywords)1L)]
	public unsafe void CreatedTempDirectory(string id, string targetPath, string dir)
	{
		EventData* ptr = stackalloc EventData[3];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((targetPath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(targetPath)))),
			Size = ((targetPath != null) ? checked((targetPath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((dir == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(dir)))),
			Size = ((dir != null) ? checked((dir.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(6, null, 3, ptr);
	}

	[Event(7, Level = EventLevel.Informational, Keywords = (EventKeywords)1L)]
	public unsafe void OpenConnectionFail(string id, string targetPath, string databaseName, string exception)
	{
		EventData* ptr = stackalloc EventData[4];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((targetPath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(targetPath)))),
			Size = ((targetPath != null) ? checked((targetPath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((databaseName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(databaseName)))),
			Size = ((databaseName != null) ? checked((databaseName.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((exception == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(exception)))),
			Size = ((exception != null) ? checked((exception.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(7, null, 4, ptr);
	}

	[Event(8, Level = EventLevel.Informational, Keywords = (EventKeywords)1L)]
	public unsafe void FoundTables(string id, string targetPath, string databaseName, string tables)
	{
		EventData* ptr = stackalloc EventData[4];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((targetPath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(targetPath)))),
			Size = ((targetPath != null) ? checked((targetPath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((databaseName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(databaseName)))),
			Size = ((databaseName != null) ? checked((databaseName.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((tables == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tables)))),
			Size = ((tables != null) ? checked((tables.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(8, null, 4, ptr);
	}

	[Event(9, Level = EventLevel.Informational, Keywords = (EventKeywords)1L)]
	public unsafe void WritingDrop(string id, string dbDir, string databaseName, string table)
	{
		EventData* ptr = stackalloc EventData[4];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((dbDir == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(dbDir)))),
			Size = ((dbDir != null) ? checked((dbDir.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((databaseName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(databaseName)))),
			Size = ((databaseName != null) ? checked((databaseName.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((table == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(table)))),
			Size = ((table != null) ? checked((table.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(9, null, 4, ptr);
	}

	[Event(10, Level = EventLevel.Informational, Keywords = (EventKeywords)1L)]
	public unsafe void WritedDrop(string id, string dbDir, string databaseName, string table)
	{
		EventData* ptr = stackalloc EventData[4];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((dbDir == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(dbDir)))),
			Size = ((dbDir != null) ? checked((dbDir.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((databaseName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(databaseName)))),
			Size = ((databaseName != null) ? checked((databaseName.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((table == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(table)))),
			Size = ((table != null) ? checked((table.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(10, null, 4, ptr);
	}

	[Event(11, Level = EventLevel.Informational, Keywords = (EventKeywords)1L)]
	public unsafe void WritingBackup(string id, string dbDir, string databaseName, string table)
	{
		EventData* ptr = stackalloc EventData[4];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((dbDir == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(dbDir)))),
			Size = ((dbDir != null) ? checked((dbDir.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((databaseName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(databaseName)))),
			Size = ((databaseName != null) ? checked((databaseName.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((table == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(table)))),
			Size = ((table != null) ? checked((table.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(11, null, 4, ptr);
	}

	[Event(12, Level = EventLevel.Informational, Keywords = (EventKeywords)1L)]
	public unsafe void WritedBackup(string id, string dbDir, string databaseName, string table)
	{
		EventData* ptr = stackalloc EventData[4];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((dbDir == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(dbDir)))),
			Size = ((dbDir != null) ? checked((dbDir.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((databaseName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(databaseName)))),
			Size = ((databaseName != null) ? checked((databaseName.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((table == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(table)))),
			Size = ((table != null) ? checked((table.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(12, null, 4, ptr);
	}

	[Event(13, Level = EventLevel.Informational, Keywords = (EventKeywords)1L)]
	public unsafe void EndBackup(string id, string targetPath, string engineCode)
	{
		EventData* ptr = stackalloc EventData[3];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((targetPath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(targetPath)))),
			Size = ((targetPath != null) ? checked((targetPath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((engineCode == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(engineCode)))),
			Size = ((engineCode != null) ? checked((engineCode.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(13, null, 3, ptr);
	}

	[Event(99, Level = EventLevel.Error, Keywords = (EventKeywords)1L)]
	public unsafe void BackupError(string id, string targetPath, string exception)
	{
		EventData* ptr = stackalloc EventData[3];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((targetPath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(targetPath)))),
			Size = ((targetPath != null) ? checked((targetPath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((exception == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(exception)))),
			Size = ((exception != null) ? checked((exception.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(99, null, 3, ptr);
	}

	[Event(100, Level = EventLevel.Informational, Keywords = (EventKeywords)2L)]
	public unsafe void BeginRestore(string id, string sourcePath)
	{
		EventData* ptr = stackalloc EventData[2];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((sourcePath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sourcePath)))),
			Size = ((sourcePath != null) ? checked((sourcePath.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(100, null, 2, ptr);
	}

	[Event(101, Level = EventLevel.Informational, Keywords = (EventKeywords)2L)]
	public unsafe void RestoreFoundVersion(string id, string sourcePath, string projectId, string version)
	{
		EventData* ptr = stackalloc EventData[4];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((sourcePath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sourcePath)))),
			Size = ((sourcePath != null) ? checked((sourcePath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((projectId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(projectId)))),
			Size = ((projectId != null) ? checked((projectId.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((version == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(version)))),
			Size = ((version != null) ? checked((version.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(101, null, 4, ptr);
	}

	[Event(102, Level = EventLevel.Error, Keywords = (EventKeywords)2L)]
	public unsafe void RestoreFoundVersionError(string id, string sourcePath, string projectId, string exception)
	{
		EventData* ptr = stackalloc EventData[4];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((sourcePath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sourcePath)))),
			Size = ((sourcePath != null) ? checked((sourcePath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((projectId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(projectId)))),
			Size = ((projectId != null) ? checked((projectId.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((exception == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(exception)))),
			Size = ((exception != null) ? checked((exception.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(102, null, 4, ptr);
	}

	[Event(103, Level = EventLevel.Warning, Keywords = (EventKeywords)2L)]
	public unsafe void RestoreVersionLowThan240(string id, string sourcePath, string projectId, string version)
	{
		EventData* ptr = stackalloc EventData[4];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((sourcePath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sourcePath)))),
			Size = ((sourcePath != null) ? checked((sourcePath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((projectId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(projectId)))),
			Size = ((projectId != null) ? checked((projectId.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((version == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(version)))),
			Size = ((version != null) ? checked((version.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(103, null, 4, ptr);
	}

	[Event(104, Level = EventLevel.Informational, Keywords = (EventKeywords)2L)]
	public unsafe void RestoreDropingDatabase(string id, string sourcePath, string projectId, string databaseName)
	{
		EventData* ptr = stackalloc EventData[4];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((sourcePath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sourcePath)))),
			Size = ((sourcePath != null) ? checked((sourcePath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((projectId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(projectId)))),
			Size = ((projectId != null) ? checked((projectId.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((databaseName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(databaseName)))),
			Size = ((databaseName != null) ? checked((databaseName.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(104, null, 4, ptr);
	}

	[Event(105, Level = EventLevel.Informational, Keywords = (EventKeywords)2L)]
	public unsafe void RestoreDropedDatabase(string id, string sourcePath, string projectId, string databaseName)
	{
		EventData* ptr = stackalloc EventData[4];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((sourcePath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sourcePath)))),
			Size = ((sourcePath != null) ? checked((sourcePath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((projectId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(projectId)))),
			Size = ((projectId != null) ? checked((projectId.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((databaseName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(databaseName)))),
			Size = ((databaseName != null) ? checked((databaseName.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(105, null, 4, ptr);
	}

	[Event(106, Level = EventLevel.Error, Keywords = (EventKeywords)2L)]
	public unsafe void RestoreDropeDatabaseError(string id, string sourcePath, string projectId, string databaseName, string exception)
	{
		EventData* ptr = stackalloc EventData[5];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((sourcePath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sourcePath)))),
			Size = ((sourcePath != null) ? checked((sourcePath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((projectId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(projectId)))),
			Size = ((projectId != null) ? checked((projectId.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((databaseName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(databaseName)))),
			Size = ((databaseName != null) ? checked((databaseName.Length + 1) * 2) : 0)
		};
		ptr[4] = new EventData
		{
			DataPointer = ((exception == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(exception)))),
			Size = ((exception != null) ? checked((exception.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(106, null, 5, ptr);
	}

	[Event(107, Level = EventLevel.Informational, Keywords = (EventKeywords)2L)]
	public unsafe void RestoreCreatingDatabase(string id, string sourcePath, string projectId, string databaseName)
	{
		EventData* ptr = stackalloc EventData[4];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((sourcePath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sourcePath)))),
			Size = ((sourcePath != null) ? checked((sourcePath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((projectId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(projectId)))),
			Size = ((projectId != null) ? checked((projectId.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((databaseName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(databaseName)))),
			Size = ((databaseName != null) ? checked((databaseName.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(107, null, 4, ptr);
	}

	[Event(108, Level = EventLevel.Informational, Keywords = (EventKeywords)2L)]
	public unsafe void RestoreCreatedDatabase(string id, string sourcePath, string projectId, string databaseName)
	{
		EventData* ptr = stackalloc EventData[4];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((sourcePath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sourcePath)))),
			Size = ((sourcePath != null) ? checked((sourcePath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((projectId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(projectId)))),
			Size = ((projectId != null) ? checked((projectId.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((databaseName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(databaseName)))),
			Size = ((databaseName != null) ? checked((databaseName.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(108, null, 4, ptr);
	}

	[Event(109, Level = EventLevel.Error, Keywords = (EventKeywords)2L)]
	public unsafe void RestoreCreateDatabaseError(string id, string sourcePath, string projectId, string databaseName, string exception)
	{
		EventData* ptr = stackalloc EventData[5];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((sourcePath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sourcePath)))),
			Size = ((sourcePath != null) ? checked((sourcePath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((projectId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(projectId)))),
			Size = ((projectId != null) ? checked((projectId.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((databaseName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(databaseName)))),
			Size = ((databaseName != null) ? checked((databaseName.Length + 1) * 2) : 0)
		};
		ptr[4] = new EventData
		{
			DataPointer = ((exception == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(exception)))),
			Size = ((exception != null) ? checked((exception.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(109, null, 5, ptr);
	}

	[Event(110, Level = EventLevel.Informational, Keywords = (EventKeywords)2L)]
	public unsafe void RestoreBeginFetchVersion(string id, string sourcePath, string projectId)
	{
		EventData* ptr = stackalloc EventData[3];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((sourcePath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sourcePath)))),
			Size = ((sourcePath != null) ? checked((sourcePath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((projectId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(projectId)))),
			Size = ((projectId != null) ? checked((projectId.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(110, null, 3, ptr);
	}

	[Event(111, Level = EventLevel.Informational, Keywords = (EventKeywords)2L)]
	public unsafe void RestoreStructState(string id, string sourcePath, string projectId, string databaseName, bool exists)
	{
		EventData* ptr = stackalloc EventData[5];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((sourcePath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sourcePath)))),
			Size = ((sourcePath != null) ? checked((sourcePath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((projectId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(projectId)))),
			Size = ((projectId != null) ? checked((projectId.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((databaseName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(databaseName)))),
			Size = ((databaseName != null) ? checked((databaseName.Length + 1) * 2) : 0)
		};
		ptr[4] = new EventData
		{
			DataPointer = (nint)(&exists),
			Size = 1
		};
		WriteEventWithRelatedActivityIdCore(111, null, 5, ptr);
	}

	[Event(112, Level = EventLevel.Error, Keywords = (EventKeywords)2L)]
	public unsafe void RestoreStructExecuteFail(string id, string sourcePath, string projectId, string exception)
	{
		EventData* ptr = stackalloc EventData[4];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((sourcePath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sourcePath)))),
			Size = ((sourcePath != null) ? checked((sourcePath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((projectId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(projectId)))),
			Size = ((projectId != null) ? checked((projectId.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((exception == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(exception)))),
			Size = ((exception != null) ? checked((exception.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(112, null, 4, ptr);
	}

	[Event(113, Level = EventLevel.Informational, Keywords = (EventKeywords)2L)]
	public unsafe void RestoreDeletingTable(string id, string sourcePath, string projectId, string databaseName, string tableName)
	{
		EventData* ptr = stackalloc EventData[5];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((sourcePath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sourcePath)))),
			Size = ((sourcePath != null) ? checked((sourcePath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((projectId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(projectId)))),
			Size = ((projectId != null) ? checked((projectId.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((databaseName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(databaseName)))),
			Size = ((databaseName != null) ? checked((databaseName.Length + 1) * 2) : 0)
		};
		ptr[4] = new EventData
		{
			DataPointer = ((tableName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tableName)))),
			Size = ((tableName != null) ? checked((tableName.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(113, null, 5, ptr);
	}

	[Event(114, Level = EventLevel.Informational, Keywords = (EventKeywords)2L)]
	public unsafe void RestoreDeletedTable(string id, string sourcePath, string projectId, string databaseName, string tableName, int affectRows)
	{
		EventData* ptr = stackalloc EventData[6];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((sourcePath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sourcePath)))),
			Size = ((sourcePath != null) ? checked((sourcePath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((projectId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(projectId)))),
			Size = ((projectId != null) ? checked((projectId.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((databaseName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(databaseName)))),
			Size = ((databaseName != null) ? checked((databaseName.Length + 1) * 2) : 0)
		};
		ptr[4] = new EventData
		{
			DataPointer = ((tableName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tableName)))),
			Size = ((tableName != null) ? checked((tableName.Length + 1) * 2) : 0)
		};
		ptr[5] = new EventData
		{
			DataPointer = (nint)(&affectRows),
			Size = 4
		};
		WriteEventWithRelatedActivityIdCore(114, null, 6, ptr);
	}

	[Event(115, Level = EventLevel.Error, Keywords = (EventKeywords)2L)]
	public unsafe void RestoreDeleteTableError(string id, string sourcePath, string projectId, string databaseName, string tableName, string exception)
	{
		EventData* ptr = stackalloc EventData[6];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((sourcePath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sourcePath)))),
			Size = ((sourcePath != null) ? checked((sourcePath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((projectId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(projectId)))),
			Size = ((projectId != null) ? checked((projectId.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((databaseName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(databaseName)))),
			Size = ((databaseName != null) ? checked((databaseName.Length + 1) * 2) : 0)
		};
		ptr[4] = new EventData
		{
			DataPointer = ((tableName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(tableName)))),
			Size = ((tableName != null) ? checked((tableName.Length + 1) * 2) : 0)
		};
		ptr[5] = new EventData
		{
			DataPointer = ((exception == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(exception)))),
			Size = ((exception != null) ? checked((exception.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(115, null, 6, ptr);
	}

	[Event(116, Level = EventLevel.Informational, Keywords = (EventKeywords)2L)]
	public unsafe void RestoreDataState(string id, string sourcePath, string projectId, string databaseName, bool exists)
	{
		EventData* ptr = stackalloc EventData[5];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((sourcePath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sourcePath)))),
			Size = ((sourcePath != null) ? checked((sourcePath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((projectId == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(projectId)))),
			Size = ((projectId != null) ? checked((projectId.Length + 1) * 2) : 0)
		};
		ptr[3] = new EventData
		{
			DataPointer = ((databaseName == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(databaseName)))),
			Size = ((databaseName != null) ? checked((databaseName.Length + 1) * 2) : 0)
		};
		ptr[4] = new EventData
		{
			DataPointer = (nint)(&exists),
			Size = 1
		};
		WriteEventWithRelatedActivityIdCore(116, null, 5, ptr);
	}

	[Event(199, Level = EventLevel.Error, Keywords = (EventKeywords)2L)]
	public unsafe void RestoreError(string id, string sourcePath, string exception)
	{
		EventData* ptr = stackalloc EventData[3];
		*ptr = new EventData
		{
			DataPointer = ((id == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(id)))),
			Size = ((id != null) ? checked((id.Length + 1) * 2) : 0)
		};
		ptr[1] = new EventData
		{
			DataPointer = ((sourcePath == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(sourcePath)))),
			Size = ((sourcePath != null) ? checked((sourcePath.Length + 1) * 2) : 0)
		};
		ptr[2] = new EventData
		{
			DataPointer = ((exception == null) ? IntPtr.Zero : ((IntPtr)(nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference<char>(exception)))),
			Size = ((exception != null) ? checked((exception.Length + 1) * 2) : 0)
		};
		WriteEventWithRelatedActivityIdCore(199, null, 3, ptr);
	}
}
