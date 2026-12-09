using System;
using System.IO;
using CMS.Supervisor.Models;
using CMS.Supervisor.Services;
using CMS.Supervisor.Utils;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CMS.Supervisor.Api;

public static class InfoApi
{
	public static IEndpointRouteBuilder MapInfoApi(this IEndpointRouteBuilder app)
	{
		RouteGroupBuilder endpoints = app.MapGroup("/info").WithTags("Info").RequireAuthorization();
		endpoints.MapGet("/base", new Func<HttpContext, Ok<InfoDto>>(GetBaseInfo));
		endpoints.MapGet("/about", new Func<Ok<AboutInfoDto>>(GetAboutInfo));
		endpoints.MapGet("/storage", new Func<Ok<StorageSpaceInfoDto>>(GetStorageSpaceInfo));
		endpoints.MapDelete("/storage/log", new Func<Ok>(DeleteLogStorage));
		endpoints.MapDelete("/storage/project", new Func<Ok>(DeleteProjectStorage));
		endpoints.MapDelete("/storage/database", new Func<Ok>(DeleteStorageSpaceInfo));
		return app;
	}

	/// <summary>
	/// 获取基础信息
	/// </summary>
	/// <returns></returns>
	public static Ok<InfoDto> GetBaseInfo(HttpContext context)
	{
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		string value = context.Connection.LocalIpAddress?.MapToIPv4().ToString() ?? "127.0.0.1";
		AppDataRepository appData = ApiService.AppData;
		int? num = ((appData != null) ? new int?(AppDataRepositoryExtensions.GetServerStartOptions(appData).Port) : ((int?)null));
		InfoDto infoDto = new InfoDto
		{
			Client = new ClientInfoDto
			{
				EditorUrl = $"http://{value}:{num ?? 18000}/?vision#/editing/project/0/page",
				VisionUrl = $"http://{value}:{num ?? 18000}/?vision#/running/project/0/page",
				DebugVariableUrl = $"http://{value}:{num ?? 18000}/?vision#/debugging/project/0"
			}
		};
		ProjectService projectService = ApiService.ProjectService;
		infoDto.Project = ((projectService != null) ? projectService.CurrentProject : null) ?? new ProjectInfo();
		infoDto.Storage = new StorageInfoDto
		{
			LogPath = Path.Combine(AppContext.BaseDirectory, "logs"),
			ProjectPath = Path.Combine(AppContext.BaseDirectory, "projects")
		};
		return TypedResults.Ok(infoDto);
	}

	/// <summary>
	/// 获取关于信息
	/// </summary>
	/// <returns></returns>
	public static Ok<AboutInfoDto> GetAboutInfo()
	{
		VersionInfo buildVersionFromJson = VersionHelper.GetBuildVersionFromJson();
		AppOptions value = ApiService.ServiceProvider.GetRequiredService<IOptions<AppOptions>>().Value;
		return TypedResults.Ok(new AboutInfoDto
		{
			HasModel = !string.IsNullOrWhiteSpace(value.ProductName),
			Model = value.ProductName,
			Version = ((buildVersionFromJson != null) ? buildVersionFromJson.ProductVersion : null)
		});
	}

	/// <summary>
	/// 获取存储信息
	/// </summary>
	/// <returns></returns>
	public static Ok<StorageSpaceInfoDto> GetStorageSpaceInfo()
	{
		StorageSpaceInfoDto storageSpaceInfoDto = new StorageSpaceInfoDto();
		string text = Path.Combine(AppContext.BaseDirectory, "logs");
		string text2 = Path.Combine(AppContext.BaseDirectory, "projects");
		if (Directory.Exists(text))
		{
			storageSpaceInfoDto.LogUsedSizeByte = FileUtilHelper.GetDirectorySize(text);
			storageSpaceInfoDto.LogUsedSize = FileUtilHelper.FormatBytes(storageSpaceInfoDto.LogUsedSizeByte);
			storageSpaceInfoDto.LogFreeSizeByte = FileUtilHelper.GetDirectoryFreeSize(text);
			storageSpaceInfoDto.LogFreeSize = FileUtilHelper.FormatBytes(storageSpaceInfoDto.LogFreeSizeByte);
		}
		if (Directory.Exists(text2))
		{
			storageSpaceInfoDto.ProjectUsedSizeByte = FileUtilHelper.GetDirectorySize(text2);
			storageSpaceInfoDto.ProjectUsedSize = FileUtilHelper.FormatBytes(storageSpaceInfoDto.ProjectUsedSizeByte);
			storageSpaceInfoDto.ProjectFreeSizeByte = FileUtilHelper.GetDirectoryFreeSize(text2);
			storageSpaceInfoDto.ProjectFreeSize = FileUtilHelper.FormatBytes(storageSpaceInfoDto.ProjectFreeSizeByte);
		}
		return TypedResults.Ok(storageSpaceInfoDto);
	}

	/// <summary>
	/// 删除存储信息
	/// </summary>
	/// <returns></returns>
	public static Ok DeleteLogStorage()
	{
		string path = Path.Combine(AppContext.BaseDirectory, "logs");
		try
		{
			if (Directory.Exists(path))
			{
				Directory.Delete(path, recursive: true);
			}
		}
		catch
		{
		}
		return TypedResults.Ok();
	}

	/// <summary>
	/// 删除存储信息
	/// </summary>
	/// <returns></returns>
	public static Ok DeleteProjectStorage()
	{
		string path = Path.Combine(AppContext.BaseDirectory, "projects");
		if (Directory.Exists(path))
		{
			string[] files = Directory.GetFiles(path);
			for (int i = 0; i < files.Length; i++)
			{
				File.Delete(files[i]);
			}
		}
		return TypedResults.Ok();
	}

	/// <summary>
	/// 删除存储信息
	/// </summary>
	/// <returns></returns>
	public static Ok DeleteStorageSpaceInfo()
	{
		return TypedResults.Ok();
	}
}
