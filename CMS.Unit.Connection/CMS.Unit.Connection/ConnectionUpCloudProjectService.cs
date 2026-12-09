using System;
using System.Threading.Tasks;
using CMS.Project;
using CMS.Unit.Connection.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.Connection;

public class ConnectionUpCloudProjectService : AuthProjectService
{
	public const string ConnectionServiceKey = "upcloud";

	public override string Key => "upcloud";

	public override string Description => "数据上云服务";

	public override int Priority => 100;

	public override async Task StartAsync(IServiceProvider serviceProvider)
	{
		serviceProvider.GetRequiredService<IConnectMqttService>().Start();
		await base.StartAsync(serviceProvider).ConfigureAwait(continueOnCapturedContext: false);
	}

	public override async Task StopAsync(IServiceProvider serviceProvider)
	{
		serviceProvider.GetRequiredService<IConnectMqttService>().ExitService();
		await base.StopAsync(serviceProvider).ConfigureAwait(continueOnCapturedContext: false);
	}
}
