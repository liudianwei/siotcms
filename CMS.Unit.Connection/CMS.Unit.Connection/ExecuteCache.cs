using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading.Tasks;
using CMS.Unit.Connection.Abstractions;
using CMS.Unit.Connection.Models;
using CMS.Unit.Connection.Models.Enums;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Connection;

public class ExecuteCache
{
	public ConnectionItem ConnectionItem { get; }

	public List<TableItem> TableItems { get; }

	public string Sql { get; }

	public ActionType Action { get; }

	public ConnectionService ConnectionService { get; }

	public ILogger Logger { get; }

	public ExecuteCache(ConnectionItem connectionItem, string sql, ActionType action, IConnectionService connectionService, List<TableItem> tableItems, ILogger logger)
	{
		ConnectionItem = connectionItem;
		Sql = sql;
		Action = action;
		ConnectionService = (ConnectionService)connectionService;
		TableItems = tableItems;
		Logger = logger;
	}

	public async Task ExecuteAsync()
	{
		try
		{
			ConnectionService.BuildComplier(ConnectionItem.DatabaseType);
			using DbConnection dbConnection = ConnectionService.BuildDbConnection(ConnectionItem.DatabaseType, ConnectionItem.AuthenticationType, ConnectionItem.Server, ConnectionItem.Port, ConnectionItem.Database, ConnectionItem.DatabasePath, ConnectionItem.UserName, ConnectionItem.Password);
			await dbConnection.OpenAsync().ConfigureAwait(continueOnCapturedContext: false);
			try
			{
				using DbCommand comm = dbConnection.CreateCommand();
				comm.CommandText = Sql;
				await comm.ExecuteNonQueryAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex.ToString());
				await ConnectionService.ChangeStatusTableItemsAsync(isBackground: true, isTest: false, new long[1] { ConnectionItem.Id }, StatusType.Error, ex.Message, DateTime.Now, TableItems, updateUseNewScope: true).ConfigureAwait(continueOnCapturedContext: false);
				await Task.Delay(1000).ConfigureAwait(continueOnCapturedContext: false);
				return;
			}
			await ConnectionService.ChangeStatusTableItemsAsync(isBackground: true, isTest: false, new long[1] { ConnectionItem.Id }, StatusType.Active, null, DateTime.Now, TableItems, updateUseNewScope: true).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex2)
		{
			Logger.LogError(ex2.ToString());
			await ConnectionService.ChangeStatusTableItemsAsync(isBackground: true, isTest: false, new long[1] { ConnectionItem.Id }, StatusType.Error, ex2.Message, DateTime.Now, TableItems, updateUseNewScope: true).ConfigureAwait(continueOnCapturedContext: false);
			throw;
		}
	}
}
