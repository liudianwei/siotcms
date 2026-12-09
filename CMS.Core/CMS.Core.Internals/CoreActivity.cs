using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Diagnostics.Generator.Core.Annotations;

namespace CMS.Core.Internals;

[ActivityMapToEventSource(typeof(CoreEventSource), 4)]
internal static class CoreActivity
{
	private static readonly string? version = typeof(CoreActivity).Assembly.GetName().Version?.ToString();

	public static readonly ActivitySource source = new ActivitySource("CMS.Core", version);

	[ActivityMapToEvent(1, "StartMigration", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void StartMigration(string projectId, string projectPath, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		StartMigration(Activity.Current, projectId, projectPath, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\CMS.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\CoreEventSource.ActivityMap.g.cs", "StartMigration", 12);
	}

	[ActivityMapToEvent(1, "StartMigration", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void StartMigration(Activity? activity, string projectId, string projectPath, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (CoreEventSource.Instance.IsEnabled())
		{
			CoreEventSource.Instance.StartMigration(projectId, projectPath);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["projectId"] = projectId;
		activityTagsCollection["projectPath"] = projectPath;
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
		activity.AddEvent(new ActivityEvent("StartMigration", timestamp, activityTagsCollection));
		activity.AddTag("projectId", string.Format("{0}", projectId, projectPath));
	}

	[ActivityMapToEvent(2, "GotPendingMigrationRuntimeDb", new Type[] { typeof(string) })]
	public static void GotPendingMigrationRuntimeDb(string pendingMigrations, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		GotPendingMigrationRuntimeDb(Activity.Current, pendingMigrations, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\CMS.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\CoreEventSource.ActivityMap.g.cs", "GotPendingMigrationRuntimeDb", 52);
	}

	[ActivityMapToEvent(2, "GotPendingMigrationRuntimeDb", new Type[] { typeof(string) })]
	public static void GotPendingMigrationRuntimeDb(Activity? activity, string pendingMigrations, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (CoreEventSource.Instance.IsEnabled())
		{
			CoreEventSource.Instance.GotPendingMigrationRuntimeDb(pendingMigrations);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["pendingMigrations"] = pendingMigrations;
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
		activity.AddEvent(new ActivityEvent("GotPendingMigrationRuntimeDb", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(3, "AppliedMigrationRuntimeDb", new Type[] { typeof(string) })]
	public static void AppliedMigrationRuntimeDb(string appliedMigrations, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		AppliedMigrationRuntimeDb(Activity.Current, appliedMigrations, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\CMS.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\CoreEventSource.ActivityMap.g.cs", "AppliedMigrationRuntimeDb", 90);
	}

	[ActivityMapToEvent(3, "AppliedMigrationRuntimeDb", new Type[] { typeof(string) })]
	public static void AppliedMigrationRuntimeDb(Activity? activity, string appliedMigrations, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (CoreEventSource.Instance.IsEnabled())
		{
			CoreEventSource.Instance.AppliedMigrationRuntimeDb(appliedMigrations);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["appliedMigrations"] = appliedMigrations;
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
		activity.AddEvent(new ActivityEvent("AppliedMigrationRuntimeDb", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(4, "AppliedMigrationRuntimeDbFail", new Type[] { typeof(string) })]
	public static void AppliedMigrationRuntimeDbFail(string exception, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		AppliedMigrationRuntimeDbFail(Activity.Current, exception, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\CMS.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.ActivityMapGenerator\\CoreEventSource.ActivityMap.g.cs", "AppliedMigrationRuntimeDbFail", 128);
	}

	[ActivityMapToEvent(4, "AppliedMigrationRuntimeDbFail", new Type[] { typeof(string) })]
	public static void AppliedMigrationRuntimeDbFail(Activity? activity, string exception, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (CoreEventSource.Instance.IsEnabled())
		{
			CoreEventSource.Instance.AppliedMigrationRuntimeDbFail(exception);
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
		activity.AddEvent(new ActivityEvent("AppliedMigrationRuntimeDbFail", timestamp, activityTagsCollection));
	}
}
