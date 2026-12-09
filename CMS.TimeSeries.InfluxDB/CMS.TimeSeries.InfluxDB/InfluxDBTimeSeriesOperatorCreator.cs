using System;
using System.Collections.Specialized;
using System.Web;
using InfluxDB.Client;
using Microsoft.Extensions.Logging;

namespace CMS.TimeSeries.InfluxDB;

public class InfluxDBTimeSeriesOperatorCreator : ITimeSeriesOperatorCreator
{
	private readonly string? userName;

	private readonly string? password;

	private bool HasUserInfo
	{
		get
		{
			if (string.IsNullOrEmpty(userName))
			{
				return !string.IsNullOrEmpty(password);
			}
			return true;
		}
	}

	public string ConnectionString { get; }

	public ILoggerFactory LoggerFactory { get; }

	public InfluxDBTimeSeriesOperatorCreator(string connectionString, ILoggerFactory loggerFactory)
	{
		ConnectionString = connectionString;
		LoggerFactory = loggerFactory;
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(new Uri(connectionString).Query);
		userName = nameValueCollection.Get("userName");
		password = nameValueCollection.Get("password");
	}

	public ITimeSeriesOperator Create(ITimeSeriesIdentity identity)
	{
		TimeSpan delayTime = TimeSpan.FromSeconds(1.0);
		InfluxDBIdentity identity2 = (InfluxDBIdentity)identity;
		ILogger<InfluxDBTimeSeriesOperator> logger = LoggerFactory.CreateLogger<InfluxDBTimeSeriesOperator>();
		InfluxDBClientOptions influxDBClientOptions = new InfluxDBClientOptions(ConnectionString);
		influxDBClientOptions.Timeout = TimeSpan.FromMinutes(5.0);
		if (HasUserInfo)
		{
			influxDBClientOptions.Username = userName;
			influxDBClientOptions.Password = password;
		}
		InfluxDBTimeSeriesOperator influxDBTimeSeriesOperator = new InfluxDBTimeSeriesOperator(new InfluxDBClient(influxDBClientOptions), identity2, logger, delayTime);
		influxDBTimeSeriesOperator.InitAsync(identity).GetAwaiter().GetResult();
		return influxDBTimeSeriesOperator;
	}
}
