using System;
using System.Web;
using CMS.TimeSeries;
using CMS.TimeSeries.InfluxDB;
using CMS.Unit.VariableTimingData;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SYC.Plugin;
using Structing.Core;

namespace CMS.Plugin.VariableTimingData;

public class VariableTimingDataPlugin : PluginEntry
{
	public override void Register(IRegisteContext context)
	{
		base.Register(context);
		context.Services.AddSingleton<ITimeSeriesOperatorCreator, InfluxDBTimeSeriesOperatorCreator>((IServiceProvider provider) => new InfluxDBTimeSeriesOperatorCreator(provider.GetRequiredService<IConfiguration>()["InfluxDB:ConnectionString"], provider.GetRequiredService<ILoggerFactory>()));
		context.Services.AddSingleton((IServiceProvider p) =>
		{
			IServiceScopeFactory requiredService = p.GetRequiredService<IServiceScopeFactory>();
			return new VariableTimingDataServiceBox(HttpUtility.ParseQueryString(p.GetRequiredService<IConfiguration>()["InfluxDB:ConnectionString"]).Get("org"), requiredService);
		});
	}
}
