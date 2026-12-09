using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Data.Stressing;
using CMS.DataPersistence.Data;
using CMS.Explorer.Plugin.Project.Models;
using CMS.Explorer.Plugin.Project.Repositories;
using CMS.Project;
using CMS.Project.Abstractions;
using DatabaseSchemaReader.DataSchema;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using MySqlConnector;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Npgsql;

namespace CMS.Plugin.Project.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/project/data")]
public class BackupRestoreController : ControllerBase
{
	private readonly IServiceProvider serviceProvider;

	private readonly IProjectStorage projectStorage;

	private readonly DataStoreManager dataStoreManager;

	private readonly IProjectInfoRepository projectInfoRepository;

	private readonly IDataRuntimeConfig dataRuntimeConfig;

	private readonly IProjectContext projectContext;

	public BackupRestoreController(IServiceProvider serviceProvider, IProjectStorage projectStorage, DataStoreManager dataStoreManager, IProjectInfoRepository projectInfoRepository, IDataRuntimeConfig dataRuntimeConfig, IProjectContext projectContext)
	{
		this.serviceProvider = serviceProvider;
		this.projectStorage = projectStorage;
		this.dataStoreManager = dataStoreManager;
		this.projectInfoRepository = projectInfoRepository;
		this.dataRuntimeConfig = dataRuntimeConfig;
		this.projectContext = projectContext;
	}

	[HttpGet("checkdb/{id}")]
	public async Task<IActionResult> CheckDb([FromRoute] string id)
	{
		CMS.Explorer.Plugin.Project.Models.ProjectInfo info = projectInfoRepository.Find(long.Parse(id));
		if (info == null)
		{
			return BadRequest("工程未找到");
		}
		if (await projectStorage.GetProjectAsync(info.Identifier) == null)
		{
			return BadRequest("工程未找到");
		}
		if (!IsDataBaseCreated(info.Identifier))
		{
			return BadRequest("当前选中工程的工程数据库不存在，无法进行备份/还原，请先打开该工程");
		}
		return Ok();
	}

	[HttpPost("backup/{id}/{all}")]
	public async Task<IActionResult> Backup([FromBody] List<string> ids, [FromRoute] string id, [FromRoute] bool all)
	{
		CMS.Explorer.Plugin.Project.Models.ProjectInfo projectInfo = projectInfoRepository.Find(long.Parse(id));
		if (projectInfo == null)
		{
			return BadRequest("工程未找到");
		}
		CMS.Project.Project project = await projectStorage.GetProjectAsync(projectInfo.Identifier);
		if (project == null)
		{
			return BadRequest("工程未找到");
		}
		projectContext.Project = project;
		if (all)
		{
			IEnumerable<IBackupPackageFactory> services = serviceProvider.GetServices<IBackupPackageFactory>();
			ids = new List<string>(services.Select((IBackupPackageFactory x) => x.Id));
		}
		string outputPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
		return PhysicalFile(await serviceProvider.GetRequiredService<BackupRestoreHelper>().PackAsync(outputPath, ids, project, serviceProvider, PackMode.Zip, hasProjectFile: false, all), "application/zip");
	}

	[HttpPost("clear/{id}")]
	[HttpPost("clean/{id}")]
	public async Task<IActionResult> Clear([FromBody] List<string> ids, [FromRoute] string id, [FromQuery] bool all = false)
	{
		CMS.Explorer.Plugin.Project.Models.ProjectInfo projectInfo = projectInfoRepository.Find(long.Parse(id));
		if (projectInfo == null)
		{
			return BadRequest("工程未找到");
		}
		CMS.Project.Project project = await projectStorage.GetProjectAsync(projectInfo.Identifier);
		if (project == null)
		{
			return BadRequest("工程未找到");
		}
		projectContext.Project = project;
		await serviceProvider.GetRequiredService<BackupRestoreHelper>().ClearAsync(ids, project, serviceProvider, all);
		return Ok();
	}

	private bool IsDataBaseCreated(string id)
	{
		string str = dataRuntimeConfig.CreateConnectionString(null);
		SqlType sqlType = dataRuntimeConfig.CurrentIntangible.Get<SqlType, bool>(input: false);
		using DbConnection dbConnection = CreateDbConnection(str, sqlType);
		dbConnection.Open();
		return IsDatabaseCreated(dbConnection, id + "_runtime", sqlType);
	}

	private DbConnection CreateDbConnection(string str, SqlType sqlType)
	{
		switch (sqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return new SqlConnection(str);
		case SqlType.MySql:
			return new MySqlConnection(str);
		case SqlType.PostgreSql:
			return new NpgsqlConnection(str);
		default:
			throw new NotSupportedException(sqlType.ToString());
		}
	}

	private bool IsDatabaseCreated(DbConnection connection, string database, SqlType sqlType)
	{
		string checkDatabaseSql = GetCheckDatabaseSql(database, sqlType);
		using DbCommand dbCommand = connection.CreateCommand();
		dbCommand.CommandText = checkDatabaseSql;
		using DbDataReader dbDataReader = dbCommand.ExecuteReader();
		return dbDataReader.Read();
	}

	private string GetCheckDatabaseSql(string database, SqlType sqlType)
	{
		switch (sqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return "SELECT 1 FROM [sys].[databases] WHERE [name] = '" + database + "';";
		case SqlType.MySql:
			return "SELECT 1 FROM INFORMATION_SCHEMA.SCHEMATA WHERE SCHEMA_NAME = '" + database + "';";
		case SqlType.PostgreSql:
			return "SELECT 1 FROM pg_database WHERE datname = '" + database + "';";
		default:
			return string.Empty;
		}
	}

	[Consumes("multipart/form-data", new string[] { })]
	[HttpPut("checkef/{id}")]
	public async Task<IActionResult> CheckEF([FromRoute] string id)
	{
		await Request.ReadFormAsync();
		IFormFile f = Request.Form.Files.FirstOrDefault();
		CMS.Explorer.Plugin.Project.Models.ProjectInfo projectInfo;
		if (!(id == "0"))
		{
			projectInfo = ((!long.TryParse(id, out var result)) ? (from x in projectInfoRepository.AsQueryable()
				where x.Identifier == id
				select x).FirstOrDefault() : projectInfoRepository.Find(result));
		}
		else
		{
			CMS.Project.Project current = HttpContext.RequestServices.GetRequiredService<IProjectRunner>().Current;
			if (current == null)
			{
				return NotFound(new
				{
					Code = 404,
					Msg = "工程不存在"
				});
			}
			projectInfo = new CMS.Explorer.Plugin.Project.Models.ProjectInfo
			{
				Id = 0L,
				Name = current.Name,
				Path = current.FilePath,
				Identifier = current.Info.Id
			};
		}
		if (projectInfo == null)
		{
			return BadRequest("工程未找到");
		}
		CMS.Project.Project project = await projectStorage.GetProjectAsync(projectInfo.Identifier);
		if (project == null)
		{
			return BadRequest("工程未找到");
		}
		IEnumerable<IEFDataProvider> services = HttpContext.RequestServices.GetServices<IEFDataProvider>();
		using Stream stream = f.OpenReadStream();
		using ZipArchive zipArchive = new ZipArchive(stream, ZipArchiveMode.Read);
		ZipArchiveEntry zipArchiveEntry = zipArchive.Entries.FirstOrDefault((ZipArchiveEntry x) => x.Name.EndsWith("data.design"));
		if (zipArchiveEntry == null)
		{
			return BadRequest("data.design未找到");
		}
		using Stream stream2 = zipArchiveEntry.Open();
		using StreamReader streamReader = new StreamReader(stream2);
		DataBackupModel dataBackupModel = System.Text.Json.JsonSerializer.Deserialize<DataBackupModel>(streamReader.ReadToEnd());
		if (dataBackupModel?.MigrationInfos == null || dataBackupModel.MigrationInfos.Count == 0)
		{
			return Ok(true);
		}
		foreach (MigrationInfo item in dataBackupModel.MigrationInfos)
		{
			IEFDataProvider iEFDataProvider = services.FirstOrDefault((IEFDataProvider x) => x.ProviderName == item.ProviderName);
			if (iEFDataProvider != null)
			{
				IList<EFMigrationItem> migrationItems = iEFDataProvider.GetMigrationItems(project.Info);
				if (migrationItems == null)
				{
					return Ok(false);
				}
				if (!CheckMigrationsEquals(migrationItems, item.Items))
				{
					return Ok(false);
				}
				continue;
			}
			return Ok(false);
		}
		return Ok(true);
	}

	private static bool CheckMigrationsEquals(IList<EFMigrationItem> a, IList<EFMigrationItem> b)
	{
		if (a.Count != b.Count)
		{
			return false;
		}
		foreach (EFMigrationItem item in a)
		{
			if (b.FirstOrDefault((EFMigrationItem x) => x.MigrationId.Equals(item.MigrationId)) == null)
			{
				return false;
			}
		}
		return true;
	}

	[Consumes("multipart/form-data", new string[] { })]
	[HttpPut("restore/{id}/{all}")]
	public async Task<IActionResult> Restore([FromRoute] string id, [FromRoute] bool all, [FromQuery] bool overrideProjectInfo = false, [FromQuery] RestoreMode restoreMode = RestoreMode.TryInsert)
	{
		List<string> ids = new List<string>();
		IFormFile file = Request.Form.Files.GetFile("config");
		IFormFile f = Request.Form.Files.GetFile("file");
		if (file != null)
		{
			using Stream fs = file.OpenReadStream();
			ids = await System.Text.Json.JsonSerializer.DeserializeAsync<List<string>>(fs);
		}
		CMS.Explorer.Plugin.Project.Models.ProjectInfo projectInfo = ((!long.TryParse(id, out var result)) ? (from x in projectInfoRepository.AsQueryable()
			where x.Identifier == id
			select x).FirstOrDefault() : projectInfoRepository.Find(result));
		if (projectInfo == null)
		{
			return BadRequest("工程未找到");
		}
		CMS.Project.Project proj = await projectStorage.GetProjectAsync(projectInfo.Identifier);
		if (proj == null)
		{
			return BadRequest("工程未找到");
		}
		string text = Path.Combine(AppContext.BaseDirectory, "temp", Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(text);
		string pkgFileName = Path.Combine(text, f.FileName);
		using (FileStream fs2 = System.IO.File.Create(pkgFileName))
		{
			await f.CopyToAsync(fs2);
		}
		try
		{
			return Content(JsonConvert.SerializeObject(await serviceProvider.GetRequiredService<BackupRestoreHelper>().UnpackAsync(pkgFileName, overrideProjectInfo, proj, serviceProvider, UnPackInput.Zip, restoreMode, (string s) => all || ids.Contains(s)), new JsonSerializerSettings
			{
				ContractResolver = new CamelCasePropertyNamesContractResolver()
			}), "application/json");
		}
		catch (InvalidDataException ex)
		{
			return BadRequest("无效还原文件: " + ex.Message);
		}
		catch (Exception ex2)
		{
			return BadRequest(ex2.Message);
		}
	}

	[HttpGet("list")]
	public IActionResult Get()
	{
		return Ok(dataStoreManager);
	}
}
