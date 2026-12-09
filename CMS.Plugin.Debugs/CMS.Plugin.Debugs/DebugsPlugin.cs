using System;
using System.Threading.Tasks;
using CMS.RuntimeDB;
using CMS.Unit.Debugs;
using CMS.Unit.Debugs.Abstractions;
using CMS.Unit.Debugs.Abstractions.Repositories;
using CMS.Unit.Debugs.DataSourceImpl;
using CMS.Unit.Debugs.Repository.Repositories;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using SYC.Plugin;
using Structing.Core;
using Structing.Web;

namespace CMS.Plugin.Debugs;

/// <summary>
///
/// </summary>
[EnableApplicationPart]
public class DebugsPlugin : PluginEntry
{
	/// <inheritdoc />
	public override void Register(IRegisteContext context)
	{
		base.Register(context);
		context.Services.AddCore();
		context.Services.AddScoped<IDataDebugRepository, DataDebugRepository<RuntimeDbContext>>();
		context.Services.AddScoped<IEventDebugRepository, EventDebugRepository<RuntimeDbContext>>();
		context.Services.AddTransient<DataDebugDataProcessingUnit>();
		context.Services.AddMediatR(typeof(DebugHandler).Assembly, typeof(DataDebugAddListRequest).Assembly);
	}

	/// <inheritdoc />
	public override Task ReadyAsync(IReadyContext context)
	{
		return base.ReadyAsync(context);
	}

	/// <inheritdoc />
	public override async Task AfterReadyAsync(IReadyContext context)
	{
		await base.AfterReadyAsync(context);
	}

	/// <inheritdoc />
	public override Task StopAsync(IServiceProvider provider)
	{
		return base.StopAsync(provider);
	}
}
