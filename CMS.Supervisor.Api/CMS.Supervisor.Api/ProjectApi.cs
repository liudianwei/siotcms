using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading;
using CMS.Project;
using CMS.Supervisor.Api.Models;
using CMS.Supervisor.Models;
using CMS.Supervisor.Utils;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using MySqlConnector;

namespace CMS.Supervisor.Api;

public static class ProjectApi
{
	private sealed class ProjectUpgradeCacheJsonInfo
	{
		public string InstanceHash { get; set; } = string.Empty;

		public Dictionary<string, string> ProjectFileHashes { get; set; } = new Dictionary<string, string>();
	}

	private static readonly JsonSerializerOptions ProjectUpgradeCacheJsonOptions = new JsonSerializerOptions
	{
		WriteIndented = true
	};

	public static IEndpointRouteBuilder MapProjectApi(this IEndpointRouteBuilder app)
	{
		RouteGroupBuilder endpoints = app.MapGroup("/project").WithTags("Project").RequireAuthorization();
		endpoints.MapPost("/upload", new Func<IFormFileCollection, Results<Ok<UploadProjectResponse>, BadRequest<ErrorResponse>>>(UploadProject)).DisableAntiforgery();
		endpoints.MapPost("/upload/conflict", new Func<Dictionary<string, int>, Results<Ok, BadRequest<ErrorResponse>>>(ResolveConflictProject));
		endpoints.MapGet("/{projectId}", new _003C_003Ef__AnonymousDelegate0<string, int?, Results<PhysicalFileHttpResult, BadRequest>>(ExportProject));
		endpoints.MapDelete("/{projectId}", new _003C_003Ef__AnonymousDelegate1<string, bool?, Ok<string>>(DeleteProject));
		endpoints.MapGet("/list", new Func<Ok<ProjectInfo[]>>(GetProjectList));
		endpoints.MapPut("/current", new Func<string, Ok<bool>>(SetCurrentProject));
		endpoints.MapPost("/{id}/checkpassword", new Func<string, string, Results<BadRequest<string>, Ok<bool>>>(Checkpassword));
		return app;
	}

	/// <summary>
	/// 检测密码
	/// </summary>
	/// <returns></returns>
	public static Results<BadRequest<string>, Ok<bool>> Checkpassword([FromRoute] string id, [FromBody] string password)
	{
		if (!ApiService.ProjectService.Projects.TryGetValue(id, out var value))
		{
			return TypedResults.BadRequest("Project not found");
		}
		string password2 = value.GetPassword();
		if (string.IsNullOrEmpty(password2))
		{
			return TypedResults.Ok(value: true);
		}
		return TypedResults.Ok(ProjectPasswordHelper.Decrypt(password2) == password);
	}

	/// <summary>
	/// 获取工程列表
	/// </summary>
	/// <returns></returns>
	public static Ok<ProjectInfo[]> GetProjectList()
	{
		return TypedResults.Ok(ApiService.ProjectService.ProjectInfos.ToArray());
	}

	/// <summary>
	/// 设置当前工程
	/// </summary>
	/// <param name="projectId">工程Id</param>
	/// <returns></returns>
	public static Ok<bool> SetCurrentProject(string projectId)
	{
		return TypedResults.Ok(ApiService.ProjectService.SetCurrentProject(projectId));
	}

	/// <summary>
	/// 上传工程文件
	/// </summary>
	/// <param name="formFiles"></param>
	/// <returns></returns>
	public static Results<Ok<UploadProjectResponse>, BadRequest<ErrorResponse>> UploadProject(IFormFileCollection formFiles)
	{
		UploadProjectResponse uploadProjectResponse = new UploadProjectResponse();
		string text = Path.Combine(AppContext.BaseDirectory, "temps");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		foreach (IFormFile formFile in formFiles)
		{
			if (Path.GetExtension(formFile.FileName) != ".cmsproj")
			{
				return TypedResults.BadRequest(new ErrorResponse
				{
					Code = HttpStatusCode.BadRequest,
					Msg = "无效文件：" + formFile.FileName
				});
			}
			string text2 = Path.Combine(text, formFile.FileName);
			if (File.Exists(text2))
			{
				File.Delete(text2);
			}
			using (FileStream fileStream = File.OpenWrite(text2))
			{
				formFile.CopyTo(fileStream);
				fileStream.Close();
			}
			ProjectInfo fileInfo = SQLiteProjectReader.ReadInfo(text2);
			if (string.IsNullOrEmpty(fileInfo.Id))
			{
				return TypedResults.BadRequest(new ErrorResponse
				{
					Code = HttpStatusCode.BadRequest,
					Msg = "无效工程文件"
				});
			}
			if (ApiService.ProjectService.ProjectInfos.Any((ProjectInfo x) => x.Id != fileInfo.Id && x.Name == fileInfo.Name))
			{
				return TypedResults.BadRequest(new ErrorResponse
				{
					Code = HttpStatusCode.BadRequest,
					Msg = "工程名已被其他ID工程使用"
				});
			}
			ProjectInfo project = ApiService.ProjectService.GetProject(fileInfo.Id);
			if (project != null)
			{
				if (project.IsCurrent && ApiService.ProcessService.Running)
				{
					return TypedResults.BadRequest(new ErrorResponse
					{
						Code = HttpStatusCode.BadRequest,
						Msg = "服务运行中，请停止后上传工程"
					});
				}
				uploadProjectResponse.AllSuccess = false;
				uploadProjectResponse.ConflictProjects[formFile.FileName] = project.Id;
			}
			else
			{
				ApiService.ProjectService.AddProject(formFile.FileName, fileInfo);
				File.Delete(text2);
			}
		}
		return TypedResults.Ok(uploadProjectResponse);
	}

	/// <summary>
	/// 解决冲突工程文件
	/// </summary>
	/// <param name="conflictItems">Key:工程Id，Value:0 跳过 1 覆盖</param>
	/// <returns></returns>
	public static Results<Ok, BadRequest<ErrorResponse>> ResolveConflictProject(Dictionary<string, int> conflictItems)
	{
		string path = Path.Combine(AppContext.BaseDirectory, "temps");
		foreach (KeyValuePair<string, int> conflictItem in conflictItems)
		{
			string text = Path.Combine(path, conflictItem.Key);
			if (!File.Exists(text))
			{
				continue;
			}
			if (conflictItem.Value == 1)
			{
				ProjectInfo val = SQLiteProjectReader.ReadInfo(text);
				if (string.IsNullOrEmpty(val.Id))
				{
					return TypedResults.BadRequest(new ErrorResponse
					{
						Code = HttpStatusCode.BadRequest,
						Msg = "无效工程文件"
					});
				}
				ApiService.ProjectService.AddProject(val.Name, text);
			}
			File.Delete(text);
		}
		return TypedResults.Ok();
	}

	/// <summary>
	/// 导出工程
	/// </summary>
	/// <param name="projectId">导出工程Id</param>
	/// <param name="mode">导出模式 0:工程文件 1:工程文件和数据备份</param>
	/// <returns></returns>
	public static Results<PhysicalFileHttpResult, BadRequest> ExportProject(string projectId, int? mode = 0)
	{
		ProjectInfo project = ApiService.ProjectService.GetProject(projectId);
		if (project == null)
		{
			return TypedResults.BadRequest();
		}
		return TypedResults.PhysicalFile(project.Path, "application/octet-stream", Path.GetFileName(project.Path));
	}

	public static string DeleteProjectCore(string projectId, bool? deleteData = false)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Expected Obj, but got Unknown
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		if (deleteData == true)
		{
			ServerStartOptions serverStartOptions = AppDataRepositoryExtensions.GetServerStartOptions(ApiService.ServiceProvider.GetRequiredService<AppDataRepository>());
			if (serverStartOptions.DatabaseConfig != null)
			{
				ServerDatabaseType type = serverStartOptions.DatabaseConfig.Type;
				if ((int)type != 0)
				{
					if ((int)type == 1)
					{
						SqlConnection val = new SqlConnection(((DbConnectionStringBuilder)new SqlConnectionStringBuilder
						{
							DataSource = serverStartOptions.DatabaseConfig.Host + ",1433",
							UserID = "sa",
							Password = serverStartOptions.DatabaseConfig.Password,
							InitialCatalog = "master",
							TrustServerCertificate = true
						}).ConnectionString);
						try
						{
							new DatabaseSizeInfo().Items = new List<DatabaseSizeInfoItem>();
							((DbConnection)(object)val).Open();
							string commandText = "SELECT name FROM sys.databases WHERE name LIKE '" + projectId + "%';";
							HashSet<string> hashSet = new HashSet<string>();
							SqlCommand val2 = val.CreateCommand();
							try
							{
								((DbCommand)(object)val2).CommandText = commandText;
								StringBuilder stringBuilder2 = stringBuilder;
								StringBuilder stringBuilder3 = stringBuilder2;
								StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
								handler.AppendLiteral("Executing ");
								handler.AppendFormatted(((DbCommand)(object)val2).CommandText);
								stringBuilder3.AppendLine(ref handler);
								SqlDataReader val3 = val2.ExecuteReader();
								try
								{
									while (((DbDataReader)(object)val3).Read())
									{
										hashSet.Add(((DbDataReader)(object)val3).GetString(0));
									}
								}
								finally
								{
									((IDisposable)val3)?.Dispose();
								}
							}
							finally
							{
								((IDisposable)val2)?.Dispose();
							}
							foreach (string item in hashSet)
							{
								SqlCommand val4 = val.CreateCommand();
								try
								{
									((DbCommand)(object)val4).CommandText = "DROP DATABASE `" + item + "`";
									StringBuilder stringBuilder2 = stringBuilder;
									StringBuilder stringBuilder4 = stringBuilder2;
									StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
									handler.AppendLiteral("Executing ");
									handler.AppendFormatted(((DbCommand)(object)val4).CommandText);
									stringBuilder4.AppendLine(ref handler);
									try
									{
										((DbCommand)(object)val4).ExecuteNonQuery();
									}
									catch (Exception value)
									{
										stringBuilder2 = stringBuilder;
										StringBuilder stringBuilder5 = stringBuilder2;
										handler = new StringBuilder.AppendInterpolatedStringHandler(5, 1, stringBuilder2);
										handler.AppendLiteral("Fail ");
										handler.AppendFormatted(value);
										stringBuilder5.AppendLine(ref handler);
									}
								}
								finally
								{
									((IDisposable)val4)?.Dispose();
								}
							}
						}
						finally
						{
							((IDisposable)val)?.Dispose();
						}
					}
				}
				else
				{
					MySqlConnection val5 = new MySqlConnection(((DbConnectionStringBuilder)new MySqlConnectionStringBuilder
					{
						Server = serverStartOptions.DatabaseConfig.Host,
						Port = (uint)serverStartOptions.DatabaseConfig.Port,
						UserID = serverStartOptions.DatabaseConfig.User,
						Password = serverStartOptions.DatabaseConfig.Password,
						Database = "sys"
					}).ConnectionString);
					try
					{
						((DbConnection)(object)val5).Open();
						string text = "SELECT\tTABLE_SCHEMA FROM information_schema.TABLES WHERE (TABLE_SCHEMA LIKE '" + projectId + "%')";
						StringBuilder stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder6 = stringBuilder2;
						StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
						handler.AppendLiteral("Executing ");
						handler.AppendFormatted(text);
						stringBuilder6.AppendLine(ref handler);
						HashSet<string> hashSet2 = new HashSet<string>();
						MySqlCommand val6 = val5.CreateCommand();
						try
						{
							((DbCommand)(object)val6).CommandText = text;
							MySqlDataReader val7 = val6.ExecuteReader();
							try
							{
								while (((DbDataReader)(object)val7).Read())
								{
									if (!((DbDataReader)(object)val7).IsDBNull(0))
									{
										hashSet2.Add(((DbDataReader)(object)val7).GetString(0));
									}
								}
							}
							finally
							{
								((IDisposable)val7)?.Dispose();
							}
						}
						finally
						{
							((IDisposable)val6)?.Dispose();
						}
						foreach (string item2 in hashSet2)
						{
							MySqlCommand val8 = val5.CreateCommand();
							try
							{
								((DbCommand)(object)val8).CommandText = "DROP DATABASE `" + item2 + "`";
								stringBuilder2 = stringBuilder;
								StringBuilder stringBuilder7 = stringBuilder2;
								handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
								handler.AppendLiteral("Executing ");
								handler.AppendFormatted(((DbCommand)(object)val8).CommandText);
								stringBuilder7.AppendLine(ref handler);
								try
								{
									((DbCommand)(object)val8).ExecuteNonQuery();
								}
								catch (Exception value2)
								{
									stringBuilder2 = stringBuilder;
									StringBuilder stringBuilder8 = stringBuilder2;
									handler = new StringBuilder.AppendInterpolatedStringHandler(5, 1, stringBuilder2);
									handler.AppendLiteral("Fail ");
									handler.AppendFormatted(value2);
									stringBuilder8.AppendLine(ref handler);
								}
							}
							finally
							{
								((IDisposable)val8)?.Dispose();
							}
						}
					}
					finally
					{
						((IDisposable)val5)?.Dispose();
					}
				}
			}
			TryRemoveProjectFromUpgradeCache(projectId, stringBuilder);
		}
		ApiService.ProjectService.DeleteProject(projectId);
		return stringBuilder.ToString();
	}

	/// <summary>
	/// 删除工程
	/// </summary>
	/// <param name="projectId">删除工程Id</param>
	/// <param name="deleteData">同时删除数据</param>
	/// <returns></returns>
	public static Ok<string> DeleteProject(string projectId, bool? deleteData = false)
	{
		return TypedResults.Ok(DeleteProjectCore(projectId, deleteData));
	}

	private static void TryRemoveProjectFromUpgradeCache(string projectId, StringBuilder log)
	{
		string text = Path.Combine(AppContext.BaseDirectory, "host", "data", "projects", "cache.json");
		if (!File.Exists(text))
		{
			return;
		}
		for (int i = 1; i <= 3; i++)
		{
			try
			{
				ProjectUpgradeCacheJsonInfo projectUpgradeCacheJsonInfo = JsonSerializer.Deserialize<ProjectUpgradeCacheJsonInfo>(File.ReadAllText(text));
				if (projectUpgradeCacheJsonInfo?.ProjectFileHashes != null && projectUpgradeCacheJsonInfo.ProjectFileHashes.Count != 0 && projectUpgradeCacheJsonInfo.ProjectFileHashes.Remove(projectId))
				{
					string contents = JsonSerializer.Serialize(projectUpgradeCacheJsonInfo, ProjectUpgradeCacheJsonOptions);
					string text2 = text + ".tmp";
					File.WriteAllText(text2, contents);
					File.Move(text2, text, overwrite: true);
					StringBuilder stringBuilder = log;
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(24, 2, stringBuilder);
					handler.AppendLiteral("Removed project '");
					handler.AppendFormatted(projectId);
					handler.AppendLiteral("' from ");
					handler.AppendFormatted(text);
					stringBuilder2.AppendLine(ref handler);
				}
				break;
			}
			catch (IOException) when (i < 3)
			{
				Thread.Sleep(100);
			}
			catch (Exception ex2)
			{
				StringBuilder stringBuilder = log;
				StringBuilder stringBuilder3 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(40, 2, stringBuilder);
				handler.AppendLiteral("Fail remove project '");
				handler.AppendFormatted(projectId);
				handler.AppendLiteral("' from cache.json: ");
				handler.AppendFormatted(ex2.Message);
				stringBuilder3.AppendLine(ref handler);
				break;
			}
		}
	}
}
