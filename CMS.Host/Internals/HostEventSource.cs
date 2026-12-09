using System.Diagnostics.Tracing;
using Diagnostics.Generator.Core.Annotations;

namespace CMS.Host.Internals;

[MapToActivity(typeof(HostActivity), WithEventSourceCall = true)]
[EventSource(Name = "CMS.Host")]
[EventSourceGenerate(GenerateSingleton = true)]
internal class HostEventSource : EventSource
{
	private static class Keywords
	{
		public const EventKeywords App = (EventKeywords)1L;
	}

	public const string EventName = "CMS.Host";

	[EventSourceAccesstorInstance]
	public static readonly HostEventSource Instance = new HostEventSource();

	[Event(1, Keywords = (EventKeywords)1L)]
	public void AppStart()
	{
		WriteEvent(1);
	}

	[Event(2, Keywords = (EventKeywords)1L)]
	public void AppExit()
	{
		WriteEvent(2);
	}
}
