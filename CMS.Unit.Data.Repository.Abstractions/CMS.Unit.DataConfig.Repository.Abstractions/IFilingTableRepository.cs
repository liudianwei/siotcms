using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.DataConfig.Models;

namespace CMS.Unit.DataConfig.Repository.Abstractions;

public interface IFilingTableRepository : IRepository<FilingTable>
{
	Task<List<FilingTable>> GetFilingTablesAsync(Guid folderId);

	Task<List<FilingTable>> GetFilingTablesAsync(IEnumerable<Guid> ids);

	Task<List<FilingTable>> GetFilingTablesFuzzyAsync(string tableName);

	Task<List<FilingTableField>> GetFilingTableFieldsAsync(Guid filingTableId);

	Task<List<FilingTableField>> GetFilingTableFieldsAsync(string[] relativeFieldIds);

	Task<FilingTableField?> GetFilingTableFieldAsync(string id);

	Task<List<FilingTableTrigger>> GetFilingTableTriggersAsync(Guid filingTableId);

	Task AddFilingTableFieldsAsync(List<FilingTableField> filingTableFields);

	Task AddFilingTableTriggersAsync(List<FilingTableTrigger> filingTableTriggers);

	Task UpdateFilingTableFieldsAsync(List<FilingTableField> filingTableFields);

	Task DeleleFilingTableFieldsAsync(List<FilingTableField> filingTableFields);

	Task DeleteFilingTableTriggersAsync(List<FilingTableTrigger> filingTableTriggers);

	long GetAllFilingTableCount();

	long GetAllFilingTableFieldCount(bool isCalculated = false);

	Task UpdateFilingTableTriggersAsync(List<FilingTableTrigger> filingTableTriggers);
}
