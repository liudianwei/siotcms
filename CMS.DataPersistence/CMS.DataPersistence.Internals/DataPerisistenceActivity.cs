using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Diagnostics.Generator.Core.Annotations;
using Microsoft.Extensions.Logging;

namespace CMS.DataPersistence.Internals;

[ActivityMapToEventSource(typeof(DataPerisistenceEventSource), 7)]
internal static class DataPerisistenceActivity
{
	public static readonly ActivitySource source = new ActivitySource("cms.dataperisistence", "");

	[ActivityMapToEvent(1, "CompiledQueryString", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void CompiledQueryString(string sql, string args, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		CompiledQueryString(Activity.Current, sql, args, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataPerisistenceActivity.LogActivityMap.g.cs", "CompiledQueryString", 12);
	}

	[ActivityMapToEvent(1, "CompiledQueryString", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void CompiledQueryString(Activity? activity, string sql, string args, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataPerisistenceEventSource.Instance.IsEnabled())
		{
			DataPerisistenceEventSource.Instance.CompiledQueryString(sql, args);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["sql"] = sql;
		activityTagsCollection["args"] = args;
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
		activity.AddEvent(new ActivityEvent("CompiledQueryString", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(1, "CompiledQueryString", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void CompiledQueryString(ILogger logger, string sql, string args, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.CompiledQueryString(logger, sql, args);
		CompiledQueryString(Activity.Current, sql, args, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataPerisistenceActivity.LogActivityMap.g.cs", "CompiledQueryString", 50);
	}

	[ActivityMapToEvent(1, "CompiledQueryString", new Type[]
	{
		typeof(string),
		typeof(string)
	})]
	public static void CompiledQueryString(ILogger logger, Activity? activity, string sql, string args, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.CompiledQueryString(logger, sql, args);
		CompiledQueryString(activity, sql, args, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataPerisistenceActivity.LogActivityMap.g.cs", "CompiledQueryString", 57);
	}

	[ActivityMapToEvent(2, "StartExecute", new Type[]
	{
		typeof(string),
		typeof(ConnectionState)
	})]
	public static void StartExecute(string databaseName, ConnectionState state, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		StartExecute(Activity.Current, databaseName, state, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataPerisistenceActivity.LogActivityMap.g.cs", "StartExecute", 65);
	}

	[ActivityMapToEvent(2, "StartExecute", new Type[]
	{
		typeof(string),
		typeof(ConnectionState)
	})]
	public static void StartExecute(Activity? activity, string databaseName, ConnectionState state, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataPerisistenceEventSource.Instance.IsEnabled())
		{
			DataPerisistenceEventSource.Instance.StartExecute(databaseName, state);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["databaseName"] = databaseName;
		activityTagsCollection["state"] = state;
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
		activity.AddEvent(new ActivityEvent("StartExecute", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(2, "StartExecute", new Type[]
	{
		typeof(string),
		typeof(ConnectionState)
	})]
	public static void StartExecute(ILogger logger, string databaseName, ConnectionState state, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.StartExecute(logger, databaseName, state);
		StartExecute(Activity.Current, databaseName, state, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataPerisistenceActivity.LogActivityMap.g.cs", "StartExecute", 103);
	}

	[ActivityMapToEvent(2, "StartExecute", new Type[]
	{
		typeof(string),
		typeof(ConnectionState)
	})]
	public static void StartExecute(ILogger logger, Activity? activity, string databaseName, ConnectionState state, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.StartExecute(logger, databaseName, state);
		StartExecute(activity, databaseName, state, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataPerisistenceActivity.LogActivityMap.g.cs", "StartExecute", 110);
	}

	[ActivityMapToEvent(3, "ExecuteFail", new Type[] { typeof(Exception) })]
	public static void ExecuteFail(Exception ex, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		ExecuteFail(Activity.Current, ex, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataPerisistenceActivity.LogActivityMap.g.cs", "ExecuteFail", 118);
	}

	[ActivityMapToEvent(3, "ExecuteFail", new Type[] { typeof(Exception) })]
	public static void ExecuteFail(Activity? activity, Exception ex, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataPerisistenceEventSource.Instance.IsEnabled())
		{
			DataPerisistenceEventSource.Instance.ExecuteFail(ex?.ToString());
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
		activity.AddEvent(new ActivityEvent("ExecuteFail", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(3, "ExecuteFail", new Type[] { typeof(Exception) })]
	public static void ExecuteFail(ILogger logger, Exception ex, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExecuteFail(logger, ex);
		ExecuteFail(Activity.Current, ex, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataPerisistenceActivity.LogActivityMap.g.cs", "ExecuteFail", 155);
	}

	[ActivityMapToEvent(3, "ExecuteFail", new Type[] { typeof(Exception) })]
	public static void ExecuteFail(ILogger logger, Activity? activity, Exception ex, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.ExecuteFail(logger, ex);
		ExecuteFail(activity, ex, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataPerisistenceActivity.LogActivityMap.g.cs", "ExecuteFail", 162);
	}

	[ActivityMapToEvent(100, "QueryExportToDataSetDone", new Type[] { typeof(int) })]
	public static void QueryExportToDataSetDone(int row, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		QueryExportToDataSetDone(Activity.Current, row, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataPerisistenceActivity.LogActivityMap.g.cs", "QueryExportToDataSetDone", 170);
	}

	[ActivityMapToEvent(100, "QueryExportToDataSetDone", new Type[] { typeof(int) })]
	public static void QueryExportToDataSetDone(Activity? activity, int row, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataPerisistenceEventSource.Instance.IsEnabled())
		{
			DataPerisistenceEventSource.Instance.QueryExportToDataSetDone(row);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["row"] = row;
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
		activity.AddEvent(new ActivityEvent("QueryExportToDataSetDone", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(100, "QueryExportToDataSetDone", new Type[] { typeof(int) })]
	public static void QueryExportToDataSetDone(ILogger logger, int row, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.QueryExportToDataSetDone(logger, row);
		QueryExportToDataSetDone(Activity.Current, row, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataPerisistenceActivity.LogActivityMap.g.cs", "QueryExportToDataSetDone", 207);
	}

	[ActivityMapToEvent(100, "QueryExportToDataSetDone", new Type[] { typeof(int) })]
	public static void QueryExportToDataSetDone(ILogger logger, Activity? activity, int row, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.QueryExportToDataSetDone(logger, row);
		QueryExportToDataSetDone(activity, row, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataPerisistenceActivity.LogActivityMap.g.cs", "QueryExportToDataSetDone", 214);
	}

	[ActivityMapToEvent(200, "QueryConvertStart", new Type[] { typeof(string) })]
	public static void QueryConvertStart(string? converter, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		QueryConvertStart(Activity.Current, converter, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataPerisistenceActivity.LogActivityMap.g.cs", "QueryConvertStart", 222);
	}

	[ActivityMapToEvent(200, "QueryConvertStart", new Type[] { typeof(string) })]
	public static void QueryConvertStart(Activity? activity, string? converter, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataPerisistenceEventSource.Instance.IsEnabled())
		{
			DataPerisistenceEventSource.Instance.QueryConvertStart(converter);
		}
		if (activity == null)
		{
			return;
		}
		ActivityTagsCollection activityTagsCollection = null;
		activityTagsCollection = new ActivityTagsCollection();
		activityTagsCollection["converter"] = converter;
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
		activity.AddEvent(new ActivityEvent("QueryConvertStart", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(200, "QueryConvertStart", new Type[] { typeof(string) })]
	public static void QueryConvertStart(ILogger logger, string? converter, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.QueryConvertStart(logger, converter);
		QueryConvertStart(Activity.Current, converter, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataPerisistenceActivity.LogActivityMap.g.cs", "QueryConvertStart", 259);
	}

	[ActivityMapToEvent(200, "QueryConvertStart", new Type[] { typeof(string) })]
	public static void QueryConvertStart(ILogger logger, Activity? activity, string? converter, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.QueryConvertStart(logger, converter);
		QueryConvertStart(activity, converter, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataPerisistenceActivity.LogActivityMap.g.cs", "QueryConvertStart", 266);
	}

	[ActivityMapToEvent(201, "QueryConvertFail", new Type[] { typeof(Exception) })]
	public static void QueryConvertFail(Exception ex, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		QueryConvertFail(Activity.Current, ex, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataPerisistenceActivity.LogActivityMap.g.cs", "QueryConvertFail", 274);
	}

	[ActivityMapToEvent(201, "QueryConvertFail", new Type[] { typeof(Exception) })]
	public static void QueryConvertFail(Activity? activity, Exception ex, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataPerisistenceEventSource.Instance.IsEnabled())
		{
			DataPerisistenceEventSource.Instance.QueryConvertFail(ex?.ToString());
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
		activity.AddEvent(new ActivityEvent("QueryConvertFail", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(201, "QueryConvertFail", new Type[] { typeof(Exception) })]
	public static void QueryConvertFail(ILogger logger, Exception ex, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.QueryConvertFail(logger, ex);
		QueryConvertFail(Activity.Current, ex, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataPerisistenceActivity.LogActivityMap.g.cs", "QueryConvertFail", 311);
	}

	[ActivityMapToEvent(201, "QueryConvertFail", new Type[] { typeof(Exception) })]
	public static void QueryConvertFail(ILogger logger, Activity? activity, Exception ex, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.QueryConvertFail(logger, ex);
		QueryConvertFail(activity, ex, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataPerisistenceActivity.LogActivityMap.g.cs", "QueryConvertFail", 318);
	}

	[ActivityMapToEvent(301, "KataCountResult", new Type[] { typeof(int) })]
	public static void KataCountResult(int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		KataCountResult(Activity.Current, count, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataPerisistenceActivity.LogActivityMap.g.cs", "KataCountResult", 326);
	}

	[ActivityMapToEvent(301, "KataCountResult", new Type[] { typeof(int) })]
	public static void KataCountResult(Activity? activity, int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		if (DataPerisistenceEventSource.Instance.IsEnabled())
		{
			DataPerisistenceEventSource.Instance.KataCountResult(count);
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
		activity.AddEvent(new ActivityEvent("KataCountResult", timestamp, activityTagsCollection));
	}

	[ActivityMapToEvent(301, "KataCountResult", new Type[] { typeof(int) })]
	public static void KataCountResult(ILogger logger, int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.KataCountResult(logger, count);
		KataCountResult(Activity.Current, count, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataPerisistenceActivity.LogActivityMap.g.cs", "KataCountResult", 363);
	}

	[ActivityMapToEvent(301, "KataCountResult", new Type[] { typeof(int) })]
	public static void KataCountResult(ILogger logger, Activity? activity, int count, DateTimeOffset timestamp = default(DateTimeOffset), IEnumerable<KeyValuePair<string, object?>>? additionTags = null, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0)
	{
		Logs.KataCountResult(logger, count);
		KataCountResult(activity, count, timestamp, additionTags, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\obj\\Release\\net6.0\\Diagnostics.Generator\\Diagnostics.Generator.MapToEventSourceGenerator\\DataPerisistenceActivity.LogActivityMap.g.cs", "KataCountResult", 370);
	}
}
