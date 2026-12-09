using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading.Tasks;
using CMS.DataPersistence.Data;
using CMS.Project;
using CMS.Project.Abstractions;
using CMS.Unit.DeviceStats.Abstractions.Services;
using CMS.Unit.DeviceStats.Models.Consts;
using DatabaseSchemaReader.DataSchema;
using FastBIRe;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.DeviceStats;

public class DeviceStatsRuntimeMigrator : IProjectRuntimeMigrator
{
	private readonly ILogger<DeviceStatsRuntimeMigrator> _logger;

	public DeviceStatsRuntimeMigrator(ILogger<DeviceStatsRuntimeMigrator> logger)
	{
		_logger = logger;
	}

	public async Task UpgradeAsync(CMS.Project.Project project, IServiceProvider serviceProvider)
	{
		IDataRuntimeConfig requiredService = serviceProvider.GetRequiredService<IDataRuntimeConfig>();
		SqlType sqlType = requiredService.Get<SqlType>();
		IndexHelper indexHelper = new IndexHelper(sqlType);
		string database = project.Info.Id + "_data";
		using (DbConnection conn = requiredService.GetDbConnection(database))
		{
			try
			{
				conn.Open();
			}
			catch (Exception exception)
			{
				_logger.LogError(exception, "打开数据库连接失败");
				return;
			}
			string table = DataConsts.TableOeeBaseId.ToString();
			string[] fields = new string[3] { "设备名称", "班次日期", "班次" };
			string indexName = "idx_shift_date_device";
			await CreateIndex(indexHelper, conn, indexName, database, table, fields);
			string periodTable = DataConsts.TablePeriodBaseId.ToString();
			string[] fields2 = new string[3] { "设备名称", "设备状态", "开始时间" };
			string indexName2 = "idx_device_state_start";
			await CreateIndex(indexHelper, conn, indexName2, database, periodTable, fields2);
			string[] fields3 = new string[5] { "班次", "班次日期", "设备名称", "设备状态", "累计时长(min)" };
			string indexName3 = "idx_shift2date_device_state_period";
			await CreateIndex(indexHelper, conn, indexName3, database, periodTable, fields3);
			string[] fields4 = new string[1] { "是否当前状态" };
			string indexName4 = "idx_current_status";
			await CreateIndex(indexHelper, conn, indexName4, database, periodTable, fields4);
		}
		IDataService dataService = serviceProvider.GetRequiredService<IDataService>();
		await dataService.AddShutdownReasonFieldsAsync();
		await dataService.UpdateMultiLanguageFieldsAsync();
		await serviceProvider.GetRequiredService<IDeviceStatsMultipleLanguageService>().SyncOriginalsAsync();
	}

	private async Task CreateIndex(IndexHelper indexHelper, DbConnection conn, string indexName, string database, string table, string[] fields)
	{
		try
		{
			IList<string> list = indexHelper.CreateIfNotExists(indexName, database, table, fields);
			foreach (string item in list)
			{
				using DbCommand cmd = conn.CreateCommand();
				cmd.CommandText = item;
				await cmd.ExecuteNonQueryAsync();
			}
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "创建设备运行统计相关表的索引{IndexName}失败", indexName);
		}
	}
}
