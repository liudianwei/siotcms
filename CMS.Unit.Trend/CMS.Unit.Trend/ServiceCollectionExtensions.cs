using CMS.Project.Abstractions;
using CMS.RuntimeDB;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.Trend.Abstractions;
using CMS.Unit.Trend.Repository;
using CMS.Unit.Trend.Repository.Abstractions;
using CMS.Unit.Trend.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.Trend;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddCore(this IServiceCollection services)
	{
		services.AddScoped<ICurveRepository, CurveRepository<RuntimeDbContext>>();
		services.AddScoped<ICurveGroupRepository, CurveGroupRepository<RuntimeDbContext>>();
		services.AddScoped<ICurveGroupTriggerRepository, CurveGroupTriggerRepository<RuntimeDbContext>>();
		services.AddScoped<ICurveBusinessLabelRepository, CurveBusinessLabelRepository<RuntimeDbContext>>();
		services.AddScoped<ICurveAnalysisRepository, CurveAnalysisRepository<RuntimeDbContext>>();
		services.AddSingleton<IProjectService, TrendProjectService>();
		services.AddTransient<ISIOTListeningCurveGroupService, SIOTListeningCurveGroupService>();
		services.AddSingleton<ISIOTListeningCurveGroupServiceFactory, SIOTListeningCurveGroupServiceFactory>();
		services.AddScoped<VarService>();
		services.AddScoped<IVariableReferenceWorker, TrendVariableReferenceWorker>();
		services.AddAutoMapper(typeof(MappingProfile));
		return services;
	}
}
