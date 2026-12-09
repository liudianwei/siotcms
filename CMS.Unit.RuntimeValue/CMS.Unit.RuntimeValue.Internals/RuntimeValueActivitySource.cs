using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.RuntimeValue.Models;
using Diagnostics.Generator.Core.Annotations;

namespace CMS.Unit.RuntimeValue.Internals;

[ActivityMapToEventSource(typeof(RuntimeValueEventSource), 31)]
internal static class RuntimeValueActivitySource
{
	public const string ConvertTagName = "CMS.RuntimeValue.Convert";

	public const string WriteTagSourceName = "CMS.RuntimeValue.WriteTag";

	public const string ReadTagSourceName = "CMS.RuntimeValue.ReadTag";

	public const string ReadextTagSourceName = "CMS.RuntimeValue.ReadextTag";

	public const string ChangedSourceName = "CMS.RuntimeValue.Changed";

	public static readonly ActivitySource Source = new ActivitySource("CMS.RuntimeValue", typeof(RuntimeValueActivitySource).Assembly.GetName().Version?.ToString());

	public static readonly ActivitySource ConvertSource = new ActivitySource("CMS.RuntimeValue.Convert", typeof(RuntimeValueActivitySource).Assembly.GetName().Version?.ToString());

	public static readonly ActivitySource WriteTagSource = new ActivitySource("CMS.RuntimeValue.WriteTag", typeof(RuntimeValueActivitySource).Assembly.GetName().Version?.ToString());

	public static readonly ActivitySource ReadTagSource = new ActivitySource("CMS.RuntimeValue.ReadTag", typeof(RuntimeValueActivitySource).Assembly.GetName().Version?.ToString());

	public static readonly ActivitySource ReadextTagSource = new ActivitySource("CMS.RuntimeValue.ReadextTag", typeof(RuntimeValueActivitySource).Assembly.GetName().Version?.ToString());

	public static readonly ActivitySource ChangedSource = new ActivitySource("CMS.RuntimeValue.Changed", typeof(RuntimeValueActivitySource).Assembly.GetName().Version?.ToString());

	[ActivityMapToEvent(1, "BeginProcessChangeData", new Type[] { typeof(string) })]
	public static void BeginProcessChangeData(string traceId, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		BeginProcessChangeData(Activity.Current, traceId, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "BeginProcessChangeData", 12);
	}

	[ActivityMapToEvent(1, "BeginProcessChangeData", new Type[] { typeof(string) })]
	public static void BeginProcessChangeData(Activity? activity, string traceId, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.BeginProcessChangeData(traceId);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["traceId"] = traceId;
		if (additionTags != null)
		{
			foreach (KeyValuePair<string, object> additionTag in additionTags)
			{
				if (additionTag.Key != null)
				{
					activityTagsCollection[additionTag.Key] = additionTag.Value;
				}
			}
		}
		activity.AddEvent(new ActivityEvent("BeginProcessChangeData", timestamp, activityTagsCollection));
		activity.AddTag("traceId", $"{traceId}");
	}

	[ActivityMapToEvent(2, "ProcessChangeDunplicateTraceId", new Type[] { typeof(string) })]
	public static void ProcessChangeDunplicateTraceId(string traceId, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ProcessChangeDunplicateTraceId(Activity.Current, traceId, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "ProcessChangeDunplicateTraceId", 51);
	}

	[ActivityMapToEvent(2, "ProcessChangeDunplicateTraceId", new Type[] { typeof(string) })]
	public static void ProcessChangeDunplicateTraceId(Activity? activity, string traceId, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.ProcessChangeDunplicateTraceId(traceId);
		}
		if (activity != null)
		{
			ActivityTagsCollection tags = null;
			if (additionTags != null)
			{
				tags = new ActivityTagsCollection(additionTags);
			}
			activity.AddEvent(new ActivityEvent("ProcessChangeDunplicateTraceId", timestamp, tags));
		}
	}

	[ActivityMapToEvent(3, "ProcessChangeRequestCancel", new Type[] { typeof(string) })]
	public static void ProcessChangeRequestCancel(string traceId, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ProcessChangeRequestCancel(Activity.Current, traceId, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "ProcessChangeRequestCancel", 81);
	}

	[ActivityMapToEvent(3, "ProcessChangeRequestCancel", new Type[] { typeof(string) })]
	public static void ProcessChangeRequestCancel(Activity? activity, string traceId, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.ProcessChangeRequestCancel(traceId);
		}
		if (activity != null)
		{
			ActivityTagsCollection tags = null;
			if (additionTags != null)
			{
				tags = new ActivityTagsCollection(additionTags);
			}
			activity.AddEvent(new ActivityEvent("ProcessChangeRequestCancel", timestamp, tags));
		}
	}

	[ActivityMapToEvent(4, "ProcessChangeRequestDechannel", new Type[] { typeof(string) })]
	public static void ProcessChangeRequestDechannel(string traceId, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ProcessChangeRequestDechannel(Activity.Current, traceId, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "ProcessChangeRequestDechannel", 111);
	}

	[ActivityMapToEvent(4, "ProcessChangeRequestDechannel", new Type[] { typeof(string) })]
	public static void ProcessChangeRequestDechannel(Activity? activity, string traceId, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.ProcessChangeRequestDechannel(traceId);
		}
		if (activity != null)
		{
			ActivityTagsCollection tags = null;
			if (additionTags != null)
			{
				tags = new ActivityTagsCollection(additionTags);
			}
			activity.AddEvent(new ActivityEvent("ProcessChangeRequestDechannel", timestamp, tags));
		}
	}

	[ActivityMapToEvent(5, "ProcessChangeRequestBeginConvertTag", new Type[]
	{
		typeof(string),
		typeof(int),
		typeof(string),
		typeof(int),
		typeof(string),
		typeof(int)
	})]
	public static void ProcessChangeRequestBeginConvertTag(string traceId, int tagId, string tagName, int type, string from, int quality, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ProcessChangeRequestBeginConvertTag(Activity.Current, traceId, tagId, tagName, type, from, quality, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "ProcessChangeRequestBeginConvertTag", 141);
	}

	[ActivityMapToEvent(5, "ProcessChangeRequestBeginConvertTag", new Type[]
	{
		typeof(string),
		typeof(int),
		typeof(string),
		typeof(int),
		typeof(string),
		typeof(int)
	})]
	public static void ProcessChangeRequestBeginConvertTag(Activity? activity, string traceId, int tagId, string tagName, int type, string from, int quality, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.ProcessChangeRequestBeginConvertTag(traceId, tagId, tagName, type, from, quality);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["tagId"] = tagId;
		activityTagsCollection["tagName"] = tagName;
		activityTagsCollection["type"] = type;
		activityTagsCollection["from"] = from;
		activityTagsCollection["quality"] = quality;
		if (additionTags != null)
		{
			foreach (KeyValuePair<string, object> additionTag in additionTags)
			{
				if (additionTag.Key != null)
				{
					activityTagsCollection[additionTag.Key] = additionTag.Value;
				}
			}
		}
		activity.AddEvent(new ActivityEvent("ProcessChangeRequestBeginConvertTag", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(6, "ProcessChangeRequestReceivedReadonlyTag", new Type[]
	{
		typeof(string),
		typeof(int),
		typeof(string)
	})]
	public static void ProcessChangeRequestReceivedReadonlyTag(string traceId, int tagId, string tagName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ProcessChangeRequestReceivedReadonlyTag(Activity.Current, traceId, tagId, tagName, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "ProcessChangeRequestReceivedReadonlyTag", 183);
	}

	[ActivityMapToEvent(6, "ProcessChangeRequestReceivedReadonlyTag", new Type[]
	{
		typeof(string),
		typeof(int),
		typeof(string)
	})]
	public static void ProcessChangeRequestReceivedReadonlyTag(Activity? activity, string traceId, int tagId, string tagName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.ProcessChangeRequestReceivedReadonlyTag(traceId, tagId, tagName);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["tagId"] = tagId;
		activityTagsCollection["tagName"] = tagName;
		if (additionTags != null)
		{
			foreach (KeyValuePair<string, object> additionTag in additionTags)
			{
				if (additionTag.Key != null)
				{
					activityTagsCollection[additionTag.Key] = additionTag.Value;
				}
			}
		}
		activity.AddEvent(new ActivityEvent("ProcessChangeRequestReceivedReadonlyTag", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(7, "ProcessChangeRequestConvertAnyFail", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void ProcessChangeRequestConvertAnyFail(string traceId, string exception, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ProcessChangeRequestConvertAnyFail(Activity.Current, traceId, exception, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "ProcessChangeRequestConvertAnyFail", 222);
	}

	[ActivityMapToEvent(7, "ProcessChangeRequestConvertAnyFail", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void ProcessChangeRequestConvertAnyFail(Activity? activity, string traceId, string exception, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.ProcessChangeRequestConvertAnyFail(traceId, exception);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["exception"] = exception;
		if (additionTags != null)
		{
			foreach (KeyValuePair<string, object> additionTag in additionTags)
			{
				if (additionTag.Key != null)
				{
					activityTagsCollection[additionTag.Key] = additionTag.Value;
				}
			}
		}
		activity.AddEvent(new ActivityEvent("ProcessChangeRequestConvertAnyFail", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(8, "ProcessChangeRequestTagNotFound", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void ProcessChangeRequestTagNotFound(string traceId, string tagName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ProcessChangeRequestTagNotFound(Activity.Current, traceId, tagName, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "ProcessChangeRequestTagNotFound", 260);
	}

	[ActivityMapToEvent(8, "ProcessChangeRequestTagNotFound", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void ProcessChangeRequestTagNotFound(Activity? activity, string traceId, string tagName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.ProcessChangeRequestTagNotFound(traceId, tagName);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["tagName"] = tagName;
		if (additionTags != null)
		{
			foreach (KeyValuePair<string, object> additionTag in additionTags)
			{
				if (additionTag.Key != null)
				{
					activityTagsCollection[additionTag.Key] = additionTag.Value;
				}
			}
		}
		activity.AddEvent(new ActivityEvent("ProcessChangeRequestTagNotFound", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(9, "ProcessChangeRequestTagToClrFail", new Type[]
	{
		typeof(string),
		typeof(int),
		typeof(string),
		typeof(string)
	})]
	public static void ProcessChangeRequestTagToClrFail(string traceId, int tagId, string tagName, string exception, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ProcessChangeRequestTagToClrFail(Activity.Current, traceId, tagId, tagName, exception, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "ProcessChangeRequestTagToClrFail", 298);
	}

	[ActivityMapToEvent(9, "ProcessChangeRequestTagToClrFail", new Type[]
	{
		typeof(string),
		typeof(int),
		typeof(string),
		typeof(string)
	})]
	public static void ProcessChangeRequestTagToClrFail(Activity? activity, string traceId, int tagId, string tagName, string exception, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.ProcessChangeRequestTagToClrFail(traceId, tagId, tagName, exception);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["tagId"] = tagId;
		activityTagsCollection["tagName"] = tagName;
		activityTagsCollection["exception"] = exception;
		if (additionTags != null)
		{
			foreach (KeyValuePair<string, object> additionTag in additionTags)
			{
				if (additionTag.Key != null)
				{
					activityTagsCollection[additionTag.Key] = additionTag.Value;
				}
			}
		}
		activity.AddEvent(new ActivityEvent("ProcessChangeRequestTagToClrFail", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(10, "ProcessChangeRequestEndProcessed", new Type[]
	{
		typeof(string),
		typeof(int)
	})]
	public static void ProcessChangeRequestEndProcessed(string traceId, int gotResultCount, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ProcessChangeRequestEndProcessed(Activity.Current, traceId, gotResultCount, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "ProcessChangeRequestEndProcessed", 338);
	}

	[ActivityMapToEvent(10, "ProcessChangeRequestEndProcessed", new Type[]
	{
		typeof(string),
		typeof(int)
	})]
	public static void ProcessChangeRequestEndProcessed(Activity? activity, string traceId, int gotResultCount, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.ProcessChangeRequestEndProcessed(traceId, gotResultCount);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["gotResultCount"] = gotResultCount;
		if (additionTags != null)
		{
			foreach (KeyValuePair<string, object> additionTag in additionTags)
			{
				if (additionTag.Key != null)
				{
					activityTagsCollection[additionTag.Key] = additionTag.Value;
				}
			}
		}
		activity.AddEvent(new ActivityEvent("ProcessChangeRequestEndProcessed", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(98, "ProcessChangeDataError", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void ProcessChangeDataError(string traceId, string exception, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ProcessChangeDataError(Activity.Current, traceId, exception, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "ProcessChangeDataError", 376);
	}

	[ActivityMapToEvent(98, "ProcessChangeDataError", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void ProcessChangeDataError(Activity? activity, string traceId, string exception, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.ProcessChangeDataError(traceId, exception);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["exception"] = exception;
		if (additionTags != null)
		{
			foreach (KeyValuePair<string, object> additionTag in additionTags)
			{
				if (additionTag.Key != null)
				{
					activityTagsCollection[additionTag.Key] = additionTag.Value;
				}
			}
		}
		activity.AddEvent(new ActivityEvent("ProcessChangeDataError", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(99, "EndProcessChangeData", new Type[] { typeof(string) })]
	public static void EndProcessChangeData(string traceId, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		EndProcessChangeData(Activity.Current, traceId, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "EndProcessChangeData", 414);
	}

	[ActivityMapToEvent(99, "EndProcessChangeData", new Type[] { typeof(string) })]
	public static void EndProcessChangeData(Activity? activity, string traceId, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.EndProcessChangeData(traceId);
		}
		if (activity != null)
		{
			ActivityTagsCollection tags = null;
			if (additionTags != null)
			{
				tags = new ActivityTagsCollection(additionTags);
			}
			activity.AddEvent(new ActivityEvent("EndProcessChangeData", timestamp, tags));
		}
	}

	[ActivityMapToEvent(301, "PreparedVariables", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void PreparedVariables(string traceId, string tagJson, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		PreparedVariables(Activity.Current, traceId, tagJson, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "PreparedVariables", 444);
	}

	[ActivityMapToEvent(301, "PreparedVariables", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void PreparedVariables(Activity? activity, string traceId, string tagJson, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.PreparedVariables(traceId, tagJson);
		}
		if (activity != null)
		{
			ActivityTagsCollection tags = null;
			if (additionTags != null)
			{
				tags = new ActivityTagsCollection(additionTags);
			}
			activity.AddEvent(new ActivityEvent("PreparedVariables", timestamp, tags));
		}
	}

	[ActivityMapToEvent(302, "VariableWasNothing", new Type[] { typeof(string) })]
	public static void VariableWasNothing(string traceId, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		VariableWasNothing(Activity.Current, traceId, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "VariableWasNothing", 474);
	}

	[ActivityMapToEvent(302, "VariableWasNothing", new Type[] { typeof(string) })]
	public static void VariableWasNothing(Activity? activity, string traceId, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.VariableWasNothing(traceId);
		}
		if (activity != null)
		{
			ActivityTagsCollection tags = null;
			if (additionTags != null)
			{
				tags = new ActivityTagsCollection(additionTags);
			}
			activity.AddEvent(new ActivityEvent("VariableWasNothing", timestamp, tags));
		}
	}

	[ActivityMapToEvent(303, "StartGetLock", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void StartGetLock(string traceId, string tagJson, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		StartGetLock(Activity.Current, traceId, tagJson, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "StartGetLock", 504);
	}

	[ActivityMapToEvent(303, "StartGetLock", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void StartGetLock(Activity? activity, string traceId, string tagJson, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.StartGetLock(traceId, tagJson);
		}
		if (activity != null)
		{
			ActivityTagsCollection tags = null;
			if (additionTags != null)
			{
				tags = new ActivityTagsCollection(additionTags);
			}
			activity.AddEvent(new ActivityEvent("StartGetLock", timestamp, tags));
		}
	}

	[ActivityMapToEvent(304, "GotLock", new Type[] { typeof(string) })]
	public static void GotLock(string traceId, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		GotLock(Activity.Current, traceId, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "GotLock", 534);
	}

	[ActivityMapToEvent(304, "GotLock", new Type[] { typeof(string) })]
	public static void GotLock(Activity? activity, string traceId, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.GotLock(traceId);
		}
		if (activity != null)
		{
			ActivityTagsCollection tags = null;
			if (additionTags != null)
			{
				tags = new ActivityTagsCollection(additionTags);
			}
			activity.AddEvent(new ActivityEvent("GotLock", timestamp, tags));
		}
	}

	[ActivityMapToEvent(305, "ReleasedLock", new Type[] { typeof(string) })]
	public static void ReleasedLock(string traceId, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ReleasedLock(Activity.Current, traceId, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "ReleasedLock", 564);
	}

	[ActivityMapToEvent(305, "ReleasedLock", new Type[] { typeof(string) })]
	public static void ReleasedLock(Activity? activity, string traceId, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.ReleasedLock(traceId);
		}
		if (activity != null)
		{
			ActivityTagsCollection tags = null;
			if (additionTags != null)
			{
				tags = new ActivityTagsCollection(additionTags);
			}
			activity.AddEvent(new ActivityEvent("ReleasedLock", timestamp, tags));
		}
	}

	[ActivityMapToEvent(306, "InnerVairableNotFoundOrReadWriteonly", new Type[]
	{
		typeof(string),
		typeof(string),
		typeof(ReadWriteMode)
	})]
	public static void InnerVairableNotFoundOrReadWriteonly(string traceId, string tagName, ReadWriteMode mode, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		InnerVairableNotFoundOrReadWriteonly(Activity.Current, traceId, tagName, mode, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "InnerVairableNotFoundOrReadWriteonly", 594);
	}

	[ActivityMapToEvent(306, "InnerVairableNotFoundOrReadWriteonly", new Type[]
	{
		typeof(string),
		typeof(string),
		typeof(ReadWriteMode)
	})]
	public static void InnerVairableNotFoundOrReadWriteonly(Activity? activity, string traceId, string tagName, ReadWriteMode mode, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.InnerVairableNotFoundOrReadWriteonly(traceId, tagName, mode);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["tagName"] = tagName;
		activityTagsCollection["mode"] = mode;
		if (additionTags != null)
		{
			foreach (KeyValuePair<string, object> additionTag in additionTags)
			{
				if (additionTag.Key != null)
				{
					activityTagsCollection[additionTag.Key] = additionTag.Value;
				}
			}
		}
		activity.AddEvent(new ActivityEvent("InnerVairableNotFoundOrReadWriteonly", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(307, "InnerSetValue", new Type[]
	{
		typeof(string),
		typeof(int),
		typeof(string),
		typeof(string),
		typeof(string)
	})]
	public static void InnerSetValue(string traceId, int id, string name, string? oldValue, string? newValue, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		InnerSetValue(Activity.Current, traceId, id, name, oldValue, newValue, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "InnerSetValue", 633);
	}

	[ActivityMapToEvent(307, "InnerSetValue", new Type[]
	{
		typeof(string),
		typeof(int),
		typeof(string),
		typeof(string),
		typeof(string)
	})]
	public static void InnerSetValue(Activity? activity, string traceId, int id, string name, string? oldValue, string? newValue, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.InnerSetValue(traceId, id, name, oldValue, newValue);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["id"] = id;
		activityTagsCollection["name"] = name;
		activityTagsCollection["oldValue"] = oldValue;
		activityTagsCollection["newValue"] = newValue;
		if (additionTags != null)
		{
			foreach (KeyValuePair<string, object> additionTag in additionTags)
			{
				if (additionTag.Key != null)
				{
					activityTagsCollection[additionTag.Key] = additionTag.Value;
				}
			}
		}
		activity.AddEvent(new ActivityEvent("InnerSetValue", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(308, "InnerSetValueFail", new Type[]
	{
		typeof(string),
		typeof(int),
		typeof(string),
		typeof(string),
		typeof(string),
		typeof(string)
	})]
	public static void InnerSetValueFail(string traceId, int id, string name, string? oldValue, string? newValue, string? exception, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		InnerSetValueFail(Activity.Current, traceId, id, name, oldValue, newValue, exception, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "InnerSetValueFail", 674);
	}

	[ActivityMapToEvent(308, "InnerSetValueFail", new Type[]
	{
		typeof(string),
		typeof(int),
		typeof(string),
		typeof(string),
		typeof(string),
		typeof(string)
	})]
	public static void InnerSetValueFail(Activity? activity, string traceId, int id, string name, string? oldValue, string? newValue, string? exception, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.InnerSetValueFail(traceId, id, name, oldValue, newValue, exception);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["id"] = id;
		activityTagsCollection["name"] = name;
		activityTagsCollection["oldValue"] = oldValue;
		activityTagsCollection["newValue"] = newValue;
		activityTagsCollection["exception"] = exception;
		if (additionTags != null)
		{
			foreach (KeyValuePair<string, object> additionTag in additionTags)
			{
				if (additionTag.Key != null)
				{
					activityTagsCollection[additionTag.Key] = additionTag.Value;
				}
			}
		}
		activity.AddEvent(new ActivityEvent("InnerSetValueFail", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(309, "InnerSetValueComplated", new Type[]
	{
		typeof(string),
		typeof(int),
		typeof(int),
		typeof(ReadWriteCodeResult)
	})]
	public static void InnerSetValueComplated(string traceId, int succeed, int total, ReadWriteCodeResult result, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		InnerSetValueComplated(Activity.Current, traceId, succeed, total, result, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "InnerSetValueComplated", 716);
	}

	[ActivityMapToEvent(309, "InnerSetValueComplated", new Type[]
	{
		typeof(string),
		typeof(int),
		typeof(int),
		typeof(ReadWriteCodeResult)
	})]
	public static void InnerSetValueComplated(Activity? activity, string traceId, int succeed, int total, ReadWriteCodeResult result, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.InnerSetValueComplated(traceId, succeed, total, result);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["succeed"] = succeed;
		activityTagsCollection["total"] = total;
		activityTagsCollection["result"] = result;
		if (additionTags != null)
		{
			foreach (KeyValuePair<string, object> additionTag in additionTags)
			{
				if (additionTag.Key != null)
				{
					activityTagsCollection[additionTag.Key] = additionTag.Value;
				}
			}
		}
		activity.AddEvent(new ActivityEvent("InnerSetValueComplated", timestamp, activityTagsCollection));
		activity.AddTag("result", string.Format("{3}({1}/{2})", traceId, succeed, total, result));
	}

	[ActivityMapToEvent(310, "InnerAsSystem", new Type[] { typeof(string) })]
	public static void InnerAsSystem(string traceId, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		InnerAsSystem(Activity.Current, traceId, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "InnerAsSystem", 757);
	}

	[ActivityMapToEvent(310, "InnerAsSystem", new Type[] { typeof(string) })]
	public static void InnerAsSystem(Activity? activity, string traceId, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.InnerAsSystem(traceId);
		}
		if (activity != null)
		{
			ActivityTagsCollection tags = null;
			if (additionTags != null)
			{
				tags = new ActivityTagsCollection(additionTags);
			}
			activity.AddEvent(new ActivityEvent("InnerAsSystem", timestamp, tags));
		}
	}

	[ActivityMapToEvent(320, "ExpressionSetVariable", new Type[]
	{
		typeof(string),
		typeof(string),
		typeof(string)
	})]
	public static void ExpressionSetVariable(string traceId, string name, string value, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ExpressionSetVariable(Activity.Current, traceId, name, value, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "ExpressionSetVariable", 787);
	}

	[ActivityMapToEvent(320, "ExpressionSetVariable", new Type[]
	{
		typeof(string),
		typeof(string),
		typeof(string)
	})]
	public static void ExpressionSetVariable(Activity? activity, string traceId, string name, string value, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.ExpressionSetVariable(traceId, name, value);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["name"] = name;
		activityTagsCollection["value"] = value;
		if (additionTags != null)
		{
			foreach (KeyValuePair<string, object> additionTag in additionTags)
			{
				if (additionTag.Key != null)
				{
					activityTagsCollection[additionTag.Key] = additionTag.Value;
				}
			}
		}
		activity.AddEvent(new ActivityEvent("ExpressionSetVariable", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(321, "ExpressionEvalFail", new Type[]
	{
		typeof(string),
		typeof(string),
		typeof(string),
		typeof(string)
	})]
	public static void ExpressionEvalFail(string traceId, string tagName, string expression, string exception, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ExpressionEvalFail(Activity.Current, traceId, tagName, expression, exception, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "ExpressionEvalFail", 826);
	}

	[ActivityMapToEvent(321, "ExpressionEvalFail", new Type[]
	{
		typeof(string),
		typeof(string),
		typeof(string),
		typeof(string)
	})]
	public static void ExpressionEvalFail(Activity? activity, string traceId, string tagName, string expression, string exception, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.ExpressionEvalFail(traceId, tagName, expression, exception);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["tagName"] = tagName;
		activityTagsCollection["expression"] = expression;
		activityTagsCollection["exception"] = exception;
		if (additionTags != null)
		{
			foreach (KeyValuePair<string, object> additionTag in additionTags)
			{
				if (additionTag.Key != null)
				{
					activityTagsCollection[additionTag.Key] = additionTag.Value;
				}
			}
		}
		activity.AddEvent(new ActivityEvent("ExpressionEvalFail", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(322, "ExpressionEvalSucceed", new Type[]
	{
		typeof(string),
		typeof(string),
		typeof(string),
		typeof(string)
	})]
	public static void ExpressionEvalSucceed(string traceId, string tagName, string expression, string result, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ExpressionEvalSucceed(Activity.Current, traceId, tagName, expression, result, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "ExpressionEvalSucceed", 866);
	}

	[ActivityMapToEvent(322, "ExpressionEvalSucceed", new Type[]
	{
		typeof(string),
		typeof(string),
		typeof(string),
		typeof(string)
	})]
	public static void ExpressionEvalSucceed(Activity? activity, string traceId, string tagName, string expression, string result, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.ExpressionEvalSucceed(traceId, tagName, expression, result);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["tagName"] = tagName;
		activityTagsCollection["expression"] = expression;
		activityTagsCollection["result"] = result;
		if (additionTags != null)
		{
			foreach (KeyValuePair<string, object> additionTag in additionTags)
			{
				if (additionTag.Key != null)
				{
					activityTagsCollection[additionTag.Key] = additionTag.Value;
				}
			}
		}
		activity.AddEvent(new ActivityEvent("ExpressionEvalSucceed", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(323, "ExpressionNotFound", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void ExpressionNotFound(string traceId, string tagName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ExpressionNotFound(Activity.Current, traceId, tagName, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "ExpressionNotFound", 906);
	}

	[ActivityMapToEvent(323, "ExpressionNotFound", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void ExpressionNotFound(Activity? activity, string traceId, string tagName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.ExpressionNotFound(traceId, tagName);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["tagName"] = tagName;
		if (additionTags != null)
		{
			foreach (KeyValuePair<string, object> additionTag in additionTags)
			{
				if (additionTag.Key != null)
				{
					activityTagsCollection[additionTag.Key] = additionTag.Value;
				}
			}
		}
		activity.AddEvent(new ActivityEvent("ExpressionNotFound", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(324, "ExpressionWrite", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void ExpressionWrite(string traceId, string tagJson, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ExpressionWrite(Activity.Current, traceId, tagJson, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "ExpressionWrite", 944);
	}

	[ActivityMapToEvent(324, "ExpressionWrite", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void ExpressionWrite(Activity? activity, string traceId, string tagJson, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.ExpressionWrite(traceId, tagJson);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["tagJson"] = tagJson;
		if (additionTags != null)
		{
			foreach (KeyValuePair<string, object> additionTag in additionTags)
			{
				if (additionTag.Key != null)
				{
					activityTagsCollection[additionTag.Key] = additionTag.Value;
				}
			}
		}
		activity.AddEvent(new ActivityEvent("ExpressionWrite", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(325, "ExpressionReceivedTagChanged", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void ExpressionReceivedTagChanged(string traceId, string tagJson, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ExpressionReceivedTagChanged(Activity.Current, traceId, tagJson, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "ExpressionReceivedTagChanged", 982);
	}

	[ActivityMapToEvent(325, "ExpressionReceivedTagChanged", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void ExpressionReceivedTagChanged(Activity? activity, string traceId, string tagJson, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.ExpressionReceivedTagChanged(traceId, tagJson);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["tagJson"] = tagJson;
		if (additionTags != null)
		{
			foreach (KeyValuePair<string, object> additionTag in additionTags)
			{
				if (additionTag.Key != null)
				{
					activityTagsCollection[additionTag.Key] = additionTag.Value;
				}
			}
		}
		activity.AddEvent(new ActivityEvent("ExpressionReceivedTagChanged", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(326, "ExpressionReceivedSkip", new Type[] { typeof(string) })]
	public static void ExpressionReceivedSkip(string traceId, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ExpressionReceivedSkip(Activity.Current, traceId, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "ExpressionReceivedSkip", 1020);
	}

	[ActivityMapToEvent(326, "ExpressionReceivedSkip", new Type[] { typeof(string) })]
	public static void ExpressionReceivedSkip(Activity? activity, string traceId, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.ExpressionReceivedSkip(traceId);
		}
		if (activity != null)
		{
			ActivityTagsCollection tags = null;
			if (additionTags != null)
			{
				tags = new ActivityTagsCollection(additionTags);
			}
			activity.AddEvent(new ActivityEvent("ExpressionReceivedSkip", timestamp, tags));
		}
	}

	[ActivityMapToEvent(327, "ExpressionReceivedStartCalcValue", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void ExpressionReceivedStartCalcValue(string traceId, string names, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ExpressionReceivedStartCalcValue(Activity.Current, traceId, names, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "ExpressionReceivedStartCalcValue", 1050);
	}

	[ActivityMapToEvent(327, "ExpressionReceivedStartCalcValue", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void ExpressionReceivedStartCalcValue(Activity? activity, string traceId, string names, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.ExpressionReceivedStartCalcValue(traceId, names);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["names"] = names;
		if (additionTags != null)
		{
			foreach (KeyValuePair<string, object> additionTag in additionTags)
			{
				if (additionTag.Key != null)
				{
					activityTagsCollection[additionTag.Key] = additionTag.Value;
				}
			}
		}
		activity.AddEvent(new ActivityEvent("ExpressionReceivedStartCalcValue", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(328, "ExpressionReceivedCalcComplated", new Type[] { typeof(string) })]
	public static void ExpressionReceivedCalcComplated(string traceId, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ExpressionReceivedCalcComplated(Activity.Current, traceId, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\RuntimeValueEventSource.ActivityMap.g.cs", "ExpressionReceivedCalcComplated", 1088);
	}

	[ActivityMapToEvent(328, "ExpressionReceivedCalcComplated", new Type[] { typeof(string) })]
	public static void ExpressionReceivedCalcComplated(Activity? activity, string traceId, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (RuntimeValueEventSource.Instance.IsEnabled())
		{
			RuntimeValueEventSource.Instance.ExpressionReceivedCalcComplated(traceId);
		}
		if (activity != null)
		{
			ActivityTagsCollection tags = null;
			if (additionTags != null)
			{
				tags = new ActivityTagsCollection(additionTags);
			}
			activity.AddEvent(new ActivityEvent("ExpressionReceivedCalcComplated", timestamp, tags));
		}
	}
}
