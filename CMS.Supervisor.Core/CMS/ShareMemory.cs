using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;

namespace CMS;

public static class ShareMemory
{
	public const string MapName = "CMS.Supervisor.Shared";

	public static readonly MemoryMappedFile? MappedFile = (RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? MemoryMappedFile.CreateOrOpen("CMS.Supervisor.Shared", 5120L) : null);

	public static void SetIsRunning(bool running)
	{
		MappedFile?.CreateViewAccessor(0L, 1L).Write(0L, running);
	}

	public static bool GetIsRunning()
	{
		return MappedFile?.CreateViewAccessor(0L, 1L).ReadBoolean(0L) ?? false;
	}

	public static void SetClose(bool close)
	{
		MappedFile?.CreateViewAccessor(1L, 1L).Write(0L, close);
	}

	public static bool GetClose()
	{
		return MappedFile?.CreateViewAccessor(1L, 1L).ReadBoolean(0L) ?? false;
	}
}
