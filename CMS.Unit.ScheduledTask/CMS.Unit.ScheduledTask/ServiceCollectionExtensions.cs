using CMS.Project.Abstractions;
using CMS.Unit.ScheduledTask.Abstractions;
using CMS.Unit.ScheduledTask.Executions;
using CMS.Unit.ScheduledTask.Executions.Executors;
using CMS.Unit.ScheduledTask.Jobs;
using CMS.Unit.ScheduledTask.Pipelines;
using CMS.Unit.ScheduledTask.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.ScheduledTask;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddScheduledTaskServices(this IServiceCollection services)
	{
		services.AddScoped<IProjectService, ScheduledTaskProjectService>();
		services.AddScoped<IScheduledTaskService, ScheduledTaskService>();
		services.AddSingleton<IScheduledLogService, ScheduledLogService>();
		services.AddSingleton<ScheduledJobService>();
		services.AddSingleton<IScheduledTaskPipelineService, ScheduledTaskPipelineService>();
		services.AddTransient<StartLogProcessingUnit>();
		services.AddTransient<TaskExecutionProcessingUnit>();
		services.AddTransient<AlarmRepeatDataSource>();
		services.AddTransient<ExpressionRepeatDataSource>();
		services.AddTransient<UpdateLogDataPool>();
		services.AddTransient<DebugDataProcessingUnit>();
		services.AddTransient<ITaskExecutor, TaskExecutor>();
		services.AddTransient<EntryExecutor>();
		services.AddTransient<IfExecutor>();
		services.AddTransient<SwitchExecutor>();
		services.AddTransient<WrapExecutor>();
		services.AddTransient<NotSupportedExecutor>();
		services.AddTransient<SetVariableExecutor>();
		services.AddTransient<SetVariablesExecutor>();
		services.AddTransient<RequestApiExecutor>();
		services.AddTransient<ExecuteScriptExecutor>();
		services.AddTransient<DataCrudExecutor>();
		services.AddTransient<DataQueryExecutor>();
		services.AddTransient<GetVariablesExecutor>();
		services.AddTransient<WaitingExecutor>();
		return services;
	}
}
