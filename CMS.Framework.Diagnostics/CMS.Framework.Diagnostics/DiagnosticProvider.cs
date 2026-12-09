using System.Collections.Generic;

namespace CMS.Framework.Diagnostics;

public class DiagnosticProvider
{
	public string EventName { get; }

	public IList<string> EventSource { get; }

	public IList<string> ActivitySource { get; }

	public IList<string> Meter { get; }

	public DiagnosticProvider(string eventName, IList<string> eventSource, IList<string> activitySource, IList<string> meter)
	{
		EventName = eventName;
		EventSource = eventSource;
		ActivitySource = activitySource;
		Meter = meter;
	}
}
