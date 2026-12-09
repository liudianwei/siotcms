using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using CMS.Supervisor.Models;
using CMS.Supervisor.Utils;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Supervisor.Api;

public static class SettingApi
{
	public class GeneralSettingsDto
	{
		public string Language { get; set; } = "zh-Hans";

		public StartupSettingsDto Startup { get; set; } = new StartupSettingsDto();

		public ShutdownSettingsDto Shutdown { get; set; } = new ShutdownSettingsDto();

		public AnalysisSettingsDto Analysis { get; set; } = new AnalysisSettingsDto();
	}

	public class SecuritySettingsDto
	{
		public bool EnablePassword { get; set; }

		public string Password { get; set; } = string.Empty;
	}

	public class StartupSettingsDto
	{
		public bool EnableAutoStartup { get; set; }

		public bool EnableServiceAutoStart { get; set; }

		public bool EnableServiceAutoRestart { get; set; }

		public bool EnableClientAutoStart { get; set; }
	}

	public class ShutdownSettingsDto
	{
		public bool EnableAutoShutdownWithClient { get; set; }
	}

	public class AnalysisSettingsDto
	{
		public bool EnableShareAnalyticalData { get; set; }
	}

	public static IEndpointRouteBuilder MapSettingApi(this IEndpointRouteBuilder app)
	{
		RouteGroupBuilder endpoints = app.MapGroup("/setting").WithTags("Setting").RequireAuthorization();
		endpoints.MapGet("/general/languages", new Func<Ok<Dictionary<string, string>>>(GetLanguageList));
		endpoints.MapGet("/general", new Func<Ok<GeneralSettingsDto>>(GetGeneralSettings));
		endpoints.MapPut("/general", new Func<GeneralSettingsDto, Ok>(UpdateGeneralSettings));
		endpoints.MapGet("/security", new Func<Ok<SecuritySettingsDto>>(GetSecuritySettings));
		endpoints.MapPut("/security", new Func<SecuritySettingsDto, Ok>(UpdateSecuritySettings));
		endpoints.MapGet("/autobackup", new Func<HttpContext, Ok<BackupModel>>(GetAutoBackupSettings));
		endpoints.MapPut("/autobackup", new Func<HttpContext, Ok<BackupModel>>(SetAutoBackupSettings));
		return app;
	}

	/// <summary>
	/// 获取可用语言列表
	/// </summary>
	/// <returns></returns>
	public static Ok<Dictionary<string, string>> GetLanguageList()
	{
		return TypedResults.Ok(new Dictionary<string, string> { { "zh-Hans", "简体中文" } });
	}

	/// <summary>
	/// 获取通用配置
	/// </summary>
	/// <returns></returns>
	public static Ok<GeneralSettingsDto> GetGeneralSettings()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		GeneralSettingsDto generalSettingsDto = new GeneralSettingsDto();
		AppDataRepository appData = ApiService.AppData;
		ProcessServiceOptions val = ((appData != null) ? AppDataRepositoryExtensions.GetProcessServiceOptions(appData) : null);
		AppDataRepository appData2 = ApiService.AppData;
		AnalyzeOptions val2 = ((appData2 != null) ? AppDataRepositoryExtensions.GetAnalyzeOptions(appData2) : null);
		if (val != null)
		{
			string appName = AppConsts.GetAppName(ApiService.AppOptions.Mode);
			generalSettingsDto.Startup.EnableAutoStartup = AutoStartTool.IsEnableAutoStart(appName);
			generalSettingsDto.Startup.EnableServiceAutoStart = val.AutoStart;
			generalSettingsDto.Startup.EnableServiceAutoRestart = val.AutoRestart;
			generalSettingsDto.Startup.EnableClientAutoStart = val.UseClient;
			generalSettingsDto.Analysis.EnableShareAnalyticalData = val2 != null && val2.ShareAnalyzeData;
		}
		return TypedResults.Ok(generalSettingsDto);
	}

	/// <summary>
	/// 更新通用配置
	/// </summary>
	/// <param name="dto"></param>
	/// <returns></returns>
	public static Ok UpdateGeneralSettings(GeneralSettingsDto dto)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected Obj, but got Unknown
		string appName = AppConsts.GetAppName(ApiService.AppOptions.Mode);
		AutoStartTool.SetAutoStart(dto.Startup.EnableAutoStartup, appName, false);
		AppDataRepository appData = ApiService.AppData;
		ProcessServiceOptions val = ((appData != null) ? AppDataRepositoryExtensions.GetProcessServiceOptions(appData) : null);
		if (val == null)
		{
			val = new ProcessServiceOptions();
		}
		val.AutoStart = dto.Startup.EnableServiceAutoStart;
		val.AutoRestart = dto.Startup.EnableServiceAutoRestart;
		val.UseClient = dto.Startup.EnableClientAutoStart;
		AppDataRepository appData2 = ApiService.AppData;
		if (appData2 != null)
		{
			AppDataRepositoryExtensions.SaveProcessServiceOptions(appData2, val);
		}
		AppDataRepository appData3 = ApiService.AppData;
		AnalyzeOptions val2 = ((appData3 != null) ? AppDataRepositoryExtensions.GetAnalyzeOptions(appData3) : null);
		if (val2 == null)
		{
			val2 = new AnalyzeOptions();
		}
		val2.ShareAnalyzeData = dto.Analysis.EnableShareAnalyticalData;
		AppDataRepository appData4 = ApiService.AppData;
		if (appData4 != null)
		{
			AppDataRepositoryExtensions.SaveAnalyzeOptions(appData4, val2);
		}
		return TypedResults.Ok();
	}

	/// <summary>
	/// 获取安全配置
	/// </summary>
	/// <returns></returns>
	public static Ok<SecuritySettingsDto> GetSecuritySettings()
	{
		return TypedResults.Ok(new SecuritySettingsDto
		{
			EnablePassword = File.Exists(AppConsts.AccessTokenFilePath)
		});
	}

	/// <summary>
	/// 获取自动备份设置
	/// </summary>
	/// <param name="context"></param>
	/// <returns></returns>
	public static Ok<BackupModel> GetAutoBackupSettings(HttpContext context)
	{
		return TypedResults.Ok<BackupModel>(context.RequestServices.GetRequiredService<TimerBackupManager>().GetBackupMode());
	}

	/// <summary>
	/// 获取自动备份设置
	/// </summary>
	/// <param name="context"></param>
	/// <returns></returns>
	public static Ok<BackupModel> SetAutoBackupSettings(HttpContext context)
	{
		BackupModel val = JsonSerializer.Deserialize<BackupModel>(new StreamReader(context.Request.Body).ReadToEndAsync().GetAwaiter().GetResult(), new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true,
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase
		});
		context.RequestServices.GetRequiredService<TimerBackupManager>().SetBackupMode(val);
		return TypedResults.Ok<BackupModel>(val);
	}

	/// <summary>
	/// 更新安全配置
	/// </summary>
	/// <param name="dto"></param>
	/// <returns></returns>
	public static Ok UpdateSecuritySettings(SecuritySettingsDto dto)
	{
		if (dto.EnablePassword && !string.IsNullOrWhiteSpace(dto.Password))
		{
			string md5Hash = GetMd5Hash(dto.Password);
			File.WriteAllText(AppConsts.AccessTokenFilePath, md5Hash);
			HashBearerHandler.StoredToken = md5Hash;
		}
		else if (File.Exists(AppConsts.AccessTokenFilePath))
		{
			File.Delete(AppConsts.AccessTokenFilePath);
			HashBearerHandler.StoredToken = null;
		}
		return TypedResults.Ok();
	}

	private static string GetMd5Hash(string input)
	{
		using MD5 mD = MD5.Create();
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		byte[] array = mD.ComputeHash(bytes);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("x2"));
		}
		return stringBuilder.ToString();
	}
}
