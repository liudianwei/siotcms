using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CMS.Unit.RuntimeValue.Abstractions;
using InfluxDB.Client;
using InfluxDB.Client.Api.Domain;
using InfluxDB.Client.Writes;
using Microsoft.Extensions.Configuration;

namespace CMS.Plugin.RuntimeVariable;

public class PressureMeasurementService : IVariableChannelListener, IDisposable
{
	private IDisposable? disposable;

	private Dictionary<string, HashSet<string>>? pressureMap;

	private readonly IVariableDataCache cache;

	private readonly InfluxDBClient influxDBClient;

	public PressureMeasurementService(IVariableDataCache cache, IConfiguration configuration)
	{
		this.cache = cache;
		influxDBClient = new InfluxDBClient(configuration["RuntimeVariable:InfluxDBConnection"]);
		try
		{
			InitAsync().GetAwaiter().GetResult();
		}
		catch (Exception value)
		{
			Console.WriteLine(value);
		}
	}

	private async Task InitAsync()
	{
		BucketsApi bucketApi = influxDBClient.GetBucketsApi();
		OrganizationsApi orgApi = influxDBClient.GetOrganizationsApi();
		if (await bucketApi.FindBucketByNameAsync("pressures") == null)
		{
			await bucketApi.CreateBucketAsync("pressures", (await orgApi.FindOrganizationsAsync())[0]);
		}
	}

	public void Init()
	{
		DeInit();
		IEnumerable<string> enumerable = Directory.EnumerateFiles(Path.Combine(Path.GetDirectoryName(typeof(PressureMeasurementService).Assembly.Location), "Pressure"));
		pressureMap = new Dictionary<string, HashSet<string>>();
		foreach (string item2 in enumerable)
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(System.IO.File.ReadAllText(item2));
			JsonElement.ObjectEnumerator objectEnumerator = jsonDocument.RootElement.EnumerateObject();
			while (objectEnumerator.MoveNext())
			{
				HashSet<string> hashSet = new HashSet<string>();
				JsonElement.ArrayEnumerator arrayEnumerator = objectEnumerator.Current.Value.EnumerateArray();
				while (arrayEnumerator.MoveNext())
				{
					string item = arrayEnumerator.Current.ToString();
					hashSet.Add(item);
				}
				pressureMap[objectEnumerator.Current.Name] = hashSet;
			}
		}
		disposable = cache.CreateChannel("PressureMeasurement", this);
	}

	public void DeInit()
	{
		disposable?.Dispose();
	}

	public async Task RunAsync(TagChangedEventArgs args, CancellationToken token)
	{
		if (pressureMap == null || pressureMap.Count == 0)
		{
			return;
		}
		List<PointData> list = new List<PointData>();
		foreach (TagValueChanged changed in args.Changeds)
		{
			if (changed.New == null || !(changed.New.Value is decimal num))
			{
				continue;
			}
			foreach (KeyValuePair<string, HashSet<string>> item in pressureMap)
			{
				if (item.Value.Contains(changed.Name))
				{
					DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeMilliseconds((long)num);
					TimeSpan timeSpan = args.Time.ToUniversalTime() - dateTimeOffset;
					list.Add(PointData.Measurement("pressure").Tag("group", item.Key).Tag("var", changed.Name)
						.Timestamp(dateTimeOffset, WritePrecision.Ms)
						.Field("delay", timeSpan.TotalMilliseconds));
				}
			}
		}
		await influxDBClient.GetWriteApiAsync().WritePointsAsync(list, "pressures", null, token);
	}

	public void Dispose()
	{
		DeInit();
	}
}
