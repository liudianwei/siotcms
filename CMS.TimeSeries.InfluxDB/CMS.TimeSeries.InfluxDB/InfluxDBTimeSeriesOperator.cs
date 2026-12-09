using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using InfluxDB.Client;
using InfluxDB.Client.Api.Domain;
using InfluxDB.Client.Core.Flux.Domain;
using InfluxDB.Client.Writes;
using Microsoft.Extensions.Logging;

namespace CMS.TimeSeries.InfluxDB;

public class InfluxDBTimeSeriesOperator : ITimeSeriesOperator, IDisposable
{
	public const string VariableColumn = "variable";

	public const string DataQualityColumn = "dataquality";

	public const string LValueColumn = "lval";

	public const string UValueColumn = "uval";

	public const string TValueColumn = "tval";

	public const string SValueColumn = "sval";

	public const string FValueColumn = "fval";

	private readonly ILogger<InfluxDBTimeSeriesOperator> logger;

	private ConcurrentBag<VariableInsertItem> items = new ConcurrentBag<VariableInsertItem>();

	private ConcurrentDictionary<string, VariableInsertItem> lastItems = new ConcurrentDictionary<string, VariableInsertItem>();

	private DateTime lastWriteTime;

	private ulong writeCount;

	private Task? task;

	private TimeSpan delayTime;

	public InfluxDBClient Client { get; }

	public InfluxDBIdentity Identity { get; }

	public DateTime LastWriteTime => lastWriteTime;

	public ulong WriteCount => writeCount;

	public int ItemsCount => items.Count;

	public InfluxDBTimeSeriesOperator(InfluxDBClient client, InfluxDBIdentity identity, ILogger<InfluxDBTimeSeriesOperator> logger, TimeSpan delayTime)
	{
		Client = client;
		Identity = identity;
		this.logger = logger;
		this.delayTime = delayTime;
		task = Task.Factory.StartNew((Func<object?, Task>)LoopSends, (object?)this, TaskCreationOptions.LongRunning).Unwrap();
	}

	private async Task LoopSends(object? states)
	{
		_ = (InfluxDBTimeSeriesOperator)states;
		while (true)
		{
			try
			{
				ConcurrentBag<VariableInsertItem> concurrentBag = Interlocked.Exchange(ref items, new ConcurrentBag<VariableInsertItem>());
				if (!concurrentBag.IsEmpty)
				{
					long sw = Stopwatch.GetTimestamp();
					logger.LogInformation("Begin send to influx {sw},{count}", sw, concurrentBag.Count);
					await InsertCore(concurrentBag);
					logger.LogInformation("End send to influx {sw}", new TimeSpan(Stopwatch.GetTimestamp() - sw));
					lastWriteTime = DateTime.Now;
					writeCount++;
				}
			}
			catch (Exception ex)
			{
				logger.LogError(ex.ToString());
			}
			finally
			{
				await Task.Delay(delayTime);
			}
		}
	}

	public VariableInsertItem? GetLastInsertItem(string variable)
	{
		if (lastItems.TryGetValue(variable, out VariableInsertItem value))
		{
			return value;
		}
		return null;
	}

	public void Dispose()
	{
		Client.Dispose();
	}

	public int EnsureTableCreated(IEnumerable<string> variables)
	{
		return variables.Count();
	}

	public async Task InitAsync(ITimeSeriesIdentity identity)
	{
		InfluxDBIdentity iden = (InfluxDBIdentity)identity;
		BucketsApi bucketApi = Client.GetBucketsApi();
		OrganizationsApi orgApi = Client.GetOrganizationsApi();
		if (await bucketApi.FindBucketByNameAsync(iden.Bucket) == null)
		{
			string org = iden.Org;
			List<Organization> list = await orgApi.FindOrganizationsAsync(null, null, null, org);
			await bucketApi.CreateBucketAsync(iden.Bucket, list[0]);
		}
	}

	public int InitLastItems(Dictionary<string, string> varColumnName)
	{
		lastItems = new ConcurrentDictionary<string, VariableInsertItem>();
		QueryApiSync queryApiSync = Client.GetQueryApiSync();
		foreach (KeyValuePair<string, string> item in varColumnName)
		{
			List<FluxTable> list = queryApiSync.QuerySync($"\r\nfrom(bucket: \"{Identity.Bucket}\")\r\n  |> range(start: 0, stop: now())\r\n  |> filter(fn: (r) => r[\"_measurement\"] == \"variables\" and r[\"variable\"] == \"{item.Key}\")\r\n  |> sort(columns: [\"_time\"], desc: true)\r\n  |> limit(n: 1)\r\n");
			if (list.Count == 0)
			{
				continue;
			}
			FluxRecord fluxRecord = list.SelectMany((FluxTable e) => e.Records).FirstOrDefault((FluxRecord e) => e.GetField() == "dataquality");
			FluxRecord fluxRecord2 = list.SelectMany((FluxTable e) => e.Records).FirstOrDefault((FluxRecord e) => e.GetField() == item.Value);
			if (fluxRecord == null || fluxRecord2 == null)
			{
				continue;
			}
			VariableInsertItem variableInsertItem = new VariableInsertItem
			{
				Value = fluxRecord2.GetValue(),
				DataQuality = int.Parse(fluxRecord.GetValue()?.ToString() ?? "0"),
				Variable = item.Key,
				Time = (fluxRecord2.GetTimeInDateTime()?.ToLocalTime() ?? DateTime.Now)
			};
			lastItems.AddOrUpdate(item.Key ?? string.Empty, variableInsertItem, (string k, VariableInsertItem v) =>
			{
				if (v.Time < variableInsertItem.Time)
				{
					v.Time = variableInsertItem.Time;
					v.Value = variableInsertItem.Value;
					v.DataQuality = variableInsertItem.DataQuality;
				}
				return v;
			});
		}
		return lastItems.Count;
	}

	public static string GetColumn(object value)
	{
		if (value is ulong)
		{
			return "uval";
		}
		if (value is DateTime)
		{
			return "tval";
		}
		if (value is string)
		{
			return "sval";
		}
		if (value is float || value is double || value is decimal)
		{
			return "fval";
		}
		return "lval";
	}

	private async Task<int> InsertCore(IEnumerable<VariableInsertItem> items)
	{
		List<PointData> tags = new List<PointData>();
		foreach (VariableInsertItem item in items)
		{
			PointData pointData = PointData.Measurement(Identity.Measurement).Tag("variable", item.Variable).Field("dataquality", item.DataQuality);
			if (item.Value != null)
			{
				switch (item.ColumnName)
				{
				case "sval":
					pointData = pointData.Field(item.ColumnName, item.Value);
					break;
				case "tval":
					pointData = pointData.Field(item.ColumnName, Convert.ToDateTime(item.Value).ToString("yyyy-MM-dd HH:mm:ss"));
					break;
				case "uval":
					pointData = pointData.Field(item.ColumnName, Convert.ToUInt64(item.Value));
					break;
				case "fval":
				{
					double value;
					try
					{
						value = (double)Convert.ToDecimal(item.Value);
					}
					catch
					{
						value = Convert.ToDouble(item.Value);
					}
					pointData = pointData.Field(item.ColumnName, value);
					break;
				}
				case "lval":
					pointData = pointData.Field(item.ColumnName, Convert.ToInt64(item.Value));
					break;
				}
			}
			tags.Add(pointData.Timestamp(item.Time.ToUniversalTime(), WritePrecision.Ms));
		}
		tags.Select((PointData x) => x.ToLineProtocol()).ToList();
		await Client.GetWriteApiAsync().WritePointsAsync(tags, Identity.Bucket, Identity.Org);
		return tags.Count;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static string? ToString(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		if (value is string text)
		{
			return "\"" + text + "\"";
		}
		if (value is DateTime dateTime)
		{
			return dateTime.ToString("yyyy-MM-dd HH:mm:ss");
		}
		return value.ToString();
	}

	public int Insert(List<VariableInsertItem> insertDatas)
	{
		int num = 0;
		foreach (VariableInsertItem item in insertDatas)
		{
			items.Add(item.Copy());
			lastItems.AddOrUpdate(item.Variable ?? string.Empty, item.Copy(), (string k, VariableInsertItem v) =>
			{
				if (v.Time < item.Time)
				{
					v.Time = item.Time;
					v.Value = item.Value;
				}
				return v;
			});
			num++;
		}
		return num;
	}

	public Task<int> InsertAsync(List<VariableInsertItem> insertDatas, CancellationToken token = default(CancellationToken))
	{
		return Task.FromResult(Insert(insertDatas));
	}

	public DbDataReader QueryVariables(IEnumerable<string> variables, string field, DateTime? beginTime, DateTime? endTime, int? skip, int? take, bool compensate, out string ql)
	{
		return QueryVariables(variables, field, beginTime, endTime, skip, take, compensate, null, null, out ql);
	}

	public DbDataReader QueryVariables(IEnumerable<string> variables, string field, DateTime? beginTime, DateTime? endTime, int? skip, int? take, bool compensate, string? every, string? mod, out string ql)
	{
		string value = null;
		List<string> list = new List<string>();
		bool flag = false;
		if (!endTime.HasValue)
		{
			endTime = DateTime.Now;
		}
		if (beginTime.HasValue && endTime.HasValue)
		{
			if (beginTime > endTime)
			{
				ql = null;
				return new FluxTableDataReader(new FluxRecord[0]);
			}
			if (beginTime == endTime)
			{
				endTime = endTime.Value.AddSeconds(1.0);
				flag = true;
			}
		}
		if (beginTime.HasValue && beginTime > DateTime.Now)
		{
			ql = null;
			return new FluxTableDataReader(new FluxRecord[0]);
		}
		string text = string.Empty;
		if (beginTime.HasValue)
		{
			string text2 = beginTime.Value.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
			string value2 = ((!(beginTime == DateTime.MinValue)) ? beginTime.Value.AddDays(-1.0).ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ") : text2);
			list.Add("start: " + text2);
			text = $"\r\ndata_start = from(bucket: \"{Identity.Bucket}\")\r\n  |> range(start: {value2}, stop: {text2})\r\n  |> filter(fn: (r) => r[\"_measurement\"] == \"{Identity.Measurement}\" and r[\"_field\"] == \"{field}\" and ({string.Join(" or", variables.Select((string x) => "r[\"variable\"] == \"" + x + "\""))}))\r\n  |> last()\r\n  |> map(fn: (r) => ({{ r with _time: time(v: \"{text2}\") }}))\r\n";
		}
		string text3 = string.Empty;
		if (endTime.HasValue)
		{
			DateTime dateTime = endTime.Value.AddSeconds((!flag) ? 1 : 0).ToUniversalTime();
			string text4 = dateTime.ToString("yyyy-MM-ddTHH:mm:ssZ");
			long value3 = new DateTimeOffset(dateTime.AddMilliseconds(-1.0).ToUniversalTime()).ToUnixTimeMilliseconds() * 1000000;
			list.Add("stop: " + text4);
			text3 = $"\r\ndata_end = data\r\n  |> last()\r\n  |> map(fn: (r) => ({{ r with _time: time(v: {value3}) }}))\r\n";
		}
		if (list.Any())
		{
			value = "|> range(" + string.Join(",", list) + ")";
		}
		string text5 = $"\r\ndata = from(bucket: \"{Identity.Bucket}\")\r\n  {value}\r\n  |> filter(fn: (r) => r[\"_measurement\"] == \"{Identity.Measurement}\" and r[\"_field\"] == \"{field}\" and ({string.Join(" or", variables.Select((string x) => "r[\"variable\"] == \"" + x + "\""))}))\r\n";
		if (every != null && every.Trim() != string.Empty && mod != null && mod.Trim() != string.Empty)
		{
			text5 += $"  |> aggregateWindow(every: {every}, fn: {mod}, createEmpty: false, timeSrc:\"_start\")";
		}
		List<string> list2 = new List<string> { "data" };
		if (compensate && !string.IsNullOrWhiteSpace(text))
		{
			text5 += text;
			list2.Add("data_start");
		}
		if (compensate && !string.IsNullOrWhiteSpace(text3))
		{
			text5 += text3;
			list2.Add("data_end");
		}
		if (list2.Count <= 1)
		{
			text5 = (ql = text5 + "\r\nall = " + list2.Last());
		}
		else
		{
			text5 = (ql = text5 + "\r\nall = union(tables: [" + string.Join(",", list2) + "])");
		}
		ql += $"\r\nresult = all\r\n  |> sort(columns: [\"_time\"])\r\n  |> limit(n: {take})\r\nresult\r\n";
		return new FluxTableDataReader(Client.GetQueryApiSync().QuerySync(ql));
	}

	public DbDataReader QueryVariables(IEnumerable<string> variables, string field, DateTime? beginTime, DateTime? endTime, int? skip, int? take, bool compensate)
	{
		string ql;
		return QueryVariables(variables, field, beginTime, endTime, skip, take, compensate, null, null, out ql);
	}
}
