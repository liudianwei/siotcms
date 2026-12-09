using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;

namespace CMS.Unit.DataConfig.Abstractions;

public interface IAggregateTableService : IDataTableServiceBase
{
	Task<AggregateTable?> GetAggregateTableAsync(Guid id);

	Task<List<AggregateTable>> GetAggregateTablesAsync(Guid? folderId = null, Guid? relativeTableId = null);

	Task<AggregateTable> AddAggregateTableAsync(Guid folderId, Guid relativeTableId, NodeType relativeType, string name, int sort, Action<AggregateTable>? settings = null);

	Task<bool> SwitchAsync(Guid aggregateTableId);

	Task CleanupAsync(Guid aggregateTableId);

	Task ResetDataAsync(Guid aggregateTableId);

	Task UpdateAggregateTableAsync(AggregateTable aggregateTable);

	Task<AggregateTable> RenameAggregateTableAsync(Guid aggregateTableId, string name);

	Task<AggregateTable> EditAggregateTableAsync(Guid aggregateTableId, string name);

	Task<List<AggregateTableField>> GetAggregateTableFieldsAsync(Guid aggregateTableId, bool queryHeader);

	void ClearAggregateTableFieldsCache();

	Task<List<AggregateTableField>> GetAggregateTableFieldsAsync(string[] aggregateFieldIds);

	Task<AggregateTableField?> GetAggregateTableFieldAsync(string id);

	Task<List<AggregateTableFilter>> GetAggregateTableFilterAsync(Guid aggregateTableId);

	Task<List<AggregateTableTrigger>> GetAggregateTableTriggersAsync(Guid aggregateTableId);

	Task SetAggregateTableTriggersAsync(Guid aggregateTableId, List<AggregateTableTrigger> aggregateTableTriggers);

	Task SetAggregateTableFieldsAsync(Guid aggregateTableId, List<AggregateTableField> aggregateTableFields);

	Task SetAggregateTableFieldsAsync(Guid aggregateTableId, List<AggregateTableField> aggregateTableFields, bool deleteNotExists);

	Task SetAggregateTableFilterAsync(Guid aggregateTableId, List<AggregateTableFilter> aggregateTableFilters);

	Task SetAggregateTableStorageConfigAsync(Guid aggregateTableId, bool enableClear, int retentionValue, TimeUnit retentionUnit, bool backupBeforeClear, string? backupPath);

	Task<List<Guid>> DeleteAggregateTableAsync(Guid aggregateTableId);

	Task<List<Guid>> DeleteAggregateTableAsync(AggregateTable aggregateTable);

	Task<bool> ExistRelativeFieldsAsync(string[] fieldIds);

	Task<AggregateTable> CreateReplicasAsync(Guid aggregateTableId, Guid? folderId = null);

	void FormulaExchange(List<AggregateTableField> aggregateTableFields);

	void DeFormularExchange(List<AggregateTableField> aggregateTableFields, bool removeBrackets);

	Task<int> SyncTableDataAsync(Guid aggregateTableId);

	Task InitAggregateTableDataPipelines();

	Task ReleaseAggregateTableDataPipelines();

	Task InitAggregateTableStruct();

	Task InitMultipleLanguageFieldsAsync();

	Task<List<MigratorFieldInfo>> GetFieldsById(Guid id);
}
