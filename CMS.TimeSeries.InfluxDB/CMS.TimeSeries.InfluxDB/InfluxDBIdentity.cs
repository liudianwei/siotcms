using System.Collections.Generic;

namespace CMS.TimeSeries.InfluxDB;

public class InfluxDBIdentity : ITimeSeriesIdentity
{
	public const string DefaultMeasurement = "variables";

	public const string BucketKey = "Influx.Bucket";

	public const string OrgKey = "Influx.Org";

	public const string MeasurementKey = "Influx.Measurement";

	public IEnumerable<string> Keys => new string[3] { "Influx.Bucket", "Influx.Org", "Influx.Measurement" };

	public string? Bucket { get; set; }

	public string? Org { get; set; }

	public string Measurement { get; set; } = "variables";

	public object? Get(string key)
	{
		return key switch
		{
			"Influx.Bucket" => (object?)Bucket, 
			"Influx.Org" => Org, 
			"Influx.Measurement" => Measurement, 
			_ => null, 
		};
	}
}
