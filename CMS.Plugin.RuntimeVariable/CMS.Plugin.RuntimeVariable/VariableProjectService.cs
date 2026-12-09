using System;
using System.Linq;
using System.Threading.Tasks;
using CMS.Project;
using CMS.Unit.Base.Core;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.SIOT;
using CMS.Unit.Variable.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.RuntimeVariable;

public class VariableProjectService : AuthProjectService
{
	public override int Priority => 1000;

	public override string Key => "var";

	public override string Description => "变量服务";

	public override async Task StartAsync(IServiceProvider serviceProvider)
	{
		serviceProvider.GetRequiredService<ILogger<VariableProjectService>>();
		IConfiguration requiredService = serviceProvider.GetRequiredService<IConfiguration>();
		string text = requiredService["SIOT:CommunicationMode"];
		bool disableGrpc = text != null && int.TryParse(text, out var result) && result == 2;
		VariableDataCacheExtensions.KeepGoodValues = requiredService.GetValue<bool?>("RuntimeVariable:KeepGoodValues") ?? true;
		VariableDataCacheExtensions.Logger = serviceProvider.GetRequiredService<ILogger<IVariableDataCache>>();
		serviceProvider.GetRequiredService<IVariableDataCachePool>().ClearValue();
		SiotCollectState.Reset();
		await serviceProvider.GetRequiredService<SIOTRunner>().LoadAsync();
		if (!disableGrpc)
		{
			await serviceProvider.GetRequiredService<SiotInterfaceServicePool>().RebuildAsync();
		}
		serviceProvider.GetRequiredService<IVariableSessionService>().Reload(serviceProvider);
		serviceProvider.GetRequiredService<HeartbeatService>().Start(serviceProvider);
		IShiftRepository requiredService2 = serviceProvider.GetRequiredService<IShiftRepository>();
		SystemTagValueService systemTagValueService = serviceProvider.GetRequiredService<SystemTagValueService>();
		await systemTagValueService.LoadAsync((await requiredService2.GetAllAsync()).ToArray());
		serviceProvider.GetRequiredService<VarLogCreator>().Compile();
		serviceProvider.GetRequiredService<IVariableEventsPublisher>().RaiseVariableServiceStarted(serviceProvider);
		await base.StartAsync(serviceProvider);
	}

	public override async Task StopAsync(IServiceProvider serviceProvider)
	{
		serviceProvider.GetRequiredService<IVariableSessionService>().Stop();
		serviceProvider.GetRequiredService<HeartbeatService>().Stop();
		await serviceProvider.GetRequiredService<SIOTRunner>().UnloadAsync();
		await serviceProvider.GetRequiredService<SystemTagValueService>().UnloadAsync();
		serviceProvider.GetRequiredService<IVariableDataCachePool>().ClearValue();
		serviceProvider.GetRequiredService<SiotInterfaceServicePool>().Dispose();
		serviceProvider.GetRequiredService<IVariableEventsPublisher>().RaiseVariableServiceStoped(serviceProvider);
		await base.StopAsync(serviceProvider);
	}
}
