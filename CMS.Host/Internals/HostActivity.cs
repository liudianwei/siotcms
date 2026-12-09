using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Diagnostics.Generator.Core.Annotations;

namespace CMS.Host.Internals;

[ActivityMapToEventSource(typeof(HostEventSource), 2)]
internal static class HostActivity
{
	public static readonly ActivitySource source = new ActivitySource("CMS.Host", typeof(HostActivity).Assembly.GetName().Version?.ToString());

	[ActivityMapToEvent(1, "AppStart", new Type[] { })]
	public static void AppStart(DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		AppStart(Activity.Current, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\CMS.Host\\obj\\Release\\net6.0\\win-x64\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\HostEventSource.ActivityMap.g.cs", "AppStart", 12);
	}

	[ActivityMapToEvent(1, "AppStart", new Type[] { })]
	public static void AppStart(Activity? activity, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (HostEventSource.Instance.IsEnabled())
		{
			HostEventSource.Instance.AppStart();
		}
		if (activity != null)
		{
			ActivityTagsCollection tags = null;
			if (additionTags != null)
			{
				tags = new ActivityTagsCollection(additionTags);
			}
			activity.AddEvent(new ActivityEvent("AppStart", timestamp, tags));
		}
	}

	[ActivityMapToEvent(2, "AppExit", new Type[] { })]
	public static void AppExit(DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		AppExit(Activity.Current, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\CMS.Host\\obj\\Release\\net6.0\\win-x64\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\HostEventSource.ActivityMap.g.cs", "AppExit", 42);
	}

	[ActivityMapToEvent(2, "AppExit", new Type[] { })]
	public static void AppExit(Activity? activity, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (HostEventSource.Instance.IsEnabled())
		{
			HostEventSource.Instance.AppExit();
		}
		if (activity != null)
		{
			ActivityTagsCollection tags = null;
			if (additionTags != null)
			{
				tags = new ActivityTagsCollection(additionTags);
			}
			activity.AddEvent(new ActivityEvent("AppExit", timestamp, tags));
		}
	}
}
