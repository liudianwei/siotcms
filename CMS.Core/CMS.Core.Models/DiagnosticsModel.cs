using System.Collections.Generic;
using System.Diagnostics.Tracing;

namespace CMS.Core.Models;

public class DiagnosticsModel
{
	public bool Enable { get; set; }

	public bool TrackGc { get; set; }

	public bool TrackCpu { get; set; }

	public bool TrackDependencyInjection { get; set; }

	public bool TrackArrayPoolEventSource { get; set; }

	public bool TrackNetHttp { get; set; }

	public bool TrackNetNameResolution { get; set; }

	public bool TrackNetSockets { get; set; }

	public bool TrackTasksTplEventSource { get; set; }

	public bool TrackEF { get; set; }

	public bool EventFile { get; set; }

	public string[]? Keyworks { get; set; }

	public double? TrackTimeS { get; set; }

	public bool Gzip { get; set; }

	public EventOutSource Source { get; set; } = EventOutSource.All;

	public List<EventPipeProviderInfo>? Infos { get; set; }

	public void Prepare()
	{
		if (Infos == null)
		{
			Infos = new List<EventPipeProviderInfo>();
		}
		if (TrackGc)
		{
			Infos.Add(GcInfo());
		}
		if (TrackCpu)
		{
			Infos.Add(GcInfo());
		}
		if (TrackDependencyInjection)
		{
			Infos.Add(DIInfo());
		}
		if (TrackArrayPoolEventSource)
		{
			Infos.Add(DIInfo());
		}
		if (TrackNetHttp)
		{
			Infos.Add(HttpInfo());
		}
		if (TrackNetSockets)
		{
			Infos.Add(SocketsInfo());
		}
		if (TrackTasksTplEventSource)
		{
			Infos.Add(TplInfo());
		}
		if (TrackEF)
		{
			Infos.Add(EFInfo());
		}
	}

	public static EventPipeProviderInfo GcInfo()
	{
		return new EventPipeProviderInfo("Microsoft-Windows-DotNETRuntime", EventLevel.Informational, 1L);
	}

	public static EventPipeProviderInfo DIInfo()
	{
		return new EventPipeProviderInfo("Microsoft-Extensions-DependencyInjection", EventLevel.Informational, 0L);
	}

	public static EventPipeProviderInfo ArrayPoolInfo()
	{
		return new EventPipeProviderInfo("System.Buffers.ArrayPoolEventSource", EventLevel.Informational, 0L);
	}

	public static EventPipeProviderInfo HttpInfo()
	{
		return new EventPipeProviderInfo("System.Net.Http", EventLevel.Informational, 0L);
	}

	public static EventPipeProviderInfo NameResolutionInfo()
	{
		return new EventPipeProviderInfo("System.Net.NameResolution", EventLevel.Informational, 0L);
	}

	public static EventPipeProviderInfo SocketsInfo()
	{
		return new EventPipeProviderInfo("System.Net.Sockets", EventLevel.Informational, 0L);
	}

	public static EventPipeProviderInfo TplInfo()
	{
		return new EventPipeProviderInfo("System.Threading.Tasks.TplEventSource", EventLevel.Informational, 0L);
	}

	public static EventPipeProviderInfo EFInfo()
	{
		return new EventPipeProviderInfo("Microsoft.EntityFrameworkCore", EventLevel.Informational, 0L);
	}

	public static EventPipeProviderInfo CpuInfo()
	{
		return new EventPipeProviderInfo("System.Runtime", EventLevel.Informational, 0L)
		{
			Args = new Dictionary<string, string> { ["EventCounterIntervalSec"] = "1" }
		};
	}
}
