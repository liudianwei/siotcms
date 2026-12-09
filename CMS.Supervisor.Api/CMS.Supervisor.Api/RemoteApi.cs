using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Ao.Lang.Runtime;
using CMS.Framework.Authorization.Utils;
using CMS.Supervisor.Api.Models;
using CMS.Supervisor.Models;
using CMS.Supervisor.ProcessRunners;
using CMS.Supervisor.Utils;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Supervisor.Api;

public static class RemoteApi
{
	public static IEndpointRouteBuilder MapRemoteApi(this IEndpointRouteBuilder app)
	{
		RouteGroupBuilder endpoints = app.MapGroup("/remote").WithTags("Remote").RequireAuthorization();
		endpoints.MapPost("/start", new Func<Task<Results<Ok, BadRequest<ErrorResponse>>>>(StartService));
		endpoints.MapPost("/stop", new Func<Results<Ok, BadRequest<ErrorResponse>>>(StopService));
		endpoints.MapPost("/restart", new Func<Task<Results<Ok, BadRequest<ErrorResponse>>>>(RestartService));
		endpoints.MapGet("/status", new Func<Task<Ok<RemoteConnectStatus>>>(GetServiceStatus));
		endpoints.MapGet("/setup", new Func<Ok<RemoteStartOptions>>(GetServiceSettings));
		endpoints.MapPut("/setup", new Func<RemoteStartOptions, Results<Ok, BadRequest<ErrorResponse>>>(UpdateServiceSettings));
		endpoints.MapGet("/adapters", new Func<Ok<Dictionary<string, string>>>(GetAdapters));
		return app;
	}

	/// <summary>
	/// 启动远程运维
	/// </summary>
	/// <returns></returns>
	public static async Task<Results<Ok, BadRequest<ErrorResponse>>> StartService()
	{
		RemoteProcessRunner remoteProcessRunner = ApiService.ServiceProvider.GetRequiredService<RemoteProcessRunner>();
		try
		{
			remoteProcessRunner.SetStartInfo(true);
			(int, string) tuple = await remoteProcessRunner.StartAsync(false);
			if (tuple.Item1 == 0)
			{
				return TypedResults.Ok();
			}
			((ProcessRunner)remoteProcessRunner).Stop();
			return TypedResults.BadRequest(ErrorResponse.BadRequest(LanguageManager.Instance.Root["Server:Message:ApplyFail", Array.Empty<object>()] + "：" + tuple.Item2));
		}
		catch (Exception ex)
		{
			((ProcessRunner)remoteProcessRunner).Stop();
			return TypedResults.BadRequest(ErrorResponse.BadRequest(ex.Message));
		}
	}

	/// <summary>
	/// 停止远程运维
	/// </summary>
	/// <returns></returns>
	public static Results<Ok, BadRequest<ErrorResponse>> StopService()
	{
		RemoteProcessRunner requiredService = ApiService.ServiceProvider.GetRequiredService<RemoteProcessRunner>();
		try
		{
			((ProcessRunner)requiredService).Stop();
			return TypedResults.Ok();
		}
		catch (Exception ex)
		{
			return TypedResults.BadRequest(ErrorResponse.BadRequest(ex.Message));
		}
	}

	/// <summary>
	/// 重启远程运维
	/// </summary>
	/// <returns></returns>
	public static async Task<Results<Ok, BadRequest<ErrorResponse>>> RestartService()
	{
		RemoteProcessRunner remoteProcessRunner = ApiService.ServiceProvider.GetRequiredService<RemoteProcessRunner>();
		try
		{
			((ProcessRunner)remoteProcessRunner).Stop();
			await Task.Delay(1000);
			(int, string) tuple = await remoteProcessRunner.StartAsync(false);
			if (tuple.Item1 == 0)
			{
				return TypedResults.Ok();
			}
			((ProcessRunner)remoteProcessRunner).Stop();
			return TypedResults.BadRequest(ErrorResponse.BadRequest(LanguageManager.Instance.Root["Server:Message:ApplyFail", Array.Empty<object>()] + "：" + tuple.Item2));
		}
		catch (Exception ex)
		{
			((ProcessRunner)remoteProcessRunner).Stop();
			return TypedResults.BadRequest(ErrorResponse.BadRequest(ex.Message));
		}
	}

	/// <summary>
	/// 获取远程运维状态
	/// </summary>
	/// <returns></returns>
	public static async Task<Ok<RemoteConnectStatus>> GetServiceStatus()
	{
		RemoteProcessRunner requiredService = ApiService.ServiceProvider.GetRequiredService<RemoteProcessRunner>();
		try
		{
			bool status = ((ProcessRunner)requiredService).Process != null && !((ProcessRunner)requiredService).Process.HasExited;
			bool connectStatus = false;
			if (status)
			{
				connectStatus = await requiredService.GetConnectStatusAsync();
			}
			return TypedResults.Ok(new RemoteConnectStatus
			{
				Status = status,
				ConnectStatus = connectStatus
			});
		}
		catch (Exception)
		{
			return TypedResults.Ok(new RemoteConnectStatus
			{
				Status = false,
				ConnectStatus = false
			});
		}
	}

	/// <summary>
	/// 获取远程运维配置
	/// </summary>
	/// <returns></returns>
	public static Ok<RemoteStartOptions> GetServiceSettings()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		AppDataRepository appData = ApiService.AppData;
		RemoteStartOptions val = ((appData != null) ? AppDataRepositoryExtensions.GetRemoteStartOptions(appData) : null);
		if (val == null)
		{
			val = new RemoteStartOptions();
		}
		if (string.IsNullOrEmpty(val.Sn))
		{
			val.Sn = MachineId.Value();
		}
		if (string.IsNullOrEmpty(val.VerifCode))
		{
			val.VerifCode = RandomHelper.GetRandomString(4);
		}
		List<NetworkInterface> networkInterfaces = GetNetworkInterfaces();
		if (string.IsNullOrEmpty(val.Adapter))
		{
			val.Adapter = networkInterfaces.FirstOrDefault((NetworkInterface x) => x.OperationalStatus == OperationalStatus.Up)?.Id ?? networkInterfaces.FirstOrDefault()?.Id ?? "";
		}
		return TypedResults.Ok<RemoteStartOptions>(val);
	}

	/// <summary>
	/// 更新远程运维配置
	/// </summary>
	/// <param name="dto"></param>
	/// <returns></returns>
	public static Results<Ok, BadRequest<ErrorResponse>> UpdateServiceSettings(RemoteStartOptions dto)
	{
		try
		{
			EnsureRemoteConfig(dto);
			AppDataRepository appData = ApiService.AppData;
			if (appData != null)
			{
				AppDataRepositoryExtensions.SaveRemoteStartOptions(appData, dto);
			}
		}
		catch (Exception ex)
		{
			return TypedResults.BadRequest(ErrorResponse.BadRequest(ex.Message));
		}
		return TypedResults.Ok();
	}

	/// <summary>
	/// 获取远程运维网卡
	/// </summary>
	/// <returns></returns>
	public static Ok<Dictionary<string, string>> GetAdapters()
	{
		return TypedResults.Ok(GetNetworkInterfaces().ToDictionary((NetworkInterface x) => x.Id, (NetworkInterface x) => x.Name));
	}

	private static void EnsureRemoteConfig(RemoteStartOptions remoteConfig)
	{
		if (string.IsNullOrEmpty(remoteConfig.Adapter))
		{
			throw new ArgumentException(LanguageManager.Instance.Root["Server:Message:NetworkNull", Array.Empty<object>()]);
		}
		if (string.IsNullOrEmpty(remoteConfig.Server))
		{
			throw new ArgumentException(LanguageManager.Instance.Root["Server:Message:ServerNull", Array.Empty<object>()]);
		}
		if (!IPHelper.IsDomain(remoteConfig.Server) && !IPHelper.IsLocalIp(remoteConfig.Server))
		{
			throw new ArgumentException(LanguageManager.Instance.Root["Server:Message:ServerError", Array.Empty<object>()]);
		}
		if (string.IsNullOrEmpty(remoteConfig.VerifCode))
		{
			throw new ArgumentException(LanguageManager.Instance.Root["Server:Message:VerifCodeNull", Array.Empty<object>()]);
		}
		if (!Regex.IsMatch(remoteConfig.VerifCode, "^[0-9a-zA-Z_-]+$"))
		{
			throw new ArgumentException(LanguageManager.Instance.Root["Server:Message:VerifCodeError", Array.Empty<object>()]);
		}
	}

	private static List<NetworkInterface> GetNetworkInterfaces()
	{
		return (from ni in NetworkInterface.GetAllNetworkInterfaces()
			where ni.NetworkInterfaceType == NetworkInterfaceType.Ethernet || ni.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 || ni.NetworkInterfaceType == NetworkInterfaceType.Wman || ni.NetworkInterfaceType == NetworkInterfaceType.Wwanpp || ni.NetworkInterfaceType == NetworkInterfaceType.Wwanpp2
			select ni).ToList();
	}
}
