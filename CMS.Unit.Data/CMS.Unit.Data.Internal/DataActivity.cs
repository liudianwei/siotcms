using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Diagnostics.Generator.Core.Annotations;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Data.Internal;

[ActivityMapToEventSource(typeof(DataEventSource), 41)]
internal static class DataActivity
{
	public static readonly string? Version = typeof(DataActivity).Assembly.GetName()?.Version?.ToString();

	public static readonly ActivitySource source = new ActivitySource("cms.data", Version);

	[ActivityMapToEvent(1, "ExportCsvStart", new Type[] { typeof(string) })]
	public static void ExportCsvStart(string? tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ExportCsvStart(Activity.Current, tableName, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExportCsvStart", 12);
	}

	[ActivityMapToEvent(1, "ExportCsvStart", new Type[] { typeof(string) })]
	public static void ExportCsvStart(Activity? activity, string? tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.ExportCsvStart(tableName);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["tableName"] = tableName;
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
		activity.AddEvent(new ActivityEvent("ExportCsvStart", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(1, "ExportCsvStart", new Type[] { typeof(string) })]
	public static void ExportCsvStart(ILogger logger, string? tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExportCsvStart(logger, tableName);
		ExportCsvStart(Activity.Current, tableName, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExportCsvStart", 49);
	}

	[ActivityMapToEvent(1, "ExportCsvStart", new Type[] { typeof(string) })]
	public static void ExportCsvStart(ILogger logger, Activity? activity, string? tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExportCsvStart(logger, tableName);
		ExportCsvStart(activity, tableName, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExportCsvStart", 56);
	}

	[ActivityMapToEvent(2, "ExportCsvFail", new Type[]
	{
		typeof(string),
		typeof(Exception)
	})]
	public static void ExportCsvFail(string? tableName, Exception exception, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ExportCsvFail(Activity.Current, tableName, exception, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExportCsvFail", 64);
	}

	[ActivityMapToEvent(2, "ExportCsvFail", new Type[]
	{
		typeof(string),
		typeof(Exception)
	})]
	public static void ExportCsvFail(Activity? activity, string? tableName, Exception exception, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.ExportCsvFail(tableName, exception?.ToString());
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["tableName"] = tableName;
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
		activity.AddEvent(new ActivityEvent("ExportCsvFail", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(2, "ExportCsvFail", new Type[]
	{
		typeof(string),
		typeof(Exception)
	})]
	public static void ExportCsvFail(ILogger logger, string? tableName, Exception exception, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExportCsvFail(logger, tableName, exception);
		ExportCsvFail(Activity.Current, tableName, exception, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExportCsvFail", 102);
	}

	[ActivityMapToEvent(2, "ExportCsvFail", new Type[]
	{
		typeof(string),
		typeof(Exception)
	})]
	public static void ExportCsvFail(ILogger logger, Activity? activity, string? tableName, Exception exception, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExportCsvFail(logger, tableName, exception);
		ExportCsvFail(activity, tableName, exception, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExportCsvFail", 109);
	}

	[ActivityMapToEvent(3, "ExportCsvTableNotFound", new Type[] { typeof(string) })]
	public static void ExportCsvTableNotFound(string? tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ExportCsvTableNotFound(Activity.Current, tableName, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExportCsvTableNotFound", 117);
	}

	[ActivityMapToEvent(3, "ExportCsvTableNotFound", new Type[] { typeof(string) })]
	public static void ExportCsvTableNotFound(Activity? activity, string? tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.ExportCsvTableNotFound(tableName);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["tableName"] = tableName;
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
		activity.AddEvent(new ActivityEvent("ExportCsvTableNotFound", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(3, "ExportCsvTableNotFound", new Type[] { typeof(string) })]
	public static void ExportCsvTableNotFound(ILogger logger, string? tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExportCsvTableNotFound(logger, tableName);
		ExportCsvTableNotFound(Activity.Current, tableName, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExportCsvTableNotFound", 154);
	}

	[ActivityMapToEvent(3, "ExportCsvTableNotFound", new Type[] { typeof(string) })]
	public static void ExportCsvTableNotFound(ILogger logger, Activity? activity, string? tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExportCsvTableNotFound(logger, tableName);
		ExportCsvTableNotFound(activity, tableName, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExportCsvTableNotFound", 161);
	}

	[ActivityMapToEvent(4, "ExportCsvExecutingSql", new Type[] { typeof(string) })]
	public static void ExportCsvExecutingSql(string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ExportCsvExecutingSql(Activity.Current, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExportCsvExecutingSql", 169);
	}

	[ActivityMapToEvent(4, "ExportCsvExecutingSql", new Type[] { typeof(string) })]
	public static void ExportCsvExecutingSql(Activity? activity, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.ExportCsvExecutingSql(sql);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["sql"] = sql;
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
		activity.AddEvent(new ActivityEvent("ExportCsvExecutingSql", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(4, "ExportCsvExecutingSql", new Type[] { typeof(string) })]
	public static void ExportCsvExecutingSql(ILogger logger, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExportCsvExecutingSql(logger, sql);
		ExportCsvExecutingSql(Activity.Current, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExportCsvExecutingSql", 206);
	}

	[ActivityMapToEvent(4, "ExportCsvExecutingSql", new Type[] { typeof(string) })]
	public static void ExportCsvExecutingSql(ILogger logger, Activity? activity, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExportCsvExecutingSql(logger, sql);
		ExportCsvExecutingSql(activity, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExportCsvExecutingSql", 213);
	}

	[ActivityMapToEvent(5, "ExportCsvDone", new Type[]
	{
		typeof(string),
		typeof(int)
	})]
	public static void ExportCsvDone(string? tableName, int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ExportCsvDone(Activity.Current, tableName, count, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExportCsvDone", 221);
	}

	[ActivityMapToEvent(5, "ExportCsvDone", new Type[]
	{
		typeof(string),
		typeof(int)
	})]
	public static void ExportCsvDone(Activity? activity, string? tableName, int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.ExportCsvDone(tableName, count);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["tableName"] = tableName;
		activityTagsCollection["count"] = count;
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
		activity.AddEvent(new ActivityEvent("ExportCsvDone", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(5, "ExportCsvDone", new Type[]
	{
		typeof(string),
		typeof(int)
	})]
	public static void ExportCsvDone(ILogger logger, string? tableName, int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExportCsvDone(logger, tableName, count);
		ExportCsvDone(Activity.Current, tableName, count, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExportCsvDone", 259);
	}

	[ActivityMapToEvent(5, "ExportCsvDone", new Type[]
	{
		typeof(string),
		typeof(int)
	})]
	public static void ExportCsvDone(ILogger logger, Activity? activity, string? tableName, int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExportCsvDone(logger, tableName, count);
		ExportCsvDone(activity, tableName, count, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExportCsvDone", 266);
	}

	[ActivityMapToEvent(100, "ImportCsvStart", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void ImportCsvStart(string? tableName, string? csvFile, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ImportCsvStart(Activity.Current, tableName, csvFile, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ImportCsvStart", 274);
	}

	[ActivityMapToEvent(100, "ImportCsvStart", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void ImportCsvStart(Activity? activity, string? tableName, string? csvFile, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.ImportCsvStart(tableName, csvFile);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["tableName"] = tableName;
		activityTagsCollection["csvFile"] = csvFile;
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
		activity.AddEvent(new ActivityEvent("ImportCsvStart", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(100, "ImportCsvStart", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void ImportCsvStart(ILogger logger, string? tableName, string? csvFile, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ImportCsvStart(logger, tableName, csvFile);
		ImportCsvStart(Activity.Current, tableName, csvFile, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ImportCsvStart", 312);
	}

	[ActivityMapToEvent(100, "ImportCsvStart", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void ImportCsvStart(ILogger logger, Activity? activity, string? tableName, string? csvFile, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ImportCsvStart(logger, tableName, csvFile);
		ImportCsvStart(activity, tableName, csvFile, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ImportCsvStart", 319);
	}

	[ActivityMapToEvent(101, "ImportCsvTableNotFound", new Type[] { typeof(string) })]
	public static void ImportCsvTableNotFound(string? tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ImportCsvTableNotFound(Activity.Current, tableName, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ImportCsvTableNotFound", 327);
	}

	[ActivityMapToEvent(101, "ImportCsvTableNotFound", new Type[] { typeof(string) })]
	public static void ImportCsvTableNotFound(Activity? activity, string? tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.ImportCsvTableNotFound(tableName);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["tableName"] = tableName;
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
		activity.AddEvent(new ActivityEvent("ImportCsvTableNotFound", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(101, "ImportCsvTableNotFound", new Type[] { typeof(string) })]
	public static void ImportCsvTableNotFound(ILogger logger, string? tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ImportCsvTableNotFound(logger, tableName);
		ImportCsvTableNotFound(Activity.Current, tableName, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ImportCsvTableNotFound", 364);
	}

	[ActivityMapToEvent(101, "ImportCsvTableNotFound", new Type[] { typeof(string) })]
	public static void ImportCsvTableNotFound(ILogger logger, Activity? activity, string? tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ImportCsvTableNotFound(logger, tableName);
		ImportCsvTableNotFound(activity, tableName, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ImportCsvTableNotFound", 371);
	}

	[ActivityMapToEvent(102, "ImportCsvFileNoData", new Type[] { })]
	public static void ImportCsvFileNoData(DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ImportCsvFileNoData(Activity.Current, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ImportCsvFileNoData", 379);
	}

	[ActivityMapToEvent(102, "ImportCsvFileNoData", new Type[] { })]
	public static void ImportCsvFileNoData(Activity? activity, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.ImportCsvFileNoData();
		}
		if (activity != null)
		{
			ActivityTagsCollection tags = null;
			if (additionTags != null)
			{
				tags = new ActivityTagsCollection(additionTags);
			}
			activity.AddEvent(new ActivityEvent("ImportCsvFileNoData", timestamp, tags));
		}
	}

	[ActivityMapToEvent(102, "ImportCsvFileNoData", new Type[] { })]
	public static void ImportCsvFileNoData(ILogger logger, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ImportCsvFileNoData(logger);
		ImportCsvFileNoData(Activity.Current, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ImportCsvFileNoData", 408);
	}

	[ActivityMapToEvent(102, "ImportCsvFileNoData", new Type[] { })]
	public static void ImportCsvFileNoData(ILogger logger, Activity? activity, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ImportCsvFileNoData(logger);
		ImportCsvFileNoData(activity, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ImportCsvFileNoData", 415);
	}

	[ActivityMapToEvent(103, "ImportCsvColumnNotMatch", new Type[]
	{
		typeof(int),
		typeof(int)
	})]
	public static void ImportCsvColumnNotMatch(int tableColumn, int csvColumn, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ImportCsvColumnNotMatch(Activity.Current, tableColumn, csvColumn, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ImportCsvColumnNotMatch", 423);
	}

	[ActivityMapToEvent(103, "ImportCsvColumnNotMatch", new Type[]
	{
		typeof(int),
		typeof(int)
	})]
	public static void ImportCsvColumnNotMatch(Activity? activity, int tableColumn, int csvColumn, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.ImportCsvColumnNotMatch(tableColumn, csvColumn);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["tableColumn"] = tableColumn;
		activityTagsCollection["csvColumn"] = csvColumn;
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
		activity.AddEvent(new ActivityEvent("ImportCsvColumnNotMatch", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(103, "ImportCsvColumnNotMatch", new Type[]
	{
		typeof(int),
		typeof(int)
	})]
	public static void ImportCsvColumnNotMatch(ILogger logger, int tableColumn, int csvColumn, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ImportCsvColumnNotMatch(logger, tableColumn, csvColumn);
		ImportCsvColumnNotMatch(Activity.Current, tableColumn, csvColumn, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ImportCsvColumnNotMatch", 461);
	}

	[ActivityMapToEvent(103, "ImportCsvColumnNotMatch", new Type[]
	{
		typeof(int),
		typeof(int)
	})]
	public static void ImportCsvColumnNotMatch(ILogger logger, Activity? activity, int tableColumn, int csvColumn, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ImportCsvColumnNotMatch(logger, tableColumn, csvColumn);
		ImportCsvColumnNotMatch(activity, tableColumn, csvColumn, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ImportCsvColumnNotMatch", 468);
	}

	[ActivityMapToEvent(104, "ImportCsvCommited", new Type[] { typeof(int) })]
	public static void ImportCsvCommited(int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ImportCsvCommited(Activity.Current, count, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ImportCsvCommited", 476);
	}

	[ActivityMapToEvent(104, "ImportCsvCommited", new Type[] { typeof(int) })]
	public static void ImportCsvCommited(Activity? activity, int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.ImportCsvCommited(count);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["count"] = count;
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
		activity.AddEvent(new ActivityEvent("ImportCsvCommited", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(104, "ImportCsvCommited", new Type[] { typeof(int) })]
	public static void ImportCsvCommited(ILogger logger, int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ImportCsvCommited(logger, count);
		ImportCsvCommited(Activity.Current, count, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ImportCsvCommited", 513);
	}

	[ActivityMapToEvent(104, "ImportCsvCommited", new Type[] { typeof(int) })]
	public static void ImportCsvCommited(ILogger logger, Activity? activity, int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ImportCsvCommited(logger, count);
		ImportCsvCommited(activity, count, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ImportCsvCommited", 520);
	}

	[ActivityMapToEvent(105, "ImportCsvFail", new Type[] { typeof(Exception) })]
	public static void ImportCsvFail(Exception ex, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ImportCsvFail(Activity.Current, ex, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ImportCsvFail", 528);
	}

	[ActivityMapToEvent(105, "ImportCsvFail", new Type[] { typeof(Exception) })]
	public static void ImportCsvFail(Activity? activity, Exception ex, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.ImportCsvFail(ex?.ToString());
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["ex"] = ex;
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
		activity.AddEvent(new ActivityEvent("ImportCsvFail", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(105, "ImportCsvFail", new Type[] { typeof(Exception) })]
	public static void ImportCsvFail(ILogger logger, Exception ex, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ImportCsvFail(logger, ex);
		ImportCsvFail(Activity.Current, ex, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ImportCsvFail", 565);
	}

	[ActivityMapToEvent(105, "ImportCsvFail", new Type[] { typeof(Exception) })]
	public static void ImportCsvFail(ILogger logger, Activity? activity, Exception ex, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ImportCsvFail(logger, ex);
		ImportCsvFail(activity, ex, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ImportCsvFail", 572);
	}

	[ActivityMapToEvent(106, "ImportCsvFailWithSql", new Type[] { typeof(string) })]
	public static void ImportCsvFailWithSql(string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ImportCsvFailWithSql(Activity.Current, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ImportCsvFailWithSql", 580);
	}

	[ActivityMapToEvent(106, "ImportCsvFailWithSql", new Type[] { typeof(string) })]
	public static void ImportCsvFailWithSql(Activity? activity, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.ImportCsvFailWithSql(sql);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["sql"] = sql;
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
		activity.AddEvent(new ActivityEvent("ImportCsvFailWithSql", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(106, "ImportCsvFailWithSql", new Type[] { typeof(string) })]
	public static void ImportCsvFailWithSql(ILogger logger, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ImportCsvFailWithSql(logger, sql);
		ImportCsvFailWithSql(Activity.Current, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ImportCsvFailWithSql", 617);
	}

	[ActivityMapToEvent(106, "ImportCsvFailWithSql", new Type[] { typeof(string) })]
	public static void ImportCsvFailWithSql(ILogger logger, Activity? activity, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ImportCsvFailWithSql(logger, sql);
		ImportCsvFailWithSql(activity, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ImportCsvFailWithSql", 624);
	}

	[ActivityMapToEvent(200, "QueryReadFromSql", new Type[] { typeof(string) })]
	public static void QueryReadFromSql(string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		QueryReadFromSql(Activity.Current, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "QueryReadFromSql", 632);
	}

	[ActivityMapToEvent(200, "QueryReadFromSql", new Type[] { typeof(string) })]
	public static void QueryReadFromSql(Activity? activity, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.QueryReadFromSql(sql);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["sql"] = sql;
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
		activity.AddEvent(new ActivityEvent("QueryReadFromSql", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(200, "QueryReadFromSql", new Type[] { typeof(string) })]
	public static void QueryReadFromSql(ILogger logger, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.QueryReadFromSql(logger, sql);
		QueryReadFromSql(Activity.Current, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "QueryReadFromSql", 669);
	}

	[ActivityMapToEvent(200, "QueryReadFromSql", new Type[] { typeof(string) })]
	public static void QueryReadFromSql(ILogger logger, Activity? activity, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.QueryReadFromSql(logger, sql);
		QueryReadFromSql(activity, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "QueryReadFromSql", 676);
	}

	[ActivityMapToEvent(201, "QueryGotData", new Type[] { typeof(int) })]
	public static void QueryGotData(int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		QueryGotData(Activity.Current, count, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "QueryGotData", 684);
	}

	[ActivityMapToEvent(201, "QueryGotData", new Type[] { typeof(int) })]
	public static void QueryGotData(Activity? activity, int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.QueryGotData(count);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["count"] = count;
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
		activity.AddEvent(new ActivityEvent("QueryGotData", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(201, "QueryGotData", new Type[] { typeof(int) })]
	public static void QueryGotData(ILogger logger, int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.QueryGotData(logger, count);
		QueryGotData(Activity.Current, count, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "QueryGotData", 721);
	}

	[ActivityMapToEvent(201, "QueryGotData", new Type[] { typeof(int) })]
	public static void QueryGotData(ILogger logger, Activity? activity, int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.QueryGotData(logger, count);
		QueryGotData(activity, count, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "QueryGotData", 728);
	}

	[ActivityMapToEvent(202, "QueryFail", new Type[] { typeof(Exception) })]
	public static void QueryFail(Exception ex, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		QueryFail(Activity.Current, ex, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "QueryFail", 736);
	}

	[ActivityMapToEvent(202, "QueryFail", new Type[] { typeof(Exception) })]
	public static void QueryFail(Activity? activity, Exception ex, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.QueryFail(ex?.ToString());
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["ex"] = ex;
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
		activity.AddEvent(new ActivityEvent("QueryFail", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(202, "QueryFail", new Type[] { typeof(Exception) })]
	public static void QueryFail(ILogger logger, Exception ex, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.QueryFail(logger, ex);
		QueryFail(Activity.Current, ex, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "QueryFail", 773);
	}

	[ActivityMapToEvent(202, "QueryFail", new Type[] { typeof(Exception) })]
	public static void QueryFail(ILogger logger, Activity? activity, Exception ex, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.QueryFail(logger, ex);
		QueryFail(activity, ex, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "QueryFail", 780);
	}

	[ActivityMapToEvent(300, "ExecuteModifyFail", new Type[] { typeof(Exception) })]
	public static void ExecuteModifyFail(Exception ex, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ExecuteModifyFail(Activity.Current, ex, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExecuteModifyFail", 788);
	}

	[ActivityMapToEvent(300, "ExecuteModifyFail", new Type[] { typeof(Exception) })]
	public static void ExecuteModifyFail(Activity? activity, Exception ex, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.ExecuteModifyFail(ex?.ToString());
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["ex"] = ex;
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
		activity.AddEvent(new ActivityEvent("ExecuteModifyFail", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(300, "ExecuteModifyFail", new Type[] { typeof(Exception) })]
	public static void ExecuteModifyFail(ILogger logger, Exception ex, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExecuteModifyFail(logger, ex);
		ExecuteModifyFail(Activity.Current, ex, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExecuteModifyFail", 825);
	}

	[ActivityMapToEvent(300, "ExecuteModifyFail", new Type[] { typeof(Exception) })]
	public static void ExecuteModifyFail(ILogger logger, Activity? activity, Exception ex, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExecuteModifyFail(logger, ex);
		ExecuteModifyFail(activity, ex, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExecuteModifyFail", 832);
	}

	[ActivityMapToEvent(301, "ExecuteModifyDone", new Type[] { typeof(int) })]
	public static void ExecuteModifyDone(int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ExecuteModifyDone(Activity.Current, count, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExecuteModifyDone", 840);
	}

	[ActivityMapToEvent(301, "ExecuteModifyDone", new Type[] { typeof(int) })]
	public static void ExecuteModifyDone(Activity? activity, int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.ExecuteModifyDone(count);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["count"] = count;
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
		activity.AddEvent(new ActivityEvent("ExecuteModifyDone", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(301, "ExecuteModifyDone", new Type[] { typeof(int) })]
	public static void ExecuteModifyDone(ILogger logger, int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExecuteModifyDone(logger, count);
		ExecuteModifyDone(Activity.Current, count, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExecuteModifyDone", 877);
	}

	[ActivityMapToEvent(301, "ExecuteModifyDone", new Type[] { typeof(int) })]
	public static void ExecuteModifyDone(ILogger logger, Activity? activity, int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExecuteModifyDone(logger, count);
		ExecuteModifyDone(activity, count, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExecuteModifyDone", 884);
	}

	[ActivityMapToEvent(302, "ExecuteModifyDeleteSql", new Type[] { typeof(string) })]
	public static void ExecuteModifyDeleteSql(string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ExecuteModifyDeleteSql(Activity.Current, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExecuteModifyDeleteSql", 892);
	}

	[ActivityMapToEvent(302, "ExecuteModifyDeleteSql", new Type[] { typeof(string) })]
	public static void ExecuteModifyDeleteSql(Activity? activity, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.ExecuteModifyDeleteSql(sql);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["sql"] = sql;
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
		activity.AddEvent(new ActivityEvent("ExecuteModifyDeleteSql", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(302, "ExecuteModifyDeleteSql", new Type[] { typeof(string) })]
	public static void ExecuteModifyDeleteSql(ILogger logger, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExecuteModifyDeleteSql(logger, sql);
		ExecuteModifyDeleteSql(Activity.Current, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExecuteModifyDeleteSql", 929);
	}

	[ActivityMapToEvent(302, "ExecuteModifyDeleteSql", new Type[] { typeof(string) })]
	public static void ExecuteModifyDeleteSql(ILogger logger, Activity? activity, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExecuteModifyDeleteSql(logger, sql);
		ExecuteModifyDeleteSql(activity, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExecuteModifyDeleteSql", 936);
	}

	[ActivityMapToEvent(303, "ExecuteModifyUpdateSql", new Type[] { typeof(string) })]
	public static void ExecuteModifyUpdateSql(string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ExecuteModifyUpdateSql(Activity.Current, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExecuteModifyUpdateSql", 944);
	}

	[ActivityMapToEvent(303, "ExecuteModifyUpdateSql", new Type[] { typeof(string) })]
	public static void ExecuteModifyUpdateSql(Activity? activity, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.ExecuteModifyUpdateSql(sql);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["sql"] = sql;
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
		activity.AddEvent(new ActivityEvent("ExecuteModifyUpdateSql", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(303, "ExecuteModifyUpdateSql", new Type[] { typeof(string) })]
	public static void ExecuteModifyUpdateSql(ILogger logger, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExecuteModifyUpdateSql(logger, sql);
		ExecuteModifyUpdateSql(Activity.Current, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExecuteModifyUpdateSql", 981);
	}

	[ActivityMapToEvent(303, "ExecuteModifyUpdateSql", new Type[] { typeof(string) })]
	public static void ExecuteModifyUpdateSql(ILogger logger, Activity? activity, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExecuteModifyUpdateSql(logger, sql);
		ExecuteModifyUpdateSql(activity, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExecuteModifyUpdateSql", 988);
	}

	[ActivityMapToEvent(304, "ExecuteModifyInsertSql", new Type[] { typeof(string) })]
	public static void ExecuteModifyInsertSql(string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ExecuteModifyInsertSql(Activity.Current, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExecuteModifyInsertSql", 996);
	}

	[ActivityMapToEvent(304, "ExecuteModifyInsertSql", new Type[] { typeof(string) })]
	public static void ExecuteModifyInsertSql(Activity? activity, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.ExecuteModifyInsertSql(sql);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["sql"] = sql;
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
		activity.AddEvent(new ActivityEvent("ExecuteModifyInsertSql", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(304, "ExecuteModifyInsertSql", new Type[] { typeof(string) })]
	public static void ExecuteModifyInsertSql(ILogger logger, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExecuteModifyInsertSql(logger, sql);
		ExecuteModifyInsertSql(Activity.Current, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExecuteModifyInsertSql", 1033);
	}

	[ActivityMapToEvent(304, "ExecuteModifyInsertSql", new Type[] { typeof(string) })]
	public static void ExecuteModifyInsertSql(ILogger logger, Activity? activity, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExecuteModifyInsertSql(logger, sql);
		ExecuteModifyInsertSql(activity, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExecuteModifyInsertSql", 1040);
	}

	[ActivityMapToEvent(305, "ExecuteModifyTableNotFound", new Type[] { typeof(string) })]
	public static void ExecuteModifyTableNotFound(string tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ExecuteModifyTableNotFound(Activity.Current, tableName, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExecuteModifyTableNotFound", 1048);
	}

	[ActivityMapToEvent(305, "ExecuteModifyTableNotFound", new Type[] { typeof(string) })]
	public static void ExecuteModifyTableNotFound(Activity? activity, string tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.ExecuteModifyTableNotFound(tableName);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["tableName"] = tableName;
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
		activity.AddEvent(new ActivityEvent("ExecuteModifyTableNotFound", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(305, "ExecuteModifyTableNotFound", new Type[] { typeof(string) })]
	public static void ExecuteModifyTableNotFound(ILogger logger, string tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExecuteModifyTableNotFound(logger, tableName);
		ExecuteModifyTableNotFound(Activity.Current, tableName, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExecuteModifyTableNotFound", 1085);
	}

	[ActivityMapToEvent(305, "ExecuteModifyTableNotFound", new Type[] { typeof(string) })]
	public static void ExecuteModifyTableNotFound(ILogger logger, Activity? activity, string tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExecuteModifyTableNotFound(logger, tableName);
		ExecuteModifyTableNotFound(activity, tableName, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExecuteModifyTableNotFound", 1092);
	}

	[ActivityMapToEvent(306, "ExecuteModifyTableColumnNotFound", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void ExecuteModifyTableColumnNotFound(string tableName, string column, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ExecuteModifyTableColumnNotFound(Activity.Current, tableName, column, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExecuteModifyTableColumnNotFound", 1100);
	}

	[ActivityMapToEvent(306, "ExecuteModifyTableColumnNotFound", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void ExecuteModifyTableColumnNotFound(Activity? activity, string tableName, string column, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.ExecuteModifyTableColumnNotFound(tableName, column);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["tableName"] = tableName;
		activityTagsCollection["column"] = column;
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
		activity.AddEvent(new ActivityEvent("ExecuteModifyTableColumnNotFound", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(306, "ExecuteModifyTableColumnNotFound", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void ExecuteModifyTableColumnNotFound(ILogger logger, string tableName, string column, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExecuteModifyTableColumnNotFound(logger, tableName, column);
		ExecuteModifyTableColumnNotFound(Activity.Current, tableName, column, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExecuteModifyTableColumnNotFound", 1138);
	}

	[ActivityMapToEvent(306, "ExecuteModifyTableColumnNotFound", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void ExecuteModifyTableColumnNotFound(ILogger logger, Activity? activity, string tableName, string column, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExecuteModifyTableColumnNotFound(logger, tableName, column);
		ExecuteModifyTableColumnNotFound(activity, tableName, column, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "ExecuteModifyTableColumnNotFound", 1145);
	}

	[ActivityMapToEvent(400, "UpdateTableNotFound", new Type[] { typeof(string) })]
	public static void UpdateTableNotFound(string tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		UpdateTableNotFound(Activity.Current, tableName, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "UpdateTableNotFound", 1153);
	}

	[ActivityMapToEvent(400, "UpdateTableNotFound", new Type[] { typeof(string) })]
	public static void UpdateTableNotFound(Activity? activity, string tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.UpdateTableNotFound(tableName);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["tableName"] = tableName;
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
		activity.AddEvent(new ActivityEvent("UpdateTableNotFound", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(400, "UpdateTableNotFound", new Type[] { typeof(string) })]
	public static void UpdateTableNotFound(ILogger logger, string tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.UpdateTableNotFound(logger, tableName);
		UpdateTableNotFound(Activity.Current, tableName, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "UpdateTableNotFound", 1190);
	}

	[ActivityMapToEvent(400, "UpdateTableNotFound", new Type[] { typeof(string) })]
	public static void UpdateTableNotFound(ILogger logger, Activity? activity, string tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.UpdateTableNotFound(logger, tableName);
		UpdateTableNotFound(activity, tableName, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "UpdateTableNotFound", 1197);
	}

	[ActivityMapToEvent(401, "UpdateTableColumnNotFound", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void UpdateTableColumnNotFound(string tableName, string column, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		UpdateTableColumnNotFound(Activity.Current, tableName, column, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "UpdateTableColumnNotFound", 1205);
	}

	[ActivityMapToEvent(401, "UpdateTableColumnNotFound", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void UpdateTableColumnNotFound(Activity? activity, string tableName, string column, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.UpdateTableColumnNotFound(tableName, column);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["tableName"] = tableName;
		activityTagsCollection["column"] = column;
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
		activity.AddEvent(new ActivityEvent("UpdateTableColumnNotFound", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(401, "UpdateTableColumnNotFound", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void UpdateTableColumnNotFound(ILogger logger, string tableName, string column, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.UpdateTableColumnNotFound(logger, tableName, column);
		UpdateTableColumnNotFound(Activity.Current, tableName, column, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "UpdateTableColumnNotFound", 1243);
	}

	[ActivityMapToEvent(401, "UpdateTableColumnNotFound", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void UpdateTableColumnNotFound(ILogger logger, Activity? activity, string tableName, string column, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.UpdateTableColumnNotFound(logger, tableName, column);
		UpdateTableColumnNotFound(activity, tableName, column, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "UpdateTableColumnNotFound", 1250);
	}

	[ActivityMapToEvent(402, "UpdateTableFail", new Type[] { typeof(Exception) })]
	public static void UpdateTableFail(Exception exception, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		UpdateTableFail(Activity.Current, exception, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "UpdateTableFail", 1258);
	}

	[ActivityMapToEvent(402, "UpdateTableFail", new Type[] { typeof(Exception) })]
	public static void UpdateTableFail(Activity? activity, Exception exception, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.UpdateTableFail(exception?.ToString());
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
		activity.AddEvent(new ActivityEvent("UpdateTableFail", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(402, "UpdateTableFail", new Type[] { typeof(Exception) })]
	public static void UpdateTableFail(ILogger logger, Exception exception, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.UpdateTableFail(logger, exception);
		UpdateTableFail(Activity.Current, exception, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "UpdateTableFail", 1295);
	}

	[ActivityMapToEvent(402, "UpdateTableFail", new Type[] { typeof(Exception) })]
	public static void UpdateTableFail(ILogger logger, Activity? activity, Exception exception, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.UpdateTableFail(logger, exception);
		UpdateTableFail(activity, exception, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "UpdateTableFail", 1302);
	}

	[ActivityMapToEvent(403, "UpdateTableWithSql", new Type[] { typeof(string) })]
	public static void UpdateTableWithSql(string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		UpdateTableWithSql(Activity.Current, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "UpdateTableWithSql", 1310);
	}

	[ActivityMapToEvent(403, "UpdateTableWithSql", new Type[] { typeof(string) })]
	public static void UpdateTableWithSql(Activity? activity, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.UpdateTableWithSql(sql);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["sql"] = sql;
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
		activity.AddEvent(new ActivityEvent("UpdateTableWithSql", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(403, "UpdateTableWithSql", new Type[] { typeof(string) })]
	public static void UpdateTableWithSql(ILogger logger, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.UpdateTableWithSql(logger, sql);
		UpdateTableWithSql(Activity.Current, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "UpdateTableWithSql", 1347);
	}

	[ActivityMapToEvent(403, "UpdateTableWithSql", new Type[] { typeof(string) })]
	public static void UpdateTableWithSql(ILogger logger, Activity? activity, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.UpdateTableWithSql(logger, sql);
		UpdateTableWithSql(activity, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "UpdateTableWithSql", 1354);
	}

	[ActivityMapToEvent(404, "UpdateTableDone", new Type[] { typeof(int) })]
	public static void UpdateTableDone(int affect, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		UpdateTableDone(Activity.Current, affect, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "UpdateTableDone", 1362);
	}

	[ActivityMapToEvent(404, "UpdateTableDone", new Type[] { typeof(int) })]
	public static void UpdateTableDone(Activity? activity, int affect, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.UpdateTableDone(affect);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["affect"] = affect;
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
		activity.AddEvent(new ActivityEvent("UpdateTableDone", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(404, "UpdateTableDone", new Type[] { typeof(int) })]
	public static void UpdateTableDone(ILogger logger, int affect, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.UpdateTableDone(logger, affect);
		UpdateTableDone(Activity.Current, affect, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "UpdateTableDone", 1399);
	}

	[ActivityMapToEvent(404, "UpdateTableDone", new Type[] { typeof(int) })]
	public static void UpdateTableDone(ILogger logger, Activity? activity, int affect, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.UpdateTableDone(logger, affect);
		UpdateTableDone(activity, affect, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "UpdateTableDone", 1406);
	}

	[ActivityMapToEvent(500, "DeleteTableNotFound", new Type[] { typeof(string) })]
	public static void DeleteTableNotFound(string tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		DeleteTableNotFound(Activity.Current, tableName, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "DeleteTableNotFound", 1414);
	}

	[ActivityMapToEvent(500, "DeleteTableNotFound", new Type[] { typeof(string) })]
	public static void DeleteTableNotFound(Activity? activity, string tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.DeleteTableNotFound(tableName);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["tableName"] = tableName;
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
		activity.AddEvent(new ActivityEvent("DeleteTableNotFound", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(500, "DeleteTableNotFound", new Type[] { typeof(string) })]
	public static void DeleteTableNotFound(ILogger logger, string tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.DeleteTableNotFound(logger, tableName);
		DeleteTableNotFound(Activity.Current, tableName, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "DeleteTableNotFound", 1451);
	}

	[ActivityMapToEvent(500, "DeleteTableNotFound", new Type[] { typeof(string) })]
	public static void DeleteTableNotFound(ILogger logger, Activity? activity, string tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.DeleteTableNotFound(logger, tableName);
		DeleteTableNotFound(activity, tableName, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "DeleteTableNotFound", 1458);
	}

	[ActivityMapToEvent(502, "DeleteTableFail", new Type[] { typeof(Exception) })]
	public static void DeleteTableFail(Exception exception, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		DeleteTableFail(Activity.Current, exception, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "DeleteTableFail", 1466);
	}

	[ActivityMapToEvent(502, "DeleteTableFail", new Type[] { typeof(Exception) })]
	public static void DeleteTableFail(Activity? activity, Exception exception, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.DeleteTableFail(exception?.ToString());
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
		activity.AddEvent(new ActivityEvent("DeleteTableFail", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(502, "DeleteTableFail", new Type[] { typeof(Exception) })]
	public static void DeleteTableFail(ILogger logger, Exception exception, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.DeleteTableFail(logger, exception);
		DeleteTableFail(Activity.Current, exception, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "DeleteTableFail", 1503);
	}

	[ActivityMapToEvent(502, "DeleteTableFail", new Type[] { typeof(Exception) })]
	public static void DeleteTableFail(ILogger logger, Activity? activity, Exception exception, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.DeleteTableFail(logger, exception);
		DeleteTableFail(activity, exception, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "DeleteTableFail", 1510);
	}

	[ActivityMapToEvent(503, "DeleteTableWithQuerySql", new Type[] { typeof(string) })]
	public static void DeleteTableWithQuerySql(string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		DeleteTableWithQuerySql(Activity.Current, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "DeleteTableWithQuerySql", 1518);
	}

	[ActivityMapToEvent(503, "DeleteTableWithQuerySql", new Type[] { typeof(string) })]
	public static void DeleteTableWithQuerySql(Activity? activity, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.DeleteTableWithQuerySql(sql);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["sql"] = sql;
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
		activity.AddEvent(new ActivityEvent("DeleteTableWithQuerySql", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(503, "DeleteTableWithQuerySql", new Type[] { typeof(string) })]
	public static void DeleteTableWithQuerySql(ILogger logger, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.DeleteTableWithQuerySql(logger, sql);
		DeleteTableWithQuerySql(Activity.Current, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "DeleteTableWithQuerySql", 1555);
	}

	[ActivityMapToEvent(503, "DeleteTableWithQuerySql", new Type[] { typeof(string) })]
	public static void DeleteTableWithQuerySql(ILogger logger, Activity? activity, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.DeleteTableWithQuerySql(logger, sql);
		DeleteTableWithQuerySql(activity, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "DeleteTableWithQuerySql", 1562);
	}

	[ActivityMapToEvent(504, "DeleteTableFoundData", new Type[] { typeof(int) })]
	public static void DeleteTableFoundData(int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		DeleteTableFoundData(Activity.Current, count, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "DeleteTableFoundData", 1570);
	}

	[ActivityMapToEvent(504, "DeleteTableFoundData", new Type[] { typeof(int) })]
	public static void DeleteTableFoundData(Activity? activity, int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.DeleteTableFoundData(count);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["count"] = count;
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
		activity.AddEvent(new ActivityEvent("DeleteTableFoundData", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(504, "DeleteTableFoundData", new Type[] { typeof(int) })]
	public static void DeleteTableFoundData(ILogger logger, int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.DeleteTableFoundData(logger, count);
		DeleteTableFoundData(Activity.Current, count, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "DeleteTableFoundData", 1607);
	}

	[ActivityMapToEvent(504, "DeleteTableFoundData", new Type[] { typeof(int) })]
	public static void DeleteTableFoundData(ILogger logger, Activity? activity, int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.DeleteTableFoundData(logger, count);
		DeleteTableFoundData(activity, count, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "DeleteTableFoundData", 1614);
	}

	[ActivityMapToEvent(505, "DeleteTableExecutingDelete", new Type[] { typeof(string) })]
	public static void DeleteTableExecutingDelete(string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		DeleteTableExecutingDelete(Activity.Current, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "DeleteTableExecutingDelete", 1622);
	}

	[ActivityMapToEvent(505, "DeleteTableExecutingDelete", new Type[] { typeof(string) })]
	public static void DeleteTableExecutingDelete(Activity? activity, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.DeleteTableExecutingDelete(sql);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["sql"] = sql;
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
		activity.AddEvent(new ActivityEvent("DeleteTableExecutingDelete", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(505, "DeleteTableExecutingDelete", new Type[] { typeof(string) })]
	public static void DeleteTableExecutingDelete(ILogger logger, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.DeleteTableExecutingDelete(logger, sql);
		DeleteTableExecutingDelete(Activity.Current, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "DeleteTableExecutingDelete", 1659);
	}

	[ActivityMapToEvent(505, "DeleteTableExecutingDelete", new Type[] { typeof(string) })]
	public static void DeleteTableExecutingDelete(ILogger logger, Activity? activity, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.DeleteTableExecutingDelete(logger, sql);
		DeleteTableExecutingDelete(activity, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "DeleteTableExecutingDelete", 1666);
	}

	[ActivityMapToEvent(510, "DeleteTableDone", new Type[] { })]
	public static void DeleteTableDone(DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		DeleteTableDone(Activity.Current, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "DeleteTableDone", 1674);
	}

	[ActivityMapToEvent(510, "DeleteTableDone", new Type[] { })]
	public static void DeleteTableDone(Activity? activity, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.DeleteTableDone();
		}
		if (activity != null)
		{
			ActivityTagsCollection tags = null;
			if (additionTags != null)
			{
				tags = new ActivityTagsCollection(additionTags);
			}
			activity.AddEvent(new ActivityEvent("DeleteTableDone", timestamp, tags));
		}
	}

	[ActivityMapToEvent(510, "DeleteTableDone", new Type[] { })]
	public static void DeleteTableDone(ILogger logger, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.DeleteTableDone(logger);
		DeleteTableDone(Activity.Current, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "DeleteTableDone", 1703);
	}

	[ActivityMapToEvent(510, "DeleteTableDone", new Type[] { })]
	public static void DeleteTableDone(ILogger logger, Activity? activity, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.DeleteTableDone(logger);
		DeleteTableDone(activity, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "DeleteTableDone", 1710);
	}

	[ActivityMapToEvent(600, "GetDataStartWithSql", new Type[] { typeof(string) })]
	public static void GetDataStartWithSql(string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		GetDataStartWithSql(Activity.Current, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "GetDataStartWithSql", 1718);
	}

	[ActivityMapToEvent(600, "GetDataStartWithSql", new Type[] { typeof(string) })]
	public static void GetDataStartWithSql(Activity? activity, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.GetDataStartWithSql(sql);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["sql"] = sql;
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
		activity.AddEvent(new ActivityEvent("GetDataStartWithSql", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(600, "GetDataStartWithSql", new Type[] { typeof(string) })]
	public static void GetDataStartWithSql(ILogger logger, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.GetDataStartWithSql(logger, sql);
		GetDataStartWithSql(Activity.Current, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "GetDataStartWithSql", 1755);
	}

	[ActivityMapToEvent(600, "GetDataStartWithSql", new Type[] { typeof(string) })]
	public static void GetDataStartWithSql(ILogger logger, Activity? activity, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.GetDataStartWithSql(logger, sql);
		GetDataStartWithSql(activity, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "GetDataStartWithSql", 1762);
	}

	[ActivityMapToEvent(601, "GetDataNoData", new Type[] { })]
	public static void GetDataNoData(DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		GetDataNoData(Activity.Current, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "GetDataNoData", 1770);
	}

	[ActivityMapToEvent(601, "GetDataNoData", new Type[] { })]
	public static void GetDataNoData(Activity? activity, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.GetDataNoData();
		}
		if (activity != null)
		{
			ActivityTagsCollection tags = null;
			if (additionTags != null)
			{
				tags = new ActivityTagsCollection(additionTags);
			}
			activity.AddEvent(new ActivityEvent("GetDataNoData", timestamp, tags));
		}
	}

	[ActivityMapToEvent(601, "GetDataNoData", new Type[] { })]
	public static void GetDataNoData(ILogger logger, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.GetDataNoData(logger);
		GetDataNoData(Activity.Current, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "GetDataNoData", 1799);
	}

	[ActivityMapToEvent(601, "GetDataNoData", new Type[] { })]
	public static void GetDataNoData(ILogger logger, Activity? activity, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.GetDataNoData(logger);
		GetDataNoData(activity, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "GetDataNoData", 1806);
	}

	[ActivityMapToEvent(602, "GetDataDone", new Type[] { typeof(int) })]
	public static void GetDataDone(int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		GetDataDone(Activity.Current, count, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "GetDataDone", 1814);
	}

	[ActivityMapToEvent(602, "GetDataDone", new Type[] { typeof(int) })]
	public static void GetDataDone(Activity? activity, int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.GetDataDone(count);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["count"] = count;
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
		activity.AddEvent(new ActivityEvent("GetDataDone", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(602, "GetDataDone", new Type[] { typeof(int) })]
	public static void GetDataDone(ILogger logger, int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.GetDataDone(logger, count);
		GetDataDone(Activity.Current, count, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "GetDataDone", 1851);
	}

	[ActivityMapToEvent(602, "GetDataDone", new Type[] { typeof(int) })]
	public static void GetDataDone(ILogger logger, Activity? activity, int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.GetDataDone(logger, count);
		GetDataDone(activity, count, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "GetDataDone", 1858);
	}

	[ActivityMapToEvent(700, "IsDuplicateWithSql", new Type[] { typeof(string) })]
	public static void IsDuplicateWithSql(string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		IsDuplicateWithSql(Activity.Current, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "IsDuplicateWithSql", 1866);
	}

	[ActivityMapToEvent(700, "IsDuplicateWithSql", new Type[] { typeof(string) })]
	public static void IsDuplicateWithSql(Activity? activity, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.IsDuplicateWithSql(sql);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["sql"] = sql;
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
		activity.AddEvent(new ActivityEvent("IsDuplicateWithSql", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(700, "IsDuplicateWithSql", new Type[] { typeof(string) })]
	public static void IsDuplicateWithSql(ILogger logger, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.IsDuplicateWithSql(logger, sql);
		IsDuplicateWithSql(Activity.Current, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "IsDuplicateWithSql", 1903);
	}

	[ActivityMapToEvent(700, "IsDuplicateWithSql", new Type[] { typeof(string) })]
	public static void IsDuplicateWithSql(ILogger logger, Activity? activity, string sql, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.IsDuplicateWithSql(logger, sql);
		IsDuplicateWithSql(activity, sql, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "IsDuplicateWithSql", 1910);
	}

	[ActivityMapToEvent(701, "IsDuplicateResult", new Type[] { typeof(bool) })]
	public static void IsDuplicateResult(bool exists, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		IsDuplicateResult(Activity.Current, exists, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "IsDuplicateResult", 1918);
	}

	[ActivityMapToEvent(701, "IsDuplicateResult", new Type[] { typeof(bool) })]
	public static void IsDuplicateResult(Activity? activity, bool exists, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.IsDuplicateResult(exists);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["exists"] = exists;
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
		activity.AddEvent(new ActivityEvent("IsDuplicateResult", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(701, "IsDuplicateResult", new Type[] { typeof(bool) })]
	public static void IsDuplicateResult(ILogger logger, bool exists, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.IsDuplicateResult(logger, exists);
		IsDuplicateResult(Activity.Current, exists, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "IsDuplicateResult", 1955);
	}

	[ActivityMapToEvent(701, "IsDuplicateResult", new Type[] { typeof(bool) })]
	public static void IsDuplicateResult(ILogger logger, Activity? activity, bool exists, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.IsDuplicateResult(logger, exists);
		IsDuplicateResult(activity, exists, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "IsDuplicateResult", 1962);
	}

	[ActivityMapToEvent(702, "IsDuplicateFail", new Type[] { typeof(Exception) })]
	public static void IsDuplicateFail(Exception ex, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		IsDuplicateFail(Activity.Current, ex, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "IsDuplicateFail", 1970);
	}

	[ActivityMapToEvent(702, "IsDuplicateFail", new Type[] { typeof(Exception) })]
	public static void IsDuplicateFail(Activity? activity, Exception ex, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.IsDuplicateFail(ex?.ToString());
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["ex"] = ex;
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
		activity.AddEvent(new ActivityEvent("IsDuplicateFail", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(702, "IsDuplicateFail", new Type[] { typeof(Exception) })]
	public static void IsDuplicateFail(ILogger logger, Exception ex, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.IsDuplicateFail(logger, ex);
		IsDuplicateFail(Activity.Current, ex, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "IsDuplicateFail", 2007);
	}

	[ActivityMapToEvent(702, "IsDuplicateFail", new Type[] { typeof(Exception) })]
	public static void IsDuplicateFail(ILogger logger, Activity? activity, Exception ex, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.IsDuplicateFail(logger, ex);
		IsDuplicateFail(activity, ex, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "IsDuplicateFail", 2014);
	}

	[ActivityMapToEvent(703, "IsDuplicateTableNotFound", new Type[] { typeof(string) })]
	public static void IsDuplicateTableNotFound(string tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		IsDuplicateTableNotFound(Activity.Current, tableName, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "IsDuplicateTableNotFound", 2022);
	}

	[ActivityMapToEvent(703, "IsDuplicateTableNotFound", new Type[] { typeof(string) })]
	public static void IsDuplicateTableNotFound(Activity? activity, string tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.IsDuplicateTableNotFound(tableName);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["tableName"] = tableName;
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
		activity.AddEvent(new ActivityEvent("IsDuplicateTableNotFound", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(703, "IsDuplicateTableNotFound", new Type[] { typeof(string) })]
	public static void IsDuplicateTableNotFound(ILogger logger, string tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.IsDuplicateTableNotFound(logger, tableName);
		IsDuplicateTableNotFound(Activity.Current, tableName, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "IsDuplicateTableNotFound", 2059);
	}

	[ActivityMapToEvent(703, "IsDuplicateTableNotFound", new Type[] { typeof(string) })]
	public static void IsDuplicateTableNotFound(ILogger logger, Activity? activity, string tableName, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.IsDuplicateTableNotFound(logger, tableName);
		IsDuplicateTableNotFound(activity, tableName, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "IsDuplicateTableNotFound", 2066);
	}

	[ActivityMapToEvent(704, "IsDuplicateTableColumnNotFound", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void IsDuplicateTableColumnNotFound(string tableName, string column, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		IsDuplicateTableColumnNotFound(Activity.Current, tableName, column, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "IsDuplicateTableColumnNotFound", 2074);
	}

	[ActivityMapToEvent(704, "IsDuplicateTableColumnNotFound", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void IsDuplicateTableColumnNotFound(Activity? activity, string tableName, string column, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataEventSource.Instance.IsEnabled())
		{
			DataEventSource.Instance.IsDuplicateTableColumnNotFound(tableName, column);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["tableName"] = tableName;
		activityTagsCollection["column"] = column;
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
		activity.AddEvent(new ActivityEvent("IsDuplicateTableColumnNotFound", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(704, "IsDuplicateTableColumnNotFound", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void IsDuplicateTableColumnNotFound(ILogger logger, string tableName, string column, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.IsDuplicateTableColumnNotFound(logger, tableName, column);
		IsDuplicateTableColumnNotFound(Activity.Current, tableName, column, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "IsDuplicateTableColumnNotFound", 2112);
	}

	[ActivityMapToEvent(704, "IsDuplicateTableColumnNotFound", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void IsDuplicateTableColumnNotFound(ILogger logger, Activity? activity, string tableName, string column, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.IsDuplicateTableColumnNotFound(logger, tableName, column);
		IsDuplicateTableColumnNotFound(activity, tableName, column, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataActivity.LogActivityMap.g.cs", "IsDuplicateTableColumnNotFound", 2119);
	}
}
