using System;
using System.Collections.Generic;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Data.Stressing;
using CMS.DataPersistence.Data;
using CMS.Explorer.Plugin.Project.Models;
using CMS.Explorer.Plugin.Project.Repositories;
using CMS.Plugin.Project.Services;
using CMS.Project;
using CMS.Project.Abstractions;
using CMS.Unit.Trend.Models;
using CMS.Unit.Trend.Repository.Abstractions;
using DatabaseSchemaReader;
using DatabaseSchemaReader.DataSchema;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SYC.Plugin;
using Structing.Core;
using Structing.Web;

namespace CMS.Explorer.Plugin.Project;

/// <summary>
/// 工程插件
/// </summary>
[EnableApplicationPart]
public class ProjectPlugin : PluginEntry
{
	private static readonly string DataMapPath = Path.Combine(AppContext.BaseDirectory, "DataMap.json");

	/// <summary>
	/// 注册
	/// </summary>
	/// <param name="context"></param>
	public override void Register(IRegisteContext context)
	{
		IServiceCollection services = context.Services;
		services.AddDbContext<ProjectDbContext>((DbContextOptionsBuilder optionsBuilder) =>
		{
			optionsBuilder.UseSqlite("Data Source=" + Path.Combine(AppContext.BaseDirectory, "data", "project.db"));
		});
		services.AddScoped<IProjectNodeRepository, ProjectNodeRepository>();
		services.AddScoped<IProjectInfoRepository, ProjectInfoRepository>();
		services.AddScoped<IProjectManagerService, ProjectManagerService>();
		services.AddSingleton<IEnvirommentService, EnvirommentService>();
		context.Services.AddScoped((Func<IServiceProvider, IBackupPackageFactory>)((IServiceProvider p) => new AnyTablePackageFactory("alarm", "报警管理", DataTypes.Basic, new List<TableIdentity>
		{
			new TableIdentity("_data", "a9b66e92-6f83-44e3-ba02-ccbdb0f149c1"),
			new TableIdentity("_data", "e342f0fa-977d-459a-97b2-f4fc4b36c7e4")
		}, p)));
		context.Services.AddSingleton(new DataDatabaseTableExcluder { "a9b66e92-6f83-44e3-ba02-ccbdb0f149c1", "e342f0fa-977d-459a-97b2-f4fc4b36c7e4" });
		context.Services.AddScoped((Func<IServiceProvider, IBackupPackageFactory>)((IServiceProvider p) => new AnyTablePackageFactory("data", "数据管理", DataTypes.Basic, (ProjectIdentity projctIdentity) =>
		{
			DataDatabaseTableExcluder dataDatabaseTableExcluder = p.GetRequiredService<DataDatabaseTableExcluder>();
			List<string> fillingAggrage = BackupRestoreHelper.GetFillingAggrage(projctIdentity.ProjectPath);
			fillingAggrage.RemoveAll((string x) => dataDatabaseTableExcluder.Contains(x));
			return fillingAggrage.Select((string x) => new TableIdentity("_data", x.ToString().ToLower())).ToList();
		}, p)));
		context.Services.AddScoped((Func<IServiceProvider, IBackupPackageFactory>)((IServiceProvider p) => new AnyTablePackageFactory("formula", "配方管理", DataTypes.Runtime, new List<TableIdentity>
		{
			new TableIdentity("_runtime", "formula"),
			new TableIdentity("_runtime", "formula_apply_record")
		}, p)));
		context.Services.AddScoped((Func<IServiceProvider, IBackupPackageFactory>)((IServiceProvider p) => new AnyTablePackageFactory("curve_config", "趋势曲线配置", DataTypes.Runtime, new List<TableIdentity>
		{
			new TableIdentity("_runtime", "curve"),
			new TableIdentity("_runtime", "curve_business_label"),
			new TableIdentity("_runtime", "curve_group_trigger"),
			new TableIdentity("_runtime", "curve_group"),
			new TableIdentity("_runtime", "curve_analysis")
		}, p)));
		context.Services.AddScoped((Func<IServiceProvider, IBackupPackageFactory>)((IServiceProvider p) => new AnyTablePackageFactory("curve_record", "趋势曲线业务数据", DataTypes.Runtime, (ProjectIdentity projctIdentity) =>
		{
			List<int> source = (from x in p.GetRequiredService<ICurveBusinessLabelRepository>().AsQueryable()
				select x.CurveGroupId).Distinct().ToList();
			IDataRuntimeConfig requiredService = p.GetRequiredService<IDataRuntimeConfig>();
			string dbName = projctIdentity.ProjectId + "_data";
			using DbConnection dbConnection = requiredService.GetDbConnection(dbName);
			DatabaseReader databaseReader = new DatabaseReader(dbConnection)
			{
				Owner = dbConnection.Database
			};
			Dictionary<string, string> existingTables = databaseReader.AllTables().ToDictionary((DatabaseTable x) => x.Name, (DatabaseTable x) => x.Name, StringComparer.OrdinalIgnoreCase);
			return (from x in source.Select((int x) => $"{"Trend_BusinessLabel_Data"}{x}").Where(existingTables.ContainsKey)
				select new TableIdentity("_data", existingTables[x])).ToList();
		}, p)));
		context.Services.AddScoped((Func<IServiceProvider, IBackupPackageFactory>)((IServiceProvider p) => new AnyTablePackageFactory("var", "变量管理", DataTypes.Runtime, new List<TableIdentity>
		{
			new TableIdentity("_runtime", "var_data")
		}, p)));
		context.Services.AddScoped((Func<IServiceProvider, IBackupPackageFactory>)((IServiceProvider p) => new AnyTablePackageFactory("user_config", "用户配置", DataTypes.Runtime, new List<TableIdentity>
		{
			new TableIdentity("_runtime", "users"),
			new TableIdentity("_runtime", "user_claims"),
			new TableIdentity("_runtime", "user_logins"),
			new TableIdentity("_runtime", "user_roles"),
			new TableIdentity("_runtime", "user_tokens"),
			new TableIdentity("_runtime", "password_history")
		}, p)
		{
			AdditionDatas = new Dictionary<string, List<List<object>>> { ["users"] = new List<List<object>>
			{
				new List<object>
				{
					"8ae57100-794d-4192-8b8e-5250ce12ebfe", "Tourist", "Tourist", "00000000-0000-0000-0000-000000000000", "2", "2024-04-02 16:11:49.183188", "Tourist", "", "", "0",
					"", "", "baee9e4e-b621-466f-ae57-33b3a4ac58f0", "", "0", "0", null, "0", "0"
				},
				new List<object>
				{
					"9ef184c5-81a4-482a-9dfe-d7c1f39c3da6", "SuperAdmin", "SuperAdmin", "00000000-0000-0000-0000-000000000000", "1", "2024-04-02 16:11:49.183188", "SUPERADMIN", "", "", "0",
					"AQAAAAEAACcQAAAAEFD3+AUTw6snKBwrXRJiBoydS99TIUhsjiNuVMbiSvXQWtBzb++i6biLYCAAw2ltmQ==", "CYPGHH4DVUL3KT7WQB6E5XIYRGRPJ7WH", "eec91c85-f0b0-434b-a546-783e5fc9f76f", "", "0", "0", null, "1", "0"
				}
			} },
			AdditionDataColumns = new Dictionary<string, List<string>> { ["users"] = new List<string>
			{
				"id", "user_name", "name", "organization_id", "sort", "update_time", "normalized_user_name", "email", "normalized_email", "email_confirmed",
				"password_hash", "security_stamp", "concurrency_stamp", "phone_number", "phone_number_confirmed", "two_factor_enabled", "lockout_end", "lockout_enabled", "access_failed_count"
			} }
		}));
		context.Services.AddScoped((Func<IServiceProvider, IBackupPackageFactory>)((IServiceProvider p) => new AnyTablePackageFactory("role_config", "角色配置", DataTypes.Runtime, new List<TableIdentity>
		{
			new TableIdentity("_runtime", "role_claims"),
			new TableIdentity("_runtime", "roles"),
			new TableIdentity("_runtime", "organization")
		}, p)
		{
			AdditionDatas = new Dictionary<string, List<List<object>>> { ["roles"] = new List<List<object>>
			{
				new List<object>
				{
					"1A52780A-C7AC-436C-8EDE-AEC80F8E6631",
					"Tourist",
					string.Empty,
					1,
					"1970-1-1 00:00:00",
					"TOURIST",
					"36fc8387-ceb3-4236-8aa0-294b1ca9cba1"
				}
			} },
			AdditionDataColumns = new Dictionary<string, List<string>> { ["roles"] = new List<string> { "id", "name", "remark", "sort", "update_time", "normalized_name", "concurrency_stamp" } }
		}));
		context.Services.AddScoped((Func<IServiceProvider, IBackupPackageFactory>)((IServiceProvider p) => new AnyTablePackageFactory("device_log", "设备日志", DataTypes.Runtime, new List<TableIdentity>
		{
			new TableIdentity("_runtime", "device_log")
		}, p)));
		context.Services.AddScoped((Func<IServiceProvider, IBackupPackageFactory>)((IServiceProvider p) => new AnyTablePackageFactory("login_log", "登录日志", DataTypes.Runtime, new List<TableIdentity>
		{
			new TableIdentity("_runtime", "login_log")
		}, p)));
		context.Services.AddScoped((Func<IServiceProvider, IBackupPackageFactory>)((IServiceProvider p) => new AnyTablePackageFactory("module_log", "模块日志", DataTypes.Runtime, new List<TableIdentity>
		{
			new TableIdentity("_runtime", "module_log")
		}, p)));
		context.Services.AddScoped((Func<IServiceProvider, IBackupPackageFactory>)((IServiceProvider p) => new InfluxPackageFactory("history", "历史库", DataTypes.Basic, p.GetRequiredService<IServiceScopeFactory>())));
		context.Services.AddScoped((Func<IServiceProvider, IEFDataProvider>)((IServiceProvider p) =>
		{
			IDataRuntimeConfig requiredService = p.GetRequiredService<IDataRuntimeConfig>();
			return new DefaultEFDataProvider("cms.runtime.efprovider", "_runtime", "__EFMigrationsHistory", requiredService);
		}));
		context.Services.AddSingleton(new DataStoreManager
		{
			new DataStoreGroup("history", "历史库", DataTypes.Basic),
			new DataStoreGroup("data", "数据管理", DataTypes.Basic),
			new DataStoreGroup("alarm", "报警管理", DataTypes.Basic),
			new DataStoreGroup("var", "变量管理", DataTypes.Basic),
			new DataStoreGroup("curve_root", "趋势曲线", DataTypes.Runtime).AddStore(new DataStore("curve_config", "趋势曲线配置")).AddStore(new DataStore("curve_record", "趋势曲线业务数据")),
			new DataStoreGroup("user_root", "权限管理", DataTypes.Runtime).AddStore(new DataStore("user_config", "用户配置")).AddStore(new DataStore("role_config", "角色配置")),
			new DataStoreGroup("device_root", "日志管理", DataTypes.Runtime).AddStore(new DataStore("device_log", "设备日志")).AddStore(new DataStore("login_log", "登录日志")).AddStore(new DataStore("module_log", "模块日志")),
			new DataStoreGroup("formula", "配方管理", DataTypes.Runtime)
		});
		context.Services.AddScoped<BackupRestoreHelper>();
		base.Register(context);
	}

	/// <summary>
	/// 完成创建
	/// </summary>
	/// <param name="context"></param>
	/// <returns></returns>
	public override async Task ReadyAsync(IReadyContext context)
	{
		string path = Path.Combine(AppContext.BaseDirectory, "data");
		if (!Directory.Exists(path))
		{
			Directory.CreateDirectory(path);
		}
		using (IServiceScope scope = context.CreateScope())
		{
			scope.ServiceProvider.GetRequiredService<ProjectDbContext>().Database.EnsureCreated();
			IProjectInfoRepository requiredService = scope.ServiceProvider.GetRequiredService<IProjectInfoRepository>();
			IProjectFile projectFile = scope.ServiceProvider.GetRequiredService<IProjectFile>();
			IProjectStorage projectStorage = scope.ServiceProvider.GetRequiredService<IProjectStorage>();
			IEnumerable<CMS.Explorer.Plugin.Project.Models.ProjectInfo> all = requiredService.GetAll();
			foreach (CMS.Explorer.Plugin.Project.Models.ProjectInfo item in all)
			{
				try
				{
					if (File.Exists(item.Path))
					{
						CMS.Project.Project project = await projectFile.GetProjectAsync(item.Path);
						if (project != null)
						{
							await projectStorage.SaveProjectAsync(project.Info.Id, project);
						}
					}
				}
				catch
				{
				}
			}
		}
		await base.ReadyAsync(context);
	}

	public override Task AfterReadyAsync(IReadyContext context)
	{
		string contents = JsonSerializer.Serialize(context.GetRequiredService<DataStoreManager>(), new JsonSerializerOptions
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase
		});
		File.WriteAllText(DataMapPath, contents);
		return base.AfterReadyAsync(context);
	}
}
