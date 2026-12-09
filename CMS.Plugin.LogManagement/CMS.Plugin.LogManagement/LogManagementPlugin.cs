using System.Collections;
using System.Threading.Tasks;
using Autofac;
using Autofac.Extras.DynamicProxy;
using CMS.Plugin.LogManagement.Services;
using CMS.Plugin.LogManagement.Services.Abstractions;
using CMS.Unit.Log;
using CMS.Unit.Log.Jobs;
using CMS.Unit.Log.Models;
using CMS.Unit.Log.Repository;
using CMS.Unit.Log.Repository.Abstractions;
using CMS.Unit.Log.Services;
using CMS.Unit.Log.Services.Abstractions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using SYC.Plugin;
using Structing.Core;
using Structing.Web;

namespace CMS.Plugin.LogManagement;

[EnableApplicationPart]
public class LogManagementPlugin : PluginEntry
{
	public override void Register(IRegisteContext context)
	{
		base.Register(context);
		IServiceCollection services = context.Services;
		services.AddScoped<IQueryLogService, QueryLogService>();
		services.AddScoped<IExportLogService, ExportLogService>();
		services.AddScoped<IItemService, ItemService>();
		services.AddScoped<ILoginLogRepository, LoginLogRepository>();
		services.AddScoped<IDeviceLogRepository, DeviceLogRepository>();
		services.AddScoped<IModuleLogRepository, ModuleLogRepository>();
		services.AddSingleton<ScheduleJobService>();
		services.AddMediatR(typeof(AddLogHandler).Assembly, typeof(DeviceLogAddRequest).Assembly);
	}

	public override void ConfigureContainer(ContainerBuilder builder)
	{
		base.ConfigureContainer(builder);
		builder.RegisterType<RecordLogService>().As<IRecordLogService>().InstancePerDependency()
			.EnableInterfaceInterceptors();
	}

	public override Task AfterReadyAsync(IReadyContext context)
	{
		context.Features.GetApplicationBuilder().ApplicationServices.GetRequiredService<ScheduleJobService>();
		return Task.CompletedTask;
	}
}
