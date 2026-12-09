using System;
using CMS.EventBus.Abstractions;
using CMS.Project.Abstractions;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.Abstractions.Event;
using CMS.Unit.Alarm.Abstractions.Repository;
using CMS.Unit.Alarm.Abstractions.Services;
using CMS.Unit.Alarm.Models;
using CMS.Unit.Alarm.Repository;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.RuntimeValue.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.Alarm;

public static class ServiceExtensions
{
	public static void AddAlarmManagerService<TDbContext>(this IServiceCollection services) where TDbContext : DbContext
	{
		services.AddScoped<IAlarmGroupService, AlarmGroupService>();
		services.AddScoped<IAlarmLevelService, AlarmLevelService>();
		services.AddScoped<IAlarmPointService, AlarmPointService>();
		services.AddScoped<IAlarmRecordConfigService, AlarmRecordConfigService>();
		services.AddScoped<IAlarmTypeGroupService, AlarmTypeGroupService>();
		services.AddScoped<IAlarmTypeService, AlarmTypeService>();
		services.AddScoped<IAlarmMultipleLanguageService, AlarmMultipleLanguageService>();
		services.AddScoped<IAlarmProcessValueConfigService, AlarmProcessValueConfigService>();
		services.AddScoped<IAlarmTableService, AlarmTableService>();
		services.AddScoped<IAlarmConfigService, AlarmConfigService>();
		services.AddScoped<IAlarmFolderRepository, AlarmFolderRepository<TDbContext>>();
		services.AddScoped<IAlarmGroupRepository, AlarmGroupRepository<TDbContext>>();
		services.AddScoped<IAlarmLevelRepository, AlarmLevelRepository<TDbContext>>();
		services.AddScoped<IAlarmPoint_AlarmTypeRepository, AlarmPoint_AlarmTypeRepository<TDbContext>>();
		services.AddScoped<IAlarmPointRepository, AlarmPointRepository<TDbContext>>();
		services.AddScoped<IAlarmRecordConfigRepository, AlarmRecordConfigRepository<TDbContext>>();
		services.AddScoped<IAlarmTypeGroupRepository, AlarmTypeGroupRepository<TDbContext>>();
		services.AddScoped<IAlarmTypeRepository, AlarmTypeRepository<TDbContext>>();
		services.AddScoped<IAlarmRecordRepository, AlarmRecordRepository>();
		services.AddScoped<IAlarmProcessValueConfigRepository, AlarmProcessValueConfigRepository<TDbContext>>();
		services.AddScoped<IAlarmPointProcessValueRepository, AlarmPointProcessValueRepository<TDbContext>>();
		services.AddScoped<IAlarmSaveFrequencyConfigRepository, AlarmSaveFrequencyConfigRepository<TDbContext>>();
		services.AddSingleton<IAlarmDataOperator, AlarmDataOperator>();
		services.AddSingleton<VariableAlarmEventHandler>();
		services.AddSingleton<IProjectService, AlarmProjectService>();
		services.AddScoped<IVariableReferenceWorker, AlarmVariableReferenceWorker>();
		services.AddSingleton<AlarmProcessor>();
		services.AddSingleton((IDataMigrationProvider)new DefaultDataMigrationProvider(AlarmTableConst.AlarmRealtimeTableID.ToString(), AlarmTableConst.报警值, "TEXT"));
		services.AddSingleton((IDataMigrationProvider)new DefaultDataMigrationProvider(AlarmTableConst.AlarmHistoryTableID.ToString(), AlarmTableConst.报警值, "TEXT"));
	}

	public static IServiceProvider UseAlarmManagerService(this IServiceProvider builder)
	{
		builder.GetRequiredService<IEventBus>().Subscribe<VariableAlarmEvent, VariableAlarmEventHandler>();
		return builder;
	}
}
