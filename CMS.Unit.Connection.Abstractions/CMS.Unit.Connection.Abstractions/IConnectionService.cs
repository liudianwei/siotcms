using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using CMS.Unit.Connection.Models;
using CMS.Unit.Connection.Models.Dtos.OpcUa;
using CMS.Unit.Connection.Models.Enums;

namespace CMS.Unit.Connection.Abstractions;

public interface IConnectionService
{
	Task<ConnectionItem> AddConnectionItemAsync(string name, ConnectionType connectionType, DatabaseType databaseType, AuthenticationType? authenticationType, string? server, int? port, string? database, string? databasePath, string? userName, string? password, string? configParams);

	Task<bool> AnyConnectionItemAsync(Expression<Func<ConnectionItem, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken));

	Task<ConnectionItem?> GetConnectionItemAsync(long connectionItemId);

	Task<IEnumerable<ConnectionItem>> GetConnectionItemsAsync();

	Task UpdateConnectionItemAsync(long connectionItemId, Func<ConnectionItem, Task<bool>> updatePredict);

	Task DeleteConnectionItemAsync(long connectionItemId);

	Task<(bool, string?)> ConnectionTestAsync(DatabaseType databaseType, AuthenticationType? authenticationType, string? server, int? port, string? database, string? databasePath, string? userName, string? password);

	Task<List<string>> GetDatabaseTableNamesAsync(long connectionItemId);

	Task<List<string>> GetDatabaseTableFieldNamesAsync(long connectionItemId, string databaseTableName);

	Task<(List<string>?, List<dynamic>?)> PreviewAsync(string databaseTableName, long connectionItemId, int limited);

	Task<(bool, string?, List<string>?, List<dynamic>?)> PreviewAsync(long connectionItemId, string querSsql, int limited);

	Task<(bool, string?)> CheckSqlAsync(long connectionItemId, string querySql);

	Task<bool> AnyTableItemAsync(Expression<Func<TableItem, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken));

	Task<(bool, string?, TableItem?)> AddTableItemAsync(long connectionItemId, string name, string databaseTableName);

	Task<(bool, string?, TableItem?)> AddTableItemAsync(string name, long connectionItemId, string querySql);

	Task<TableItem?> GetTableItemAsync(long tableItemId);

	Task<(bool, string?, TableItem?)> SaveAndCheckTableItemAsync(long tableItemId);

	Task<List<TableItem>> GetTableItemsAsync(long[] connectionItemIds);

	Task<(bool, string?, TableItem?)> SetTableItemAsync(long tableItemId, TableItemDetail detail);

	Task SetTableItemTriggersAsync(long tableItemId, List<TableItemTrigger> triggers);

	Task<List<TableItemTrigger>> GetTableItemTriggersAsync(long tableItemId);

	Task<List<TableItemTrigger>> GetTableItemTriggersAsync(long[] tableItemIds);

	Task RenameTableItemAsync(long tableItemId, string name);

	Task<TableItem> CreateReplicasAsync(long tableItemId, string name);

	Task<List<TableItem>> ChangeStatusTableItemsAsync(bool isBackground, bool isTest, long[] tableItemIds, StatusType statusType, string? errorMsg = null, DateTime? errorDateTime = null, List<TableItem>? tableItems = null, bool updateUseNewScope = false);

	Task DeleteTableItemAsync(long tableItemId);

	Task DeleteTableItemMappingsAsync(long tableItemId, string[] displayName);

	Task<(long, List<string>?, List<dynamic>?, TableItem)> TableItemPreviewAsync(long tableItemId, int limited);

	Task<(bool, string?)> ActionAsync(long tableItemId, bool isBackground, bool isTest);

	Task<(bool, string?)> ActionAsync(long connectionItemId, long tableItemId, TableItemAction tableItemAction, bool isBackground, bool isTest);

	void BuildDataPipeline(TableItemTrigger trigger, long connectionItemId, long tableItemId, TableItemAction tableItemAction);

	Task<ConnectionItem> GetSlmConnectionItem();

	Task<OpcUaNodeTree> GetOpcUaNodeTreeAsync(long connectionItemId);

	Task UpdateOpcUaNodeTreeAsync(long connectionItemId, IEnumerable<string> checkedIds);
}
