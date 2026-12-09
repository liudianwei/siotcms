using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.DataConfig.Models;

namespace CMS.Unit.DataConfig.Abstractions;

public interface IFilingTableService : IDataTableServiceBase
{
	Task<FilingTable?> GetFilingTableAsync(Guid id);

	Task<IEnumerable<FilingTable>> GetFilingTablesAsync();

	Task<List<FilingTable>> GetFilingTablesAsync(Guid folderId);

	Task<FilingTable> AddFilingTableAsync(Guid folderId, string name, int sort, Action<FilingTable>? settings = null);

	Task<bool> SwitchAsync(Guid filingTableId);

	Task CleanupAsync(Guid filingTableId);

	Task<FilingTable> RenameFilingTableAsync(Guid filingTableId, string name);

	Task<List<FilingTableField>> GetFilingTableFieldsAsync(Guid filingTableId, bool queryHeader);

	Task<List<FilingTableField>?> GetFilingTableFieldsAsync(Guid filingTableId, bool queryHeader, bool throwEx);

	void ClearFilingTableFieldsCache();

	Task<List<FilingTableField>> GetFilingTableFieldsAsync(string[] relativeFieldIds);

	Task<FilingTableField?> GetFilingTableFieldAsync(string id);

	Task<List<FilingTableTrigger>> GetFilingTableTriggersAsync(Guid filingTableId);

	Task SetFilingTableFieldsAsync(Guid filingTableId, List<FilingTableField> filingTableFields);

	Task SetFilingTableFieldsAsync(Guid filingTableId, List<FilingTableField> filingTableFields, bool deleteNotExists);

	Task SetFilingTableTriggersAsync(Guid filingTableId, List<FilingTableTrigger> filingTableTriggers);

	Task SetFilingTableCacheConfigAsync(Guid filingTableId, bool enableCache, int quantityLimit, int timeSpanLimit, TimeUnit timeSpanLimitUnit, string clearCache);

	Task SetFilingTableStorageConfigAsync(Guid filingTableId, bool enableClear, int retentionValue, TimeUnit retentionUnit, bool backupBeforeClear, string? backupPath);

	Task<List<Guid>> DeleteFilingTableAsync(Guid filingTableId);

	Task<List<Guid>> DeleteFilingTableAsync(FilingTable filingTable);

	Task<FilingTable> CreateReplicasAsync(Guid filingTableId, Guid? folderId = null);

	void FormulaExchange(List<FilingTableField> filingTableFields);

	void DeFormularExchange(List<FilingTableField> filingTableFields, bool removeBrackets);

	Task UpdateUniqueColumnAsync(Guid filingTableId, string? uniqueColumnId);

	Task InitFilingTableDataPipelines();

	Task ReleaseFilingTableDataPipelines();

	Task InitFilingTableStruct();

	Task InitSeedFilingTableStruct();
}
