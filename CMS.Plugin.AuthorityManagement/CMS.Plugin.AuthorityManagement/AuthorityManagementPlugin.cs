using System.Collections;
using System.Threading.Tasks;
using Autofac;
using Autofac.Extras.DynamicProxy;
using CMS.Framework.Login;
using CMS.Plugin.Alarm;
using CMS.Project.Abstractions;
using CMS.RuntimeDb.Models.Entities;
using CMS.Unit.Authority.Jobs;
using CMS.Unit.Authority.LoginRule;
using CMS.Unit.Authority.Repository;
using CMS.Unit.Authority.Repository.Abstracstions;
using CMS.Unit.Authority.Services;
using CMS.Unit.Authority.Services.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SYC.Plugin;
using Structing.Core;
using Structing.Web;

namespace CMS.Plugin.AuthorityManagement;

[EnableApplicationPart]
public class AuthorityManagementPlugin : PluginEntry
{
	public override void Register(IRegisteContext context)
	{
		base.Register(context);
		IServiceCollection services = context.Services;
		services.AddScoped<IOrganizationService, OrganizationService>();
		services.AddScoped<IRoleClaimService, RoleClaimService>();
		services.AddScoped<IOrganizationClaimService, OrganizationClaimService>();
		services.AddScoped<IUserRepository, UserRepository>();
		services.AddScoped<IRoleRepository, RoleRepository>();
		services.AddScoped<IOrganizationRepository, OrganizationRepository>();
		services.AddScoped<IUserRoleRepository, UserRoleRepository>();
		services.AddScoped<IRoleClaimRepository, RoleClaimRepository>();
		services.AddScoped<IPasswordHistoryRepository, PasswordHistoryRepository>();
		services.AddScoped<IOrganizationClaimRepository, OrganizationClaimRepository>();
		services.AddScoped<IProjectRuntimeMigrator, AuthorityRuntimeMigrator>();
		services.AddSingleton<ScheduleJobService>();
		services.AddSingleton<ILoginFailCache, LoginFailCache>();
		services.TryAddScoped<IUserExtendConfig, SampleUserExtendConfig>();
		services.TryAddScoped<IUserExtendService, DefaultUserExtendService>();
	}

	public override void ConfigureContainer(ContainerBuilder builder)
	{
		base.ConfigureContainer(builder);
		builder.RegisterType<UserService>().As<IUserService>().InstancePerLifetimeScope()
			.EnableInterfaceInterceptors();
		builder.RegisterType<RoleService>().As<IRoleService>().InstancePerLifetimeScope()
			.EnableInterfaceInterceptors();
	}

	public override Task AfterReadyAsync(IReadyContext context)
	{
		context.GetRequiredService<LoginRuleGroup<CMSUser>>().Add(new TouristLoginRule());
		context.Features.GetApplicationBuilder().ApplicationServices.GetRequiredService<ScheduleJobService>();
		return Task.CompletedTask;
	}
}
