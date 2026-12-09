using System;
using System.Threading.Tasks;
using CMS.Project;
using CMS.Unit.Alarm.Abstractions.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.Alarm;

public class AlarmProjectService : AuthProjectService
{
	public const string DataServiceKey = "alarm";

	public override string Key => "alarm";

	public override string Description => "报警服务";

	public override async Task StartAsync(IServiceProvider serviceProvider)
	{
		IAlarmDataOperator requiredService = serviceProvider.GetRequiredService<IAlarmDataOperator>();
		AlarmProcessor alarmProcessor = serviceProvider.GetRequiredService<AlarmProcessor>();
		await requiredService.InitAsync();
		await alarmProcessor.StartAsync();
		await base.StartAsync(serviceProvider);
	}

	public override async Task StopAsync(IServiceProvider serviceProvider)
	{
		await serviceProvider.GetRequiredService<AlarmProcessor>().StopAsync();
		await base.StopAsync(serviceProvider);
	}
}
