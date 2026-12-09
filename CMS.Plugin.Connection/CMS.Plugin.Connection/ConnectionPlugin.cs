using CMS.ConfigDb;
using CMS.Framework.AspNetCore.Models.SignalR;
using CMS.Project.Abstractions;
using CMS.Unit.Connection;
using CMS.Unit.Connection.Abstractions;
using CMS.Unit.Connection.Abstractions.Apis;
using CMS.Unit.Connection.DataProcessingUnitImpl;
using CMS.Unit.Connection.Models;
using CMS.Unit.Connection.Repository;
using CMS.Unit.Connection.Repository.Abstractions;
using CMS.Unit.Connection.Repository.Abstractions.Apis;
using CMS.Unit.Connection.Repository.Apis;
using CMS.Unit.Connection.Services;
using CMS.Unit.Connection.Services.Apis;
using CMS.Unit.Connection.Services.DatabaseConverter;
using CMS.Unit.Connection.Services.OpcUa;
using CMS.Unit.Data.Abstractions.DataSetProviders;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.RuntimeValue.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SYC.Plugin;
using Structing.AspNetCore;
using Structing.Core;
using Structing.Web;

namespace CMS.Plugin.Connection;

[EnableApplicationPart]
public class ConnectionPlugin : PluginEntry
{
	public override void Register(IRegisteContext context)
	{
		base.Register(context);
		IConfiguration configuration = context.Features.GetConfiguration();
		context.Services.AddScoped<IConnectionService, ConnectionService>();
		context.Services.AddScoped<IConnectMqttService, ConnectMqttService>();
		context.Services.AddScoped<IConnectionItemRepository, ConnectionItemRepository<ConfigDbContext>>();
		context.Services.AddScoped<ITableItemRepository, TableItemRepository<ConfigDbContext>>();
		context.Services.AddScoped<ICloudVariableItemRepository, CloudVariableItemRepository<ConfigDbContext>>();
		context.Services.AddSingleton<IProjectService, ConnectionProjectService>();
		context.Services.Configure<UpCloudServiceOptions>(configuration.GetSection("CloudIotDevice"));
		context.Services.Configure<CppSdkConfig>(configuration.GetSection("CppSdkConfig"));
		context.Services.AddSingleton<IProjectService, ConnectionUpCloudProjectService>();
		context.Services.AddTransient<ConnectionServiceUnit>();
		context.Services.AddSingleton(new SignalREntrity(typeof(ConnectionHub), "/hubs/v1/connection"));
		context.Services.AddScoped<IVariableReferenceWorker, ConnectionVariableReferenceWorker>();
		context.Services.AddSingleton<ExecuteCacheManager>();
		context.Services.AddScoped<IDBConnectionItemService, DBConnectionItemService>();
		context.Services.AddTransient<ITableOperationService, TableOperationService>();
		context.Services.AddScoped<IDataSetProvider, ConnectionDataSetProvider>();
		context.Services.AddScoped<IProjectRuntimeMigrator, ConnectionProjectRuntimeMigrator>();
		context.Services.AddTransient<DatabaseConverterFactory>();
		context.Services.AddSingleton<IOpcUaService, OpcUaService>();
		context.Services.AddScoped<IApiServiceConfigRepository, ApiServiceConfigRepository<ConfigDbContext>>();
		context.Services.AddScoped<IGlobalParameterRepository, GlobalParameterRepository<ConfigDbContext>>();
		context.Services.AddScoped<IGlobalParameterAdjustRepository, GlobalParameterAdjustRepository<ConfigDbContext>>();
		context.Services.AddScoped<IApiConfigRepository, ApiConfigRepository<ConfigDbContext>>();
		context.Services.AddScoped<IApiParameterRepository, ApiParameterRepository<ConfigDbContext>>();
		context.Services.AddScoped<IParameterAttributeRepository, ParameterAttributeRepository<ConfigDbContext>>();
		context.Services.AddScoped<IApiServiceConfigService, ApiServiceConfigService>();
		context.Services.AddScoped<IGlobalParameterService, GlobalParameterService>();
		context.Services.AddScoped<IApiConfigService, ApiConfigService>();
		context.Services.AddScoped<IApiParameterService, ApiParameterService>();
		context.Services.AddScoped<IParameterAttributeService, ParameterAttributeService>();
		context.Services.AddAutoMapper(typeof(AutoMapperProfile));
		context.Services.AddScoped<IVariableReferenceWorker, InterconnectionVariableReferenceWorker>();
		context.Services.AddScoped<IApiInvokedLogRepository, ApiInvokedLogRepository>();
		context.Services.AddScoped<IApiInvokedLogQueryService, ApiInvokedLogQueryService>();
		context.Services.AddScoped<IApiInvokeService, ApiInvokeService>();
		context.Services.AddScoped<VariableParameterValueResolver>();
		context.Services.AddSingleton<IApiInvokedLogWriter, ApiInvokedLogWriter>();
		context.Services.AddScoped<IProjectRuntimeMigrator, FilingTableMigrator>();
		context.Services.AddSingleton((IDataMigrationProvider)new DefaultDataMigrationProvider("177f7a0a-6512-4427-a52c-81362183e7f5", "请求Headers", "TEXT"));
		context.Services.AddSingleton((IDataMigrationProvider)new DefaultDataMigrationProvider("177f7a0a-6512-4427-a52c-81362183e7f5", "请求Body", "TEXT"));
		context.Services.AddSingleton((IDataMigrationProvider)new DefaultDataMigrationProvider("177f7a0a-6512-4427-a52c-81362183e7f5", "响应Headers", "TEXT"));
		context.Services.AddSingleton((IDataMigrationProvider)new DefaultDataMigrationProvider("177f7a0a-6512-4427-a52c-81362183e7f5", "响应Body", "TEXT"));
		context.Services.AddSingleton((IDataMigrationProvider)new DefaultDataMigrationProvider("177f7a0a-6512-4427-a52c-81362183e7f5", "请求地址", "TEXT"));
	}
}
