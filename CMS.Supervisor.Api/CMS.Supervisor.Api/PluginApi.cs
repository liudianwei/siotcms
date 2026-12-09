using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using CMS.HotPlug.Core.Enum;
using CMS.HotPlug.Core.Models;
using CMS.HotPlug.Manager;
using CMS.HotPlug.Manager.Models;
using CMS.Supervisor.Api.Models;
using CMS.Supervisor.Utils;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;

namespace CMS.Supervisor.Api;

public static class PluginApi
{
	private static IHotPlugManager? _hotplugManager;

	private static object _pluginLock = new object();

	public static IEndpointRouteBuilder MapPluginApi(this IEndpointRouteBuilder app)
	{
		RouteGroupBuilder endpoints = app.MapGroup("/plugin").WithTags("Plugin").RequireAuthorization();
		endpoints.MapPost("/upload", new Func<IFormFileCollection, Task<Results<Ok<UploadPluginResponse>, BadRequest<ErrorResponse>>>>(UploadPlugin)).DisableAntiforgery();
		endpoints.MapPost("/upload/conflict", new Func<Dictionary<string, int>, Task<Results<Ok, BadRequest<ErrorResponse>>>>(ResolveConflictPlugin));
		endpoints.MapGet("/{pluginId}", new Func<string, Results<PhysicalFileHttpResult, BadRequest<ErrorResponse>>>(ExportPlugin));
		endpoints.MapDelete("/{pluginId}", new Func<string, Results<Ok, BadRequest<ErrorResponse>>>(DeletePlugin));
		endpoints.MapPost("/{pluginId}/enable", new Func<string, Ok>(EnablePlugin));
		endpoints.MapPost("/{pluginId}/disable", new Func<string, Ok>(DisablePlugin));
		endpoints.MapGet("/list", new Func<Ok<PluginInfoDto[]>>(GetPluginList));
		return app;
	}

	private static IHotPlugManager GetHotPlugManager(bool refresh = false)
	{
		if ((_hotplugManager == null) | refresh)
		{
			_hotplugManager = HotPlugManager.Create((Action<HotPlugManagerOptions>)((HotPlugManagerOptions options) =>
			{
				options.AppPath = AppContext.BaseDirectory;
			}));
		}
		return _hotplugManager;
	}

	/// <summary>
	/// 获取插件列表
	/// </summary>
	/// <returns></returns>
	public static Ok<PluginInfoDto[]> GetPluginList()
	{
		return TypedResults.Ok(GetHotPlugManager(refresh: true).GetHotPlugInfos().Select((RegistryHotPlugInfo x) =>
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			return new PluginInfoDto
			{
				Id = (((HotPlugInfo)x).HotPlugId ?? string.Empty),
				Name = (((HotPlugInfo)x).HotPlugName ?? string.Empty),
				Description = ((HotPlugInfo)x).Description,
				Version = ((HotPlugInfo)x).Version,
				Category = ((HotPlugInfo)x).Category,
				Enable = (x.HotPlugStatus == (HotPlugStatus?)((HotPlugStatus)0))
			};
		}).ToArray());
	}

	/// <summary>
	/// 启用插件
	/// </summary>
	/// <param name="pluginId">插件Id</param>
	/// <returns></returns>
	public static Ok EnablePlugin(string pluginId)
	{
		GetHotPlugManager().Switch((IEnumerable<string>)new string[1] { pluginId }, true);
		return TypedResults.Ok();
	}

	/// <summary>
	/// 禁用插件
	/// </summary>
	/// <param name="pluginId">插件Id</param>
	/// <returns></returns>
	public static Ok DisablePlugin(string pluginId)
	{
		GetHotPlugManager().Switch((IEnumerable<string>)new string[1] { pluginId }, false);
		return TypedResults.Ok();
	}

	/// <summary>
	/// 上传插件文件
	/// </summary>
	/// <param name="formFiles"></param>
	/// <returns></returns>
	public static async Task<Results<Ok<UploadPluginResponse>, BadRequest<ErrorResponse>>> UploadPlugin(IFormFileCollection formFiles)
	{
		UploadPluginResponse result = new UploadPluginResponse();
		string tempPath = Path.Combine(AppContext.BaseDirectory, "temps");
		if (!Directory.Exists(tempPath))
		{
			Directory.CreateDirectory(tempPath);
		}
		foreach (IFormFile formFile in formFiles)
		{
			if (Path.GetExtension(formFile.FileName) != ".cmsplugs")
			{
				return TypedResults.BadRequest(new ErrorResponse
				{
					Code = HttpStatusCode.BadRequest,
					Msg = "无效文件：" + formFile.FileName
				});
			}
			string tempFilePath = Path.Combine(tempPath, formFile.FileName);
			if (File.Exists(tempFilePath))
			{
				File.Delete(tempFilePath);
			}
			using (FileStream fileStream = File.OpenWrite(tempFilePath))
			{
				formFile.CopyTo(fileStream);
				fileStream.Close();
			}
			IHotPlugManager hotPlugManager = GetHotPlugManager();
			hotPlugManager.AppointZipManager(tempFilePath);
			HotPlugManager zipManager = hotPlugManager.ZipManager;
			IEnumerable<RegistryHotPlugInfo> enumerable = ((zipManager != null) ? zipManager.GetHotPlugInfos() : null);
			if (hotPlugManager.ZipManager == null || enumerable == null)
			{
				return TypedResults.BadRequest(new ErrorResponse
				{
					Code = HttpStatusCode.BadRequest,
					Msg = "无效插件"
				});
			}
			IEnumerable<RegistryHotPlugInfo> hotPlugInfos = hotPlugManager.GetHotPlugInfos();
			bool flag = false;
			foreach (RegistryHotPlugInfo info in enumerable)
			{
				if (string.IsNullOrWhiteSpace(((HotPlugInfo)info).HotPlugId))
				{
					return TypedResults.BadRequest(new ErrorResponse
					{
						Code = HttpStatusCode.BadRequest,
						Msg = "无效插件"
					});
				}
				object value;
				if (hotPlugInfos == null)
				{
					value = null;
				}
				else
				{
					RegistryHotPlugInfo? val = hotPlugInfos.FirstOrDefault((RegistryHotPlugInfo p) => ((HotPlugInfo)p).HotPlugId == ((HotPlugInfo)info).HotPlugId);
					value = ((val != null) ? ((HotPlugInfo)val).Version : null);
				}
				string version = ((HotPlugInfo)info).Version;
				if (!string.IsNullOrEmpty((string?)value) && !string.IsNullOrEmpty(version))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				result.AllSuccess = false;
				result.ConflictPlugins[formFile.FileName] = formFile.FileName;
				continue;
			}
			await hotPlugManager.ZipManager.InstallHotPlugs(enumerable.Select((RegistryHotPlugInfo x) => ((HotPlugInfo)x).HotPlugId), (Action<Progress>)null, default(CancellationToken));
			File.Delete(tempFilePath);
		}
		return TypedResults.Ok(result);
	}

	/// <summary>
	/// 解决冲突插件文件
	/// </summary>
	/// <param name="conflictItems">Key:插件Id，Value:0 跳过 1 覆盖 2 保留高版本</param>
	/// <returns></returns>
	public static async Task<Results<Ok, BadRequest<ErrorResponse>>> ResolveConflictPlugin(Dictionary<string, int> conflictItems)
	{
		string tempPath = Path.Combine(AppContext.BaseDirectory, "temps");
		foreach (KeyValuePair<string, int> conflictItem in conflictItems)
		{
			string tempFilePath = Path.Combine(tempPath, conflictItem.Key);
			if (!File.Exists(tempFilePath))
			{
				continue;
			}
			bool flag = conflictItem.Value != 0;
			bool flag2 = conflictItem.Value == 2;
			if (flag)
			{
				IHotPlugManager hotPlugManager = GetHotPlugManager();
				hotPlugManager.AppointZipManager(tempFilePath);
				HotPlugManager zipManager = hotPlugManager.ZipManager;
				List<RegistryHotPlugInfo> list = ((zipManager != null) ? zipManager.GetHotPlugInfos().ToList() : null);
				if (hotPlugManager.ZipManager == null || list == null)
				{
					return TypedResults.BadRequest(new ErrorResponse
					{
						Code = HttpStatusCode.BadRequest,
						Msg = "无效插件"
					});
				}
				if (flag2)
				{
					IEnumerable<RegistryHotPlugInfo> hotPlugInfos = hotPlugManager.GetHotPlugInfos();
					foreach (RegistryHotPlugInfo info in list.ToList())
					{
						object obj;
						if (hotPlugInfos == null)
						{
							obj = null;
						}
						else
						{
							RegistryHotPlugInfo? val = hotPlugInfos.FirstOrDefault((RegistryHotPlugInfo p) => ((HotPlugInfo)p).HotPlugId == ((HotPlugInfo)info).HotPlugId);
							obj = ((val != null) ? ((HotPlugInfo)val).Version : null);
						}
						string text = (string)obj;
						string version = ((HotPlugInfo)info).Version;
						if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(version) && VersionHelper.VersionCompare(text, version) < 1)
						{
							list.Remove(info);
						}
					}
				}
				if (list.Count > 0 && !(await hotPlugManager.ZipManager.InstallHotPlugs(list.Select((RegistryHotPlugInfo x) => ((HotPlugInfo)x).HotPlugId), (Action<Progress>)null, default(CancellationToken))).AllSucceed)
				{
					return TypedResults.BadRequest(new ErrorResponse
					{
						Code = HttpStatusCode.BadRequest,
						Msg = "安装失败"
					});
				}
			}
			File.Delete(tempFilePath);
		}
		return TypedResults.Ok();
	}

	/// <summary>
	/// 导出插件
	/// </summary>
	/// <param name="pluginId">导出插件Id</param>
	/// <returns></returns>
	public static Results<PhysicalFileHttpResult, BadRequest<ErrorResponse>> ExportPlugin(string pluginId)
	{
		lock (_pluginLock)
		{
			IHotPlugManager hotPlugManager = GetHotPlugManager();
			string text = Path.Combine(AppContext.BaseDirectory, "temps");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			RegistryHotPlugInfo val = hotPlugManager.GetHotPlugInfos().FirstOrDefault((RegistryHotPlugInfo x) => ((HotPlugInfo)x).HotPlugId == pluginId);
			if (val == null)
			{
				return TypedResults.BadRequest(new ErrorResponse
				{
					Code = HttpStatusCode.BadRequest,
					Msg = "插件不存在"
				});
			}
			ExportResult val2 = hotPlugManager.Export((IEnumerable<string>)new string[1] { ((HotPlugInfo)val).HotPlugId }, text);
			if (val2.AllSucceed && val2.PackageFullName != null)
			{
				string text2 = Path.Combine(text, $"{((HotPlugInfo)val).HotPlugId}_{((HotPlugInfo)val).Version}_{DateTime.Now.ToString("yyyyMMddHHmmss")}.cmsplugs");
				if (File.Exists(text2))
				{
					File.Delete(text2);
				}
				File.Move(val2.PackageFullName, text2);
				return TypedResults.PhysicalFile(text2, "application/octet-stream", Path.GetFileName(text2));
			}
			return TypedResults.BadRequest(new ErrorResponse
			{
				Code = HttpStatusCode.BadRequest,
				Msg = "导出失败"
			});
		}
	}

	/// <summary>
	/// 删除插件
	/// </summary>
	/// <param name="pluginId">删除插件Id</param>
	/// <returns></returns>
	public static Results<Ok, BadRequest<ErrorResponse>> DeletePlugin(string pluginId)
	{
		lock (_pluginLock)
		{
			if (!GetHotPlugManager().UninstallHotPlugs((IEnumerable<string>)new string[1] { pluginId }).AllSucceed)
			{
				return TypedResults.BadRequest(new ErrorResponse
				{
					Code = HttpStatusCode.BadRequest,
					Msg = "删除失败"
				});
			}
		}
		return TypedResults.Ok();
	}
}
