using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CMS.Supervisor.Api.Models;
using CMS.Supervisor.Models;
using CMS.Supervisor.Services;
using CMS.Supervisor.Utils;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CMS.Supervisor.Api;

public static class ServiceApi
{
	public static ServiceStatus ServiceStatus
	{
		get
		{
			ProcessService processService = ApiService.ProcessService;
			if (processService == null || !processService.Running)
			{
				return ServiceStatus.Stopped;
			}
			return ServiceStatus.Started;
		}
	}

	public static IEndpointRouteBuilder MapServiceApi(this IEndpointRouteBuilder app)
	{
		RouteGroupBuilder endpoints = app.MapGroup("/service").WithTags("Service").RequireAuthorization();
		endpoints.MapPost("/start", new Func<Task<Results<Ok, BadRequest<ErrorResponse>>>>(StartService));
		endpoints.MapPost("/stop", new Func<Results<Ok, BadRequest<ErrorResponse>>>(StopService));
		endpoints.MapPost("/restart", new Func<Task<Results<Ok, BadRequest<ErrorResponse>>>>(RestartService));
		endpoints.MapGet("/status", new Func<Ok<ServiceStatus>>(GetServiceStatus));
		endpoints.MapGet("/status/process", new Func<Ok<Dictionary<string, ServiceStatus>>>(GetServiceProcessStatus));
		endpoints.MapGet("/setup/base", new Func<Ok<ServiceSettingsDto>>(GetServiceSettings));
		endpoints.MapGet("/setup/database", new Func<Ok<ServerDatabaseConfig>>(GetDatabaseSettings));
		endpoints.MapPut("/setup/base", new Func<ServiceSettingsDto, Ok>(UpdateServiceSettings));
		endpoints.MapPost("/setup/base/check", new Func<ServiceSettingsDto, Results<Ok<string>, BadRequest<ErrorResponse>>>(CheckServiceSettings));
		endpoints.MapPut("/setup/database", new Func<ServerDatabaseConfig, Ok>(UpdateDatabaseSettings));
		endpoints.MapPost("/setup/database/check", new Func<ServerDatabaseConfig, IConfiguration, Results<Ok<string>, BadRequest<ErrorResponse>>>(CheckDatabaseSettings));
		return app;
	}

	public static async Task<Results<Ok, BadRequest<ErrorResponse>>> StartService()
	{
		try
		{
			if (ApiService.ProcessService != null)
			{
				await ApiService.ProcessService.StartAsync((CancellationToken?)null);
			}
			return TypedResults.Ok();
		}
		catch (Exception ex)
		{
			return TypedResults.BadRequest(ErrorResponse.BadRequest(ex.Message));
		}
	}

	public static Results<Ok, BadRequest<ErrorResponse>> StopService()
	{
		try
		{
			if (ApiService.ProcessService != null)
			{
				ApiService.ProcessService.Stop();
			}
			return TypedResults.Ok();
		}
		catch (Exception ex)
		{
			return TypedResults.BadRequest(ErrorResponse.BadRequest(ex.Message));
		}
	}

	public static async Task<Results<Ok, BadRequest<ErrorResponse>>> RestartService()
	{
		try
		{
			if (ApiService.ProcessService != null)
			{
				ApiService.ProcessService.Stop();
				await ApiService.ProcessService.StartAsync((CancellationToken?)null);
			}
			return TypedResults.Ok();
		}
		catch (Exception ex)
		{
			return TypedResults.BadRequest(ErrorResponse.BadRequest(ex.Message));
		}
	}

	/// <summary>
	/// 获取服务状态
	/// </summary>
	/// <returns></returns>
	public static Ok<ServiceStatus> GetServiceStatus()
	{
		return TypedResults.Ok(ServiceStatus);
	}

	/// <summary>
	/// 获取服务子进程状态
	/// </summary>
	/// <returns></returns>
	public static Ok<Dictionary<string, ServiceStatus>> GetServiceProcessStatus()
	{
		return TypedResults.Ok(new Dictionary<string, ServiceStatus>
		{
			{ "Redis", ServiceStatus },
			{ "InfluxDB", ServiceStatus },
			{ "SIOT", ServiceStatus },
			{ "Server", ServiceStatus },
			{ "Script", ServiceStatus },
			{ "Client", ServiceStatus }
		});
	}

	/// <summary>
	/// 获取基础服务配置
	/// </summary>
	/// <returns></returns>
	public static Ok<ServiceSettingsDto> GetServiceSettings()
	{
		AppDataRepository appData = ApiService.AppData;
		ServerStartOptions val = ((appData != null) ? AppDataRepositoryExtensions.GetServerStartOptions(appData) : null);
		if (val != null)
		{
			return TypedResults.Ok(new ServiceSettingsDto
			{
				Port = val.Port
			});
		}
		return TypedResults.Ok(new ServiceSettingsDto());
	}

	/// <summary>
	/// 更新基础服务配置
	/// </summary>
	/// <param name="dto"></param>
	/// <returns></returns>
	public static Ok UpdateServiceSettings(ServiceSettingsDto dto)
	{
		AppDataRepository appData = ApiService.AppData;
		ServerStartOptions val = ((appData != null) ? AppDataRepositoryExtensions.GetServerStartOptions(appData) : null);
		if (val != null)
		{
			val.Port = dto.Port;
			AppDataRepository appData2 = ApiService.AppData;
			if (appData2 != null)
			{
				AppDataRepositoryExtensions.SaveServerStartOptions(appData2, val);
			}
		}
		return TypedResults.Ok();
	}

	/// <summary>
	/// 检查基础服务配置
	/// </summary>
	/// <param name="dto"></param>
	/// <returns></returns>
	public static Results<Ok<string>, BadRequest<ErrorResponse>> CheckServiceSettings(ServiceSettingsDto dto)
	{
		if (!CheckHelper.PortInUse(dto.Port))
		{
			return TypedResults.Ok("端口未被占用");
		}
		return TypedResults.BadRequest(ErrorResponse.BadRequest("端口被占用"));
	}

	/// <summary>
	/// 获取数据库配置
	/// </summary>
	/// <returns></returns>
	public static Ok<ServerDatabaseConfig> GetDatabaseSettings()
	{
		AppDataRepository appData = ApiService.AppData;
		ServerStartOptions val = ((appData != null) ? AppDataRepositoryExtensions.GetServerStartOptions(appData) : null);
		if (val != null)
		{
			return TypedResults.Ok<ServerDatabaseConfig>(val.DatabaseConfig);
		}
		return TypedResults.Ok<ServerDatabaseConfig>(ServerDatabaseConfig.DefaultMySql);
	}

	/// <summary>
	/// 更新数据库配置
	/// </summary>
	/// <param name="dto"></param>
	/// <returns></returns>
	public static Ok UpdateDatabaseSettings(ServerDatabaseConfig dto)
	{
		AppDataRepository appData = ApiService.AppData;
		ServerStartOptions val = ((appData != null) ? AppDataRepositoryExtensions.GetServerStartOptions(appData) : null);
		if (val != null)
		{
			val.CustomDatabaseConfig = dto;
			AppDataRepository appData2 = ApiService.AppData;
			if (appData2 != null)
			{
				AppDataRepositoryExtensions.SaveServerStartOptions(appData2, val);
			}
		}
		return TypedResults.Ok();
	}

	/// <summary>
	/// 检查数据库配置
	/// </summary>
	/// <param name="dto"></param>
	/// <param name="configuration"></param>
	/// <returns></returns>
	public static Results<Ok<string>, BadRequest<ErrorResponse>> CheckDatabaseSettings(ServerDatabaseConfig dto, [FromServices] IConfiguration configuration)
	{
		if (!CheckHelper.TestDbConnect(configuration, dto, (ILogger)null))
		{
			return TypedResults.BadRequest(ErrorResponse.BadRequest("数据库测试连接失败"));
		}
		return TypedResults.Ok("数据库测试连接成功");
	}
}
