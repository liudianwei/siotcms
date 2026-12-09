using System;
using System.Data.Common;
using System.Threading.Tasks;
using Ao.Stock.Mirror;
using CMS.DataPersistence;
using CMS.DataPersistence.Data;
using CMS.Project;
using CMS.Project.Abstractions;
using CMS.Project.Annotions;
using CMS.Unit.DataConfig.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.DataConfig;

[ProductMigrator]
internal class DataProjectRuntimeMigrator : IProjectRuntimeMigrator
{
	public async Task UpgradeAsync(CMS.Project.Project project, IServiceProvider serviceProvider)
	{
		await CreateDataDatabaseForMySql56(serviceProvider);
		await serviceProvider.GetRequiredService<IAggregateTableService>().InitMultipleLanguageFieldsAsync();
		await serviceProvider.GetRequiredService<IDataTableRestorer>().RestoreAsync();
	}

	private async Task CreateDataDatabaseForMySql56(IServiceProvider services)
	{
		IDataRuntimeConfig requiredService = services.GetRequiredService<IDataRuntimeConfig>();
		if (KnowsDbCode.IsMysql(requiredService.EngineCode) && requiredService.DatabaseVersion.StartsWith("5"))
		{
			string text = GetProjectId(services) + "_data";
			DbConnection dbConnection = requiredService.GetCurrentProvider().GetDbConnection(string.Empty);
			string sql = "CREATE DATABASE IF NOT EXISTS `" + text + "` DEFAULT CHARACTER SET utf8mb4 DEFAULT COLLATE utf8mb4_general_ci;";
			await dbConnection.ExecuteNonQueryAsync(sql);
		}
	}

	private string GetProjectId(IServiceProvider services)
	{
		return (services.GetRequiredService<IProjectAccessor>().GetProjectAsync().ConfigureAwait(continueOnCapturedContext: false)
			.GetAwaiter()
			.GetResult() ?? throw new ProjectNotFoundException()).Info.Id.ToLower();
	}
}
