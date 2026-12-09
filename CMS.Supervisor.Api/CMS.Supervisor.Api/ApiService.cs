using System;
using CMS.Framework.Authorization;
using CMS.Supervisor.Models;
using CMS.Supervisor.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CMS.Supervisor.Api;

public static class ApiService
{
	public static IServiceProvider ServiceProvider { get; private set; }

	public static AppDataRepository AppData { get; private set; }

	public static AppOptions AppOptions { get; private set; }

	public static ProcessService ProcessService { get; private set; }

	public static ProjectService ProjectService { get; private set; }

	public static IAuthorizationService AuthService { get; private set; }

	public static IAuthorizationInfoService AuthInfoService { get; private set; }

	public static void Init(IServiceProvider serviceProvider)
	{
		ServiceProvider = serviceProvider;
		AppOptions = serviceProvider.GetRequiredService<IOptions<AppOptions>>().Value;
		AppData = serviceProvider.GetRequiredService<AppDataRepository>();
		ProcessService = serviceProvider.GetRequiredService<ProcessService>();
		ProjectService = serviceProvider.GetRequiredService<ProjectService>();
		AuthService = serviceProvider.GetRequiredService<IAuthorizationService>();
		AuthInfoService = serviceProvider.GetRequiredService<IAuthorizationInfoService>();
	}
}
