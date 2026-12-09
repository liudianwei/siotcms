using CMS.Units.UserBehaviorAnalysis.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions.Browser;
using CMS.Units.UserBehaviorAnalysis.Abstractions.Server;
using CMS.Units.UserBehaviorAnalysis.Browser;
using CMS.Units.UserBehaviorAnalysis.Server;
using CMS.Units.UserBehaviorAnalysis.StatisticWork;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Units.UserBehaviorAnalysis;

public static class ServiceExtensions
{
	public static IServiceCollection AddUserBehaviorAnalysis(this IServiceCollection services)
	{
		services.AddSingleton<UserBehaviorAnalysisService>();
		services.AddScoped<CMS.Units.UserBehaviorAnalysis.Abstractions.Browser.IUserBehaviorAnalysisRecorder, CMS.Units.UserBehaviorAnalysis.Browser.UserBehaviorAnalysisRecorder>();
		services.AddScoped<CMS.Units.UserBehaviorAnalysis.Abstractions.Server.IUserBehaviorAnalysisRecorder, CMS.Units.UserBehaviorAnalysis.Server.UserBehaviorAnalysisRecorder>();
		services.AddScoped<IUserBehaviorAnalysisStatisticWork, AggregateTableFieldSumStatisticWork>();
		services.AddScoped<IUserBehaviorAnalysisStatisticWork, AggregateTableSumStatisticWork>();
		services.AddScoped<IUserBehaviorAnalysisStatisticWork, AlarmPointSumStatisticWork>();
		services.AddScoped<IUserBehaviorAnalysisStatisticWork, CalculatedFieldSumStatisticWork>();
		services.AddScoped<IUserBehaviorAnalysisStatisticWork, FilingTableFieldSumStatisticWork>();
		services.AddScoped<IUserBehaviorAnalysisStatisticWork, FilingTableSumStatisticWork>();
		services.AddScoped<IUserBehaviorAnalysisStatisticWork, TranslateTextSumStatisticWork>();
		services.AddScoped<IUserBehaviorAnalysisStatisticWork, TranslateLanguageSumStatisticWork>();
		services.AddSingleton<IUserBehaviorAnalysisStatisticWork, ServerSurvivalTimeStatisticWork>();
		services.AddSingleton<IUserBehaviorAnalysisStatisticWork, ProjectSumStatisticWork>();
		services.AddScoped<IUserBehaviorAnalysisStatisticWork, DeviceSumStatisticWork>();
		services.AddScoped<IUserBehaviorAnalysisStatisticWork, IOVariableSumStatisticWork>();
		services.AddScoped<IUserBehaviorAnalysisStatisticWork, InnerVariableSumStatisticWork>();
		services.AddScoped<IUserBehaviorAnalysisStatisticWork, CustomPageSumStatisticWork>();
		return services;
	}

	public static IApplicationBuilder UseUserBehaviorAnalysis(this IApplicationBuilder builder)
	{
		builder.ApplicationServices.GetRequiredService<UserBehaviorAnalysisService>();
		return builder;
	}
}
