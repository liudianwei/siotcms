using CMS.Unit.Variable.Repository;
using CMS.Unit.Variable.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Microsoft.Extensions.DependencyInjection;

public static class VariableRepositoryServiceCollectionExtensions
{
	public static IServiceCollection AddVariableRepository<TDbContext>(this IServiceCollection services) where TDbContext : DbContext
	{
		services.AddScoped<IVarTagRepository, VarTagRepository<TDbContext>>();
		services.AddScoped<IVarGroupRepository, VarGroupRepository<TDbContext>>();
		services.AddScoped<IVarTunnelRepository, VarTunnelRepository<TDbContext>>();
		services.AddScoped<IVarIntervalRepository, VarIntervalRepository<TDbContext>>();
		services.AddScoped<IVarHeartbeatRepository, VarHeartbeatRepository<TDbContext>>();
		services.AddScoped<IVarRefTypeRepository, VarRefTypeRepository<TDbContext>>();
		services.AddScoped<IVarRefTypeTemplateRepository, VarRefTypeTemplateRepository<TDbContext>>();
		return services;
	}
}
