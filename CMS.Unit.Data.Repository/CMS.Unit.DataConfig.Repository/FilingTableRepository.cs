using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Alarm.Models;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.DataConfig.Repository;

public class FilingTableRepository<TDbContext> : RepositoryBase<FilingTable>, IFilingTableRepository, IRepository<FilingTable> where TDbContext : DbContext
{
	public FilingTableRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public override async Task<FilingTable?> FindAsync(object primaryKey)
	{
		return await DbContext.Set<FilingTable>().FindAsync(primaryKey);
	}

	public Task<List<FilingTable>> GetFilingTablesAsync(Guid folderId)
	{
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<FilingTable>()
			where o.FolderId == folderId
			select o);
	}

	public Task<List<FilingTable>> GetFilingTablesAsync(IEnumerable<Guid> ids)
	{
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<FilingTable>()
			where ids.Contains(o.Id)
			select o);
	}

	public Task<List<FilingTable>> GetFilingTablesFuzzyAsync(string tableName)
	{
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<FilingTable>()
			where o.Name.StartsWith(tableName)
			select o);
	}

	public Task<List<FilingTableField>> GetFilingTableFieldsAsync(Guid filingTableId)
	{
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<FilingTableField>()
			where o.FilingTableId == filingTableId
			select o);
	}

	public Task<List<FilingTableField>> GetFilingTableFieldsAsync(string[] relativeFieldIds)
	{
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<FilingTableField>()
			where Enumerable.Contains(relativeFieldIds, o.Id)
			select o);
	}

	public Task<FilingTableField?> GetFilingTableFieldAsync(string id)
	{
		return DbContext.Set<FilingTableField>().FirstOrDefaultAsync((FilingTableField o) => !string.IsNullOrWhiteSpace(o.Id) && o.Id == id);
	}

	public Task<List<FilingTableTrigger>> GetFilingTableTriggersAsync(Guid filingTableId)
	{
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<FilingTableTrigger>()
			where o.FilingTableId == filingTableId
			select o);
	}

	public async Task AddFilingTableFieldsAsync(List<FilingTableField> filingTableFields)
	{
		await DbContext.Set<FilingTableField>().AddRangeAsync(filingTableFields);
		await DbContext.SaveChangesAsync();
	}

	public async Task AddFilingTableTriggersAsync(List<FilingTableTrigger> filingTableTriggers)
	{
		await DbContext.Set<FilingTableTrigger>().AddRangeAsync(filingTableTriggers);
		await DbContext.SaveChangesAsync();
	}

	public async Task UpdateFilingTableFieldsAsync(List<FilingTableField> filingTableFields)
	{
		DbContext.Set<FilingTableField>().UpdateRange(filingTableFields);
		await DbContext.SaveChangesAsync();
	}

	public async Task UpdateFilingTableTriggersAsync(List<FilingTableTrigger> filingTableTriggers)
	{
		DbContext.Set<FilingTableTrigger>().UpdateRange(filingTableTriggers);
		await DbContext.SaveChangesAsync();
	}

	public async Task DeleleFilingTableFieldsAsync(List<FilingTableField> filingTableFields)
	{
		DbContext.Set<FilingTableField>().RemoveRange(filingTableFields);
		await DbContext.SaveChangesAsync();
	}

	public async Task DeleteFilingTableTriggersAsync(List<FilingTableTrigger> filingTableTriggers)
	{
		DbContext.Set<FilingTableTrigger>().RemoveRange(filingTableTriggers);
		await DbContext.SaveChangesAsync();
	}

	public long GetAllFilingTableCount()
	{
		List<Guid> alarmTableIds = new List<Guid>
		{
			AlarmTableConst.AlarmRealtimeTableID,
			AlarmTableConst.AlarmHistoryTableID
		};
		return (from p in DbContext.Set<FilingTable>()
			where !alarmTableIds.Contains(p.Id)
			select p).LongCount();
	}

	public long GetAllFilingTableFieldCount(bool isCalculated = false)
	{
		List<Guid> alarmTableIds = new List<Guid>
		{
			AlarmTableConst.AlarmRealtimeTableID,
			AlarmTableConst.AlarmHistoryTableID
		};
		IQueryable<FilingTableField> source = from p in DbContext.Set<FilingTableField>()
			where !alarmTableIds.Contains(p.FilingTableId)
			select p;
		if (isCalculated)
		{
			return source.LongCount((FilingTableField p) => !string.IsNullOrEmpty(p.Formula));
		}
		return source.LongCount();
	}
}
