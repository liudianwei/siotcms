using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.DataConfig.Models;

namespace CMS.Unit.DataConfig.Repository.Abstractions;

public interface IAggregateTableRepository : IRepository<AggregateTable>
{
	Task<List<AggregateTable>> GetAggregateTablesAsync(Guid? folderId = null, Guid? relativeTableId = null);

	Task<List<AggregateTable>> GetAggregateTablesFuzzyAsync(string tableName);

	Task<List<AggregateTableField>> GetAggregateTableFieldsAsync(Guid aggregateTableId);

	Task<List<AggregateTableField>> GetAggregateTableFieldsAsync(string[] aggregateTableFieldIds);

	Task<AggregateTableField?> GetAggregateTableFieldAsync(string id);

	Task<List<AggregateTableFilter>> GetAggregateTableFiltersAsync(Guid aggregateTableId);

	Task<List<AggregateTableTrigger>> GetAggregateTableTriggersAsync(Guid aggregateTableId);

	Task AddAggregateTableFieldsAsync(List<AggregateTableField> aggregateTableFields);

	Task AddAggregateTableFiltersAsync(List<AggregateTableFilter> aggregateTableFilters);

	Task AddAggregateTableTriggersAsync(List<AggregateTableTrigger> aggregateTableTriggers);

	Task UpdateAggregateTableFieldsAsync(List<AggregateTableField> aggregateTableFields);

	Task DeleteAggregateTableFieldsAsync(List<AggregateTableField> aggregateTableFields);

	Task DeleteAggregateTableFiltersAsync(List<AggregateTableFilter> aggregateTableFilters);

	Task DeleteAggregateTableTriggersAsync(List<AggregateTableTrigger> aggregateTableTriggers);

	Task<List<MigratorFieldInfo>> GetFieldsById(Guid id);

	Task<bool> ExistRelativeFieldsAsync(string[] fieldIds);

	long GetAllAggregateTableCount();

	long GetAllAggregateTableFieldCount(bool isCalculated = false);

	long GetMultipleLanguageAggregateTableFieldCount();

	Task<List<AggregateTableField>> GetGroupedAggregateTableFieldsAsync();

	Task UpdateFilingTableTriggersAsync(List<AggregateTableTrigger> matchTableTrigger);
}
