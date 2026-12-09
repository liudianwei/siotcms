using System;
using CMS.Project.Abstractions;
using CMS.TimeSeries;
using CMS.TimeSeries.InfluxDB;
using InfluxDB.Client;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.VariableTimingData;

public class VariableTimingDataServiceBox
{
	internal InfluxDBClient? connection;

	internal ITimeSeriesOperator? timeSeriesOperator;

	internal InfluxDBTimeSeriesOperator? influxTimeSeriesOperator;

	internal InfluxDBIdentity? dengineIdentity;

	private readonly IServiceScopeFactory serviceScopeFactory;

	private string? projectId;

	public string Org { get; }

	public InfluxDBClient? Connection
	{
		get
		{
			EnsureConnection();
			return connection;
		}
	}

	public InfluxDBIdentity? DengineIdentity
	{
		get
		{
			EnsureConnection();
			return dengineIdentity;
		}
	}

	public InfluxDBTimeSeriesOperator? InfluxTimeSeriesOperator
	{
		get
		{
			EnsureConnection();
			return influxTimeSeriesOperator;
		}
	}

	public ITimeSeriesOperator? TimeSeriesOperator
	{
		get
		{
			EnsureConnection();
			return timeSeriesOperator;
		}
	}

	public VariableTimingDataServiceBox(string org, IServiceScopeFactory serviceScopeFactory)
	{
		Org = org;
		this.serviceScopeFactory = serviceScopeFactory;
	}

	public void EnsureConnection()
	{
		using IServiceScope serviceScope = serviceScopeFactory.CreateScope();
		IProjectRunner requiredService = serviceScope.ServiceProvider.GetRequiredService<IProjectRunner>();
		if (requiredService.Current != null)
		{
			if (projectId == null)
			{
				Init(requiredService.Current.Info.Id, serviceScope.ServiceProvider);
			}
			else if (projectId != requiredService.Current.Info.Id)
			{
				Close();
				Init(requiredService.Current.Info.Id, serviceScope.ServiceProvider);
			}
			projectId = requiredService.Current.Info.Id;
		}
	}

	public void Close()
	{
		timeSeriesOperator?.Dispose();
		timeSeriesOperator = null;
		connection?.Dispose();
		connection = null;
		dengineIdentity = null;
	}

	public void Init(string projectId, IServiceProvider serviceProvider)
	{
		ITimeSeriesOperatorCreator requiredService = serviceProvider.GetRequiredService<ITimeSeriesOperatorCreator>();
		timeSeriesOperator = (influxTimeSeriesOperator = (InfluxDBTimeSeriesOperator)requiredService.Create(dengineIdentity = new InfluxDBIdentity
		{
			Bucket = projectId,
			Org = Org
		}));
		connection = influxTimeSeriesOperator.Client;
	}
}
