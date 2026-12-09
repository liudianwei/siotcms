using System;
using System.IO;
using System.Threading.Tasks;
using CMS.Framework.AspNetCore.Models.SignalR;
using CMS.Plugin.DataMiningTry.Hubs;
using CMS.Plugin.DataMiningTry.Services;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using SYC.Plugin;
using Structing.Core;
using Structing.Web;

namespace CMS.Plugin.DataMiningTry;

[EnableApplicationPart]
public class DataMiningTryPlugin : PluginEntry
{
	private IServiceScopeFactory scopeFactory;

	public override void Register(IRegisteContext context)
	{
		base.Register(context);
		context.Services.AddSingleton<DataMiningManager>();
		context.Services.AddSingleton<IDataMiningStore, FileDataMiningStore>((IServiceProvider s) =>
		{
			string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DataMining");
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			return new FileDataMiningStore(new DirectoryInfo(path));
		});
		context.Services.AddSingleton(new SignalREntrity(typeof(DataMiningTryHub), "/hubs/v1/dataminingtry"));
	}

	public override Task ReadyAsync(IReadyContext context)
	{
		scopeFactory = context.Provider.GetRequiredService<IServiceScopeFactory>();
		DataMiningSession.GlobalMiningRecorded += OnGlobalMiningRecorded;
		return base.ReadyAsync(context);
	}

	private async void OnGlobalMiningRecorded(object? sender, MiningRecordedEventArgs e)
	{
		using IServiceScope scope = scopeFactory.CreateScope();
		await scope.ServiceProvider.GetRequiredService<IHubContext<DataMiningTryHub>>().Clients.Group(e.SessionId).SendAsync(DataMiningTryHub.OnRecrivedDataMiningRecord, e);
	}
}
