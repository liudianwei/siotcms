using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CMS.Supervisor.Api.Models;
using CMS.Supervisor.Models;
using CMS.Supervisor.ProcessRunners;
using CMS.Supervisor.Services;
using CMS.Supervisor.Utils;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MySqlConnector;
using Npgsql;

namespace CMS.Supervisor.Api;

public static class ProjectDataApi
{
	public enum CleanResultTypes
	{
		Ok,
		Running,
		ProjectNotFound,
		UnknowError
	}

	public class CleanResult
	{
		public CleanResultTypes Type { get; set; }

		public string? Message { get; set; }

		public CleanResult(CleanResultTypes type, string? message)
		{
			Type = type;
			Message = message;
		}
	}

	public enum BackupResultTypes
	{
		Ok,
		NoFile,
		Running,
		ProjectNotFound,
		UnknowError
	}

	public class BackupResult
	{
		public BackupResultTypes Type { get; set; }

		public string? Message { get; set; }

		public int? ExitCode { get; set; }

		public string? FilePath { get; set; }
	}

	public enum RestoreResultTypes
	{
		Ok,
		NoFile,
		Running,
		ProjectNotFound,
		UnknowError
	}

	public class RestoreResult
	{
		public RestoreResultTypes Type { get; set; }

		public string? Message { get; set; }

		public int? ExitCode { get; set; }
	}

	private static readonly string DataMapPath = Path.Combine(AppContext.BaseDirectory, "host", "DataMap.json");

	private static DatabaseSizeInfo? sizeInfo;

	private static readonly HttpClient httpClient = new HttpClient();

	public static IEndpointRouteBuilder MapProjectDataApi(this IEndpointRouteBuilder app)
	{
		RouteGroupBuilder endpoints = app.MapGroup("/project/data").WithTags("Project Data").RequireAuthorization();
		endpoints.MapGet("/list", new Func<Task<Results<ContentHttpResult, BadRequest<ErrorResponse>>>>(GetList));
		endpoints.MapPost("/backup/{id}/{all}", new Func<HttpContext, string, bool, Task<Results<PhysicalFileHttpResult, BadRequest<ErrorResponse>>>>(Backup));
		endpoints.MapPost("/clean/{id}", new Func<HttpContext, string, bool, Task<Results<Ok, BadRequest<ErrorResponse>>>>(Clean));
		endpoints.MapPut("/restore/{id}/{all}", new Func<HttpContext, IFormFileCollection, string, bool, Task<Results<Ok<int?>, BadRequest<ErrorResponse>>>>(Restore)).DisableAntiforgery();
		endpoints.MapGet("/calc/{id}", new Func<string, Task<Results<Ok<long>, BadRequest<ErrorResponse>>>>(Calc));
		endpoints.MapGet("/checkdb/{id}", new Func<string, Results<Ok, BadRequest<ErrorResponse>>>(CheckDbExists));
		endpoints.MapPut("/checkef/{id}", new Func<HttpContext, string, Task<Results<Ok<bool>, Ok<string>, BadRequest<ErrorResponse>>>>(CheckEF));
		endpoints.MapGet("/querysize", new Func<Task<Results<Ok<DatabaseSizeInfo>, BadRequest<ErrorResponse>>>>(QuerySize));
		endpoints.MapGet("/getquerycache", new Func<Ok<DatabaseSizeInfo>>(GetQueryCache));
		return app;
	}

	public static Results<Ok, BadRequest<ErrorResponse>> CheckDbExists(string id)
	{
		try
		{
			if (!IsDataBaseCreated(id))
			{
				return TypedResults.BadRequest(ErrorResponse.BadRequest("当前选中工程的工程数据库不存在，无法进行备份/还原，请先打开该工程"));
			}
			return TypedResults.Ok();
		}
		catch (Exception ex)
		{
			return TypedResults.BadRequest(ErrorResponse.BadRequest(ex.ToString()));
		}
	}

	public static async Task<Results<Ok<bool>, Ok<string>, BadRequest<ErrorResponse>>> CheckEF(HttpContext context, string id)
	{
		IFormFile formFile = context.Request.Form.Files["file"];
		if (formFile == null || formFile.Length == 0L)
		{
			return TypedResults.BadRequest(ErrorResponse.BadRequest("No file input"));
		}
		ProjectInfo project = ApiService.ProjectService.GetProject(id);
		if (project == null)
		{
			return TypedResults.BadRequest(ErrorResponse.BadRequest("Project not found"));
		}
		using Stream s = formFile.OpenReadStream();
		(string, bool) tuple = await CheckEFCore(s, project.Id);
		if (tuple.Item2)
		{
			if (bool.TryParse(tuple.Item1, out var result))
			{
				return TypedResults.Ok(result);
			}
			return TypedResults.Ok(tuple.Item1);
		}
		return TypedResults.BadRequest(ErrorResponse.BadRequest(tuple.Item1));
	}

	public static async Task<(string? content, bool ok)> CheckEFCore(Stream fileStream, string id)
	{
		ProjectInfo project = ApiService.ProjectService.GetProject(id);
		if (project == null)
		{
			return (content: "Project not found", ok: false);
		}
		ServerProcessRunner serverProcessRunner = ApiService.ServiceProvider.GetRequiredService<ServerProcessRunner>();
		bool hasStarted = ((ProcessRunner)serverProcessRunner).Process != null;
		try
		{
			if (!hasStarted)
			{
				serverProcessRunner.SetRunStartInfo(project.Path, false, false);
				((ProcessRunner)serverProcessRunner).Start(false);
			}
			using CancellationTokenSource tokenSource = new CancellationTokenSource(TimeSpan.FromMinutes(1.0));
			while (!tokenSource.IsCancellationRequested)
			{
				if (!(await serverProcessRunner.IsWebReadyAsync(TimeSpan.FromSeconds(30.0))))
				{
					continue;
				}
				try
				{
					string requestUri = $"http://127.0.0.1:{serverProcessRunner.UsedOptions.Port}/api/v1/project/data/checkef/0";
					using MultipartFormDataContent res = new MultipartFormDataContent();
					res.Add(new StreamContent(fileStream), "file", "file");
					using HttpResponseMessage rep = await httpClient.PutAsync(requestUri, res);
					return (content: await rep.Content.ReadAsStringAsync(), ok: true);
				}
				catch (Exception)
				{
					await Task.Delay(500);
				}
				break;
			}
			return (content: "Wait api timeout", ok: false);
		}
		catch (Exception ex2)
		{
			return (content: ex2.Message, ok: false);
		}
		finally
		{
			if (!hasStarted)
			{
				((ProcessRunner)serverProcessRunner).Stop();
			}
		}
	}

	private static string GetCheckDatabaseSql(string database, ServerDatabaseType sqlType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		return (int)sqlType switch
		{
			1 => "SELECT 1 FROM [sys].[databases] WHERE [name] = '" + database + "';", 
			0 => "SELECT 1 FROM INFORMATION_SCHEMA.SCHEMATA WHERE SCHEMA_NAME = '" + database + "';", 
			2 => "SELECT 1 FROM pg_database WHERE datname = '" + database + "';", 
			_ => string.Empty, 
		};
	}

	public static bool IsV213CmsBak(string filePath)
	{
		using ZipArchive zipArchive = ZipFile.OpenRead(filePath);
		ZipArchiveEntry zipArchiveEntry = zipArchive.Entries.FirstOrDefault((ZipArchiveEntry x) => x.Name == "data.design");
		if (zipArchiveEntry == null)
		{
			return false;
		}
		using Stream stream = zipArchiveEntry.Open();
		using StreamReader streamReader = new StreamReader(stream);
		using JsonDocument jsonDocument = JsonDocument.Parse(streamReader.ReadToEnd());
		JsonElement value;
		return (jsonDocument.RootElement.TryGetProperty("BackupVersion", out value) ? value.GetString() : null) == "V1";
	}

	private static bool IsDatabaseCreated(DbConnection connection, string database, ServerDatabaseType sqlType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		string checkDatabaseSql = GetCheckDatabaseSql(database, sqlType);
		using DbCommand dbCommand = connection.CreateCommand();
		dbCommand.CommandText = checkDatabaseSql;
		using DbDataReader dbDataReader = dbCommand.ExecuteReader();
		return dbDataReader.Read();
	}

	public static bool IsDataBaseCreated(string id)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		ServerDatabaseType type;
		using DbConnection dbConnection = CreateDbConnection(out type);
		dbConnection.Open();
		return IsDatabaseCreated(dbConnection, id + "_runtime", type);
	}

	private static DbConnection CreateDbConnection(out ServerDatabaseType type)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected I4, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected I4, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		AppDataRepository requiredService = ApiService.ServiceProvider.GetRequiredService<AppDataRepository>();
		IConfiguration requiredService2 = ApiService.ServiceProvider.GetRequiredService<IConfiguration>();
		ServerStartOptions serverStartOptions = AppDataRepositoryExtensions.GetServerStartOptions(requiredService);
		string connectionString = CheckHelper.GetConnectionString(requiredService2, serverStartOptions.DatabaseConfig);
		type = (ServerDatabaseType)(int)serverStartOptions.DatabaseConfig.Type;
		ServerDatabaseType val = type;
		return (int)val switch
		{
			0 => (DbConnection)new MySqlConnection(connectionString), 
			1 => (DbConnection)new SqlConnection(connectionString), 
			2 => (DbConnection)new NpgsqlConnection(connectionString), 
			_ => throw new NotSupportedException("No support db type"), 
		};
	}

	private static bool GetIfCurrentError(string id, out BadRequest<ErrorResponse>? error)
	{
		ProcessService processService = ApiService.ProcessService;
		if (processService != null && processService.Running)
		{
			error = TypedResults.BadRequest(ErrorResponse.BadRequest("正在运行的工程不允许操作"));
			return true;
		}
		error = null;
		return false;
	}

	private static bool CheckDb()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		ServerDatabaseConfig databaseConfig = AppDataRepositoryExtensions.GetServerStartOptions(ApiService.ServiceProvider.GetRequiredService<AppDataRepository>()).DatabaseConfig;
		if (!CheckHelper.TestDbConnect(ApiService.ServiceProvider.GetRequiredService<IConfiguration>(), new ServerDatabaseConfig
		{
			Type = databaseConfig.Type,
			Host = databaseConfig.Host,
			Port = databaseConfig.Port,
			User = databaseConfig.User,
			Password = databaseConfig.Password
		}, (ILogger)null))
		{
			throw new Exception("连接数据库失败");
		}
		return true;
	}

	public static CleanResult CleanCore(string projectId, bool all, List<string> ids)
	{
		if (GetIfCurrentError(projectId, out BadRequest<ErrorResponse> error))
		{
			return new CleanResult(CleanResultTypes.Running, error?.Value?.Msg);
		}
		ServerProcessRunner requiredService = ApiService.ServiceProvider.GetRequiredService<ServerProcessRunner>();
		try
		{
			if (((ProcessRunner)requiredService).Process != null)
			{
				((ProcessRunner)requiredService).Stop();
				((ProcessRunner)requiredService).Process?.WaitForExit();
			}
			ProjectInfo project = ApiService.ProjectService.GetProject(projectId);
			if (project == null)
			{
				return new CleanResult(CleanResultTypes.ProjectNotFound, "Project not found");
			}
			requiredService.SetCleanStartInfo((IEnumerable<string>)ids, all, Path.Combine(AppContext.BaseDirectory, "projects", project.Name + ".cmsproj"));
			((ProcessRunner)requiredService).Start(true);
			Process process = ((ProcessRunner)requiredService).Process;
			if (process == null || process.ExitCode != 0)
			{
				return new CleanResult(CleanResultTypes.UnknowError, "清除失败");
			}
			return new CleanResult(CleanResultTypes.Ok, null);
		}
		finally
		{
			((ProcessRunner)requiredService).Stop();
		}
	}

	public static async Task<Results<Ok, BadRequest<ErrorResponse>>> Clean(HttpContext context, string id, bool all)
	{
		try
		{
			CheckDb();
			List<string> ids = JsonSerializer.Deserialize<List<string>>(await new StreamReader(context.Request.Body).ReadToEndAsync());
			CleanResult cleanResult = CleanCore(id, all, ids);
			if (cleanResult.Type == CleanResultTypes.Ok)
			{
				return TypedResults.Ok();
			}
			return TypedResults.BadRequest(ErrorResponse.BadRequest(cleanResult.Message));
		}
		catch (Exception ex)
		{
			return TypedResults.BadRequest(ErrorResponse.BadRequest(ex.Message));
		}
	}

	public static async Task<DatabaseSizeInfo?> GetDatabaseSizeInfos(IEnumerable<string> ids)
	{
		AppDataRepository requiredService = ApiService.ServiceProvider.GetRequiredService<AppDataRepository>();
		IConfiguration requiredService2 = ApiService.ServiceProvider.GetRequiredService<IConfiguration>();
		ServerStartOptions serverStartOptions = AppDataRepositoryExtensions.GetServerStartOptions(requiredService);
		if (serverStartOptions.DatabaseConfig.IsEmpty())
		{
			return null;
		}
		bool isLocal = string.Equals("localhost", serverStartOptions.DatabaseConfig.Host, StringComparison.OrdinalIgnoreCase) || (IPAddress.TryParse(serverStartOptions.DatabaseConfig.Host, out IPAddress address) && IPAddress.IsLoopback(address));
		string connectionString = CheckHelper.GetConnectionString(requiredService2, serverStartOptions.DatabaseConfig);
		ServerDatabaseType type = serverStartOptions.DatabaseConfig.Type;
		DatabaseSizeInfo result;
		switch ((int)type)
		{
		case 0:
		{
			MySqlConnection conn2 = new MySqlConnection(connectionString);
			try
			{
				await ((DbConnection)(object)conn2).OpenAsync();
				string text2 = string.Join(" OR ", ids.Select((string x) => "TABLE_SCHEMA LIKE '" + x + "%'"));
				string commandText = "\r\nSELECT\r\n    substr( TABLE_SCHEMA, 1, 32 ),\r\n    SUM( DATA_LENGTH )\r\nFROM\r\n    information_schema.TABLES \r\nWHERE\r\n    LENGTH( TABLE_SCHEMA )> 33 AND\r\n    (" + text2 + ")\r\nGROUP BY\r\n    substr( TABLE_SCHEMA, 1, 32 );";
				DatabaseSizeInfo res = new DatabaseSizeInfo
				{
					Items = new List<DatabaseSizeInfoItem>()
				};
				MySqlCommand comm2 = conn2.CreateCommand();
				try
				{
					((DbCommand)(object)comm2).CommandText = commandText;
					MySqlDataReader val3 = await comm2.ExecuteReaderAsync(default(CancellationToken));
					try
					{
						while (((DbDataReader)(object)val3).Read())
						{
							string projectId = (((DbDataReader)(object)val3).IsDBNull(0) ? string.Empty : ((DbDataReader)(object)val3).GetString(0));
							long size = (((DbDataReader)(object)val3).IsDBNull(1) ? 0 : ((DbDataReader)(object)val3).GetInt64(1));
							res.Items.Add(new DatabaseSizeInfoItem(projectId, size));
						}
					}
					finally
					{
						if (val3 != null)
						{
							await ((DbDataReader)(object)val3).DisposeAsync();
						}
					}
				}
				finally
				{
					if (comm2 != null)
					{
						await ((DbCommand)(object)comm2).DisposeAsync();
					}
				}
				DatabaseSizeInfo databaseSizeInfo2;
				if (!isLocal)
				{
					result = res;
				}
				else
				{
					comm2 = conn2.CreateCommand();
					try
					{
						((DbCommand)(object)comm2).CommandText = "SHOW VARIABLES LIKE 'datadir'";
						MySqlDataReader val4 = await comm2.ExecuteReaderAsync(default(CancellationToken));
						DatabaseSizeInfo databaseSizeInfo;
						try
						{
							if (!((DbDataReader)(object)val4).Read())
							{
								databaseSizeInfo = res;
								goto IL_0627;
							}
							string text3 = (((DbDataReader)(object)val4).IsDBNull(1) ? null : ((DbDataReader)(object)val4).GetString(1));
							if (text3 != null)
							{
								res.Free = FileUtilHelper.GetDirectoryFreeSize(text3);
							}
						}
						finally
						{
							if (val4 != null)
							{
								await ((DbDataReader)(object)val4).DisposeAsync();
							}
						}
						goto end_IL_04a3;
						IL_0627:
						databaseSizeInfo2 = databaseSizeInfo;
						goto IL_06f9;
						end_IL_04a3:;
					}
					finally
					{
						if (comm2 != null)
						{
							await ((DbCommand)(object)comm2).DisposeAsync();
						}
					}
					result = res;
				}
				goto end_IL_0144;
				IL_06f9:
				result = databaseSizeInfo2;
				end_IL_0144:;
			}
			finally
			{
				if (conn2 != null)
				{
					await ((DbConnection)(object)conn2).DisposeAsync();
				}
			}
			return result;
		}
		case 1:
		{
			SqlConnection conn3 = new SqlConnection(connectionString);
			try
			{
				await ((DbConnection)(object)conn3).OpenAsync();
				string text4 = string.Join(" OR ", ids.Select((string x) => " name LIKE '" + x + "%'"));
				string commandText2 = "SELECT name FROM sys.databases WHERE " + text4 + ";";
				DatabaseSizeInfo res = new DatabaseSizeInfo
				{
					Items = new List<DatabaseSizeInfoItem>()
				};
				List<string> names = new List<string>();
				SqlCommand comm3 = conn3.CreateCommand();
				try
				{
					((DbCommand)(object)comm3).CommandText = commandText2;
					SqlDataReader val5 = await comm3.ExecuteReaderAsync();
					try
					{
						while (((DbDataReader)(object)val5).Read())
						{
							names.Add(((DbDataReader)(object)val5).GetString(0));
						}
					}
					finally
					{
						if (val5 != null)
						{
							await ((DbDataReader)(object)val5).DisposeAsync();
						}
					}
				}
				finally
				{
					if (comm3 != null)
					{
						await ((DbCommand)(object)comm3).DisposeAsync();
					}
				}
				Dictionary<string, long> map = new Dictionary<string, long>();
				foreach (string item in names)
				{
					string key2 = item.Substring(0, 32);
					string commandText3 = "SELECT SUM(CAST(Size/128.0*1024*1024 AS BIGINT)) FROM " + item + ".sys.database_files;";
					SqlCommand val6 = conn3.CreateCommand();
					try
					{
						((DbCommand)(object)val6).CommandText = commandText3;
						long num = ((((DbCommand)(object)val6).ExecuteScalar() == DBNull.Value) ? 0 : ((long)Convert.ChangeType(((DbCommand)(object)val6).ExecuteScalar(), typeof(long))));
						if (!map.TryAdd(key2, num))
						{
							map[key2] += num;
						}
					}
					finally
					{
						if (val6 != null)
						{
							await ((DbCommand)(object)val6).DisposeAsync();
						}
					}
				}
				if (!isLocal)
				{
					result = res;
				}
				else
				{
					SqlCommand val7 = conn3.CreateCommand();
					try
					{
						((DbCommand)(object)val7).CommandText = "SELECT top 1 physical_name FROM sys.master_files WHERE DB_NAME(database_id)='master';";
						object obj2 = ((DbCommand)(object)val7).ExecuteScalar();
						string text5 = ((obj2 == DBNull.Value) ? null : obj2?.ToString());
						if (text5 != null)
						{
							res.Free = FileUtilHelper.GetDirectoryFreeSize(text5);
						}
					}
					finally
					{
						if (val7 != null)
						{
							await ((DbCommand)(object)val7).DisposeAsync();
						}
					}
					result = res;
				}
			}
			finally
			{
				if (conn3 != null)
				{
					await ((DbConnection)(object)conn3).DisposeAsync();
				}
			}
			return result;
		}
		case 2:
		{
			NpgsqlConnection conn = new NpgsqlConnection(connectionString);
			try
			{
				await ((DbConnection)(object)conn).OpenAsync();
				DatabaseSizeInfo res = new DatabaseSizeInfo
				{
					Items = new List<DatabaseSizeInfoItem>()
				};
				Dictionary<string, long> map = new Dictionary<string, long>();
				NpgsqlCommand comm = conn.CreateCommand();
				try
				{
					((DbCommand)(object)comm).CommandText = "\r\nSELECT\r\n    substr(pg_database.datname, 1, 32),\r\n    pg_database_size(pg_database.datname)\r\nFROM\r\n    pg_database\r\nWHERE\r\n    length(datname) > 32\r\n";
					NpgsqlDataReader val = comm.ExecuteReader(CommandBehavior.Default);
					try
					{
						while (((DbDataReader)(object)val).Read())
						{
							string key = ((DbDataReader)(object)val).GetString(0);
							long @int = ((DbDataReader)(object)val).GetInt64(1);
							long valueOrDefault = map.GetValueOrDefault(key, 0L);
							valueOrDefault += @int;
							map[key] = valueOrDefault;
						}
					}
					finally
					{
						if (val != null)
						{
							await ((DbDataReader)(object)val).DisposeAsync();
						}
					}
					foreach (string id in ids)
					{
						if (map.TryGetValue(id, out var value))
						{
							res.Items.Add(new DatabaseSizeInfoItem(id, value));
						}
					}
				}
				finally
				{
					if (comm != null)
					{
						await ((DbCommand)(object)comm).DisposeAsync();
					}
				}
				if (!isLocal)
				{
					result = res;
				}
				else
				{
					NpgsqlCommand val2 = conn.CreateCommand();
					try
					{
						((DbCommand)(object)val2).CommandText = "SELECT current_setting('data_directory');";
						object obj = ((DbCommand)(object)val2).ExecuteScalar();
						string text = ((obj == DBNull.Value) ? null : obj?.ToString());
						if (text != null)
						{
							res.Free = FileUtilHelper.GetDirectoryFreeSize(text);
						}
					}
					finally
					{
						if (val2 != null)
						{
							await ((DbCommand)(object)val2).DisposeAsync();
						}
					}
					result = res;
				}
			}
			finally
			{
				if (conn != null)
				{
					await ((DbConnection)(object)conn).DisposeAsync();
				}
			}
			return result;
		}
		default:
			throw new NotSupportedException("No support db type");
		}
	}

	public static Ok<DatabaseSizeInfo> GetQueryCache()
	{
		return TypedResults.Ok(sizeInfo);
	}

	public static async Task<Results<Ok<DatabaseSizeInfo>, BadRequest<ErrorResponse>>> QuerySize()
	{
		try
		{
			sizeInfo = await GetDatabaseSizeInfos(ApiService.ProjectService.Projects.Keys);
			return TypedResults.Ok(sizeInfo);
		}
		catch (Exception ex)
		{
			return TypedResults.BadRequest(ErrorResponse.BadRequest(ex.ToString()));
		}
	}

	public static async Task<Results<Ok<long>, BadRequest<ErrorResponse>>> Calc(string id)
	{
		try
		{
			return TypedResults.Ok((await GetDatabaseSizeInfos(new string[1] { id }))?.Total ?? 0);
		}
		catch (Exception ex)
		{
			return TypedResults.BadRequest(ErrorResponse.BadRequest(ex.ToString()));
		}
	}

	public static BackupResult BackupCore(string projectId, bool all, List<string> ids, bool skipCurrentCheck = false)
	{
		if (!skipCurrentCheck && GetIfCurrentError(projectId, out BadRequest<ErrorResponse> error))
		{
			return new BackupResult
			{
				Type = BackupResultTypes.Running,
				Message = error?.Value?.Msg
			};
		}
		ServerProcessRunner requiredService = ApiService.ServiceProvider.GetRequiredService<ServerProcessRunner>();
		string text = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
		ProjectInfo project = ApiService.ProjectService.GetProject(projectId);
		if (project == null)
		{
			return new BackupResult
			{
				Type = BackupResultTypes.ProjectNotFound,
				Message = "Project not found"
			};
		}
		ProcessStartInfo processStartInfo = requiredService.CreateBackupProcessInfo(text, (IEnumerable<string>)ids, all, Path.Combine(AppContext.BaseDirectory, "projects", project.Name + ".cmsproj"));
		if (requiredService.StartBackupProcessInfo(processStartInfo).ExitCode != 0)
		{
			return new BackupResult
			{
				Type = BackupResultTypes.UnknowError,
				ExitCode = ((ProcessRunner)requiredService).Process?.ExitCode,
				Message = "备份失败"
			};
		}
		return new BackupResult
		{
			Type = BackupResultTypes.Ok,
			FilePath = Directory.EnumerateFiles(text, "*.cmsbak").FirstOrDefault()
		};
	}

	/// <summary>
	/// 备份文件
	/// </summary>
	/// <param name="context"></param>
	/// <param name="id"></param>
	/// <param name="all"></param>
	/// <returns></returns>
	public static async Task<Results<PhysicalFileHttpResult, BadRequest<ErrorResponse>>> Backup(HttpContext context, string id, bool all)
	{
		try
		{
			CheckDb();
			List<string> ids = JsonSerializer.Deserialize<List<string>>(await new StreamReader(context.Request.Body).ReadToEndAsync());
			BackupResult backupResult = BackupCore(id, all, ids);
			if (backupResult.Type == BackupResultTypes.Ok)
			{
				return TypedResults.PhysicalFile(backupResult.FilePath);
			}
			return TypedResults.BadRequest(ErrorResponse.BadRequest(backupResult.Message));
		}
		catch (Exception ex)
		{
			return TypedResults.BadRequest(ErrorResponse.BadRequest(ex.Message));
		}
	}

	public static RestoreResult RestoreCore(string projectId, bool all, RestoreMode restoreMode, List<string> ids, string outputPath)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (GetIfCurrentError(projectId, out BadRequest<ErrorResponse> error))
		{
			return new RestoreResult
			{
				Type = RestoreResultTypes.Running,
				Message = error?.Value?.Msg
			};
		}
		ServerProcessRunner requiredService = ApiService.ServiceProvider.GetRequiredService<ServerProcessRunner>();
		try
		{
			if (((ProcessRunner)requiredService).Process != null)
			{
				((ProcessRunner)requiredService).Stop();
				((ProcessRunner)requiredService).Process?.WaitForExit();
			}
			ProjectInfo project = ApiService.ProjectService.GetProject(projectId);
			if (project == null)
			{
				return new RestoreResult
				{
					Type = RestoreResultTypes.NoFile,
					Message = "Project not found"
				};
			}
			requiredService.SetRestoreStartInfo(outputPath, (IEnumerable<string>)ids, all, restoreMode, Path.Combine(AppContext.BaseDirectory, "projects", project.Name + ".cmsproj"));
			((ProcessRunner)requiredService).Start(true);
			Process process = ((ProcessRunner)requiredService).Process;
			if (process == null || process.ExitCode != 0)
			{
				return new RestoreResult
				{
					Type = RestoreResultTypes.UnknowError,
					ExitCode = ((ProcessRunner)requiredService).Process?.ExitCode,
					Message = "还原失败"
				};
			}
			return new RestoreResult
			{
				Type = RestoreResultTypes.Ok,
				ExitCode = ((ProcessRunner)requiredService).Process?.ExitCode
			};
		}
		finally
		{
			((ProcessRunner)requiredService).Stop();
		}
	}

	public static async Task<Results<Ok<int?>, BadRequest<ErrorResponse>>> Restore(HttpContext context, IFormFileCollection files, string id, bool all)
	{
		IFormFile fi = files["file"];
		if (fi == null || fi.Length == 0L)
		{
			return TypedResults.BadRequest(ErrorResponse.BadRequest("No file input"));
		}
		try
		{
			CheckDb();
			IFormFile formFile = files["config"];
			List<string> configs = new List<string>(0);
			if (formFile != null)
			{
				using Stream s = formFile.OpenReadStream();
				using StreamReader sr = new StreamReader(s);
				configs = JsonSerializer.Deserialize<List<string>>(await sr.ReadToEndAsync());
			}
			string outputPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".cmsbak");
			using (FileStream fs = File.Open(outputPath, FileMode.Create))
			{
				await fi.CopyToAsync(fs);
			}
			if (!IsV213CmsBak(outputPath))
			{
				return TypedResults.BadRequest(ErrorResponse.BadRequest("当前备份数据只能在2.12或更早之前的版本进行还原，请使用新的备份数据"));
			}
			_ = context.Request.Query["restoreMode"];
			RestoreMode restoreMode = (RestoreMode)1;
			if (Enum.TryParse<RestoreMode>((string?)context.Request.Query["restoreMode"], true, out RestoreMode result))
			{
				restoreMode = result;
			}
			return TypedResults.Ok(RestoreCore(id, all, restoreMode, configs, outputPath).ExitCode);
		}
		catch (Exception ex)
		{
			return TypedResults.BadRequest(ErrorResponse.BadRequest(ex.Message));
		}
	}

	public static async Task<string> GetListCore()
	{
		if (File.Exists(DataMapPath))
		{
			return File.ReadAllText(DataMapPath);
		}
		ServerProcessRunner serverProcessRunner = ApiService.ServiceProvider.GetRequiredService<ServerProcessRunner>();
		bool hasStarted = ((ProcessRunner)serverProcessRunner).Process != null;
		try
		{
			if (!hasStarted)
			{
				serverProcessRunner.SetRunStartInfo(true, false);
				((ProcessRunner)serverProcessRunner).Start(false);
			}
			using CancellationTokenSource tokenSource = new CancellationTokenSource(TimeSpan.FromMinutes(1.0));
			while (!tokenSource.IsCancellationRequested)
			{
				if (await serverProcessRunner.IsWebReadyAsync(TimeSpan.FromSeconds(30.0)))
				{
					try
					{
						string requestUri = $"http://127.0.0.1:{serverProcessRunner.UsedOptions.Port}/api/v1/project/data/list";
						return await httpClient.GetStringAsync(requestUri);
					}
					catch (Exception)
					{
						await Task.Delay(500);
					}
					break;
				}
			}
			throw new Exception("Wait api timeout");
		}
		finally
		{
			if (!hasStarted)
			{
				((ProcessRunner)serverProcessRunner).Stop();
			}
		}
	}

	/// <summary>
	/// 获取数据包裹列表
	/// </summary>
	/// <returns></returns>
	public static async Task<Results<ContentHttpResult, BadRequest<ErrorResponse>>> GetList()
	{
		try
		{
			return TypedResults.Content(await GetListCore(), "application/json");
		}
		catch (Exception ex)
		{
			return TypedResults.BadRequest(ErrorResponse.BadRequest(ex.Message));
		}
	}
}
