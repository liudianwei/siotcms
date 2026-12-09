using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;
using CMS.Unit.DataConfig.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.DataConfig.Repository;

public class AggregateTableRepository<TDbContext> : RepositoryBase<AggregateTable>, IAggregateTableRepository, IRepository<AggregateTable> where TDbContext : DbContext
{
	public AggregateTableRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public override async Task<AggregateTable?> FindAsync(object primaryKey)
	{
		return await DbContext.Set<AggregateTable>().FindAsync(primaryKey);
	}

	public Task<List<AggregateTable>> GetAggregateTablesAsync(Guid? folderId = null, Guid? relativeTableId = null)
	{
		if (folderId.HasValue && relativeTableId.HasValue)
		{
			return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<AggregateTable>()
				where o.FolderId == ((Guid?)folderId).Value && o.RelativeTableId == relativeTableId
				select o);
		}
		if (folderId.HasValue)
		{
			return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<AggregateTable>()
				where o.FolderId == ((Guid?)folderId).Value
				select o);
		}
		if (relativeTableId.HasValue)
		{
			return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<AggregateTable>()
				where o.RelativeTableId == relativeTableId
				select o);
		}
		return EntityFrameworkQueryableExtensions.ToListAsync(DbContext.Set<AggregateTable>());
	}

	public Task<List<AggregateTable>> GetAggregateTablesFuzzyAsync(string tableName)
	{
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<AggregateTable>().AsNoTracking()
			where EF.Functions.Like(o.Name, $"{tableName}%")
			select o);
	}

	public Task<List<AggregateTableField>> GetAggregateTableFieldsAsync(Guid aggregateTableId)
	{
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<AggregateTableField>().AsNoTracking()
			where o.AggregateTableId == aggregateTableId
			select o);
	}

	public Task<List<AggregateTableField>> GetAggregateTableFieldsAsync(string[] aggregateTableFieldIds)
	{
		if (aggregateTableFieldIds == null)
		{
			return Task.FromResult(new List<AggregateTableField>());
		}
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<AggregateTableField>()
			where Enumerable.Contains(aggregateTableFieldIds, o.Id)
			select o);
	}

	public Task<AggregateTableField?> GetAggregateTableFieldAsync(string id)
	{
		return DbContext.Set<AggregateTableField>().FirstOrDefaultAsync((AggregateTableField o) => (o.Id ?? string.Empty) == id);
	}

	public Task<List<AggregateTableFilter>> GetAggregateTableFiltersAsync(Guid aggregateTableId)
	{
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<AggregateTableFilter>()
			where o.AggregateTableId == aggregateTableId
			select o);
	}

	public Task<List<AggregateTableTrigger>> GetAggregateTableTriggersAsync(Guid aggregateTableId)
	{
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<AggregateTableTrigger>()
			where o.AggregateTableId == aggregateTableId
			select o);
	}

	public async Task AddAggregateTableFieldsAsync(List<AggregateTableField> aggregateTableFields)
	{
		await DbContext.Set<AggregateTableField>().AddRangeAsync(aggregateTableFields);
		await DbContext.SaveChangesAsync();
	}

	public async Task AddAggregateTableFiltersAsync(List<AggregateTableFilter> aggregateTableFilters)
	{
		await DbContext.Set<AggregateTableFilter>().AddRangeAsync(aggregateTableFilters);
		await DbContext.SaveChangesAsync();
	}

	public async Task AddAggregateTableTriggersAsync(List<AggregateTableTrigger> aggregateTableTriggers)
	{
		await DbContext.Set<AggregateTableTrigger>().AddRangeAsync(aggregateTableTriggers);
		await DbContext.SaveChangesAsync();
	}

	public async Task UpdateAggregateTableFieldsAsync(List<AggregateTableField> aggregateTableFields)
	{
		DbContext.Set<AggregateTableField>().UpdateRange(aggregateTableFields);
		await DbContext.SaveChangesAsync();
	}

	public async Task<List<AggregateTableField>> GetGroupedAggregateTableFieldsAsync()
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync(from p in DbContext.Set<AggregateTableField>()
			where (int)p.GroupType == 1
			select p);
	}

	public async Task UpdateFilingTableTriggersAsync(List<AggregateTableTrigger> matchTableTrigger)
	{
		DbContext.Set<AggregateTableTrigger>().UpdateRange(matchTableTrigger);
		await DbContext.SaveChangesAsync();
	}

	public async Task DeleteAggregateTableFieldsAsync(List<AggregateTableField> aggregateTableFields)
	{
		DbContext.Set<AggregateTableField>().RemoveRange(aggregateTableFields);
		await DbContext.SaveChangesAsync();
	}

	public async Task DeleteAggregateTableFiltersAsync(List<AggregateTableFilter> aggregateTableFilters)
	{
		DbContext.Set<AggregateTableFilter>().RemoveRange(aggregateTableFilters);
		await DbContext.SaveChangesAsync();
	}

	public async Task DeleteAggregateTableTriggersAsync(List<AggregateTableTrigger> aggregateTableTriggers)
	{
		DbContext.Set<AggregateTableTrigger>().RemoveRange(aggregateTableTriggers);
		await DbContext.SaveChangesAsync();
	}

	public async Task<List<MigratorFieldInfo>> GetFieldsById(Guid id)
	{
		FilingTable filingTable = await DbContext.Set<FilingTable>().FirstOrDefaultAsync((FilingTable o) => o.Id == id);
		if (filingTable != null)
		{
			return (await EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<FilingTableField>()
				where o.FilingTableId == filingTable.Id
				select o)).Select((FilingTableField o) => new MigratorFieldInfo(o.Id, o.FieldName, o.FieldType, HandleType.Unknow)).ToList();
		}
		if (await FindAsync(id) != null)
		{
			return (await GetAggregateTableFieldsAsync(id)).Select((AggregateTableField o) => new MigratorFieldInfo(o.Id, o.FieldName, o.FieldType, string.IsNullOrEmpty(o.Formula) ? o.HandleType : HandleType.Unknow)).ToList();
		}
		return new List<MigratorFieldInfo>(0);
	}

	public Task<bool> ExistRelativeFieldsAsync(string[] fieldIds)
	{
		return DbContext.Set<AggregateTableField>().AnyAsync((AggregateTableField o) => Enumerable.Contains(fieldIds, o.RelativeFieldId));
	}

	public long GetAllAggregateTableCount()
	{
		return DbContext.Set<AggregateTable>().LongCount();
	}

	public long GetAllAggregateTableFieldCount(bool isCalculated = false)
	{
		if (isCalculated)
		{
			return DbContext.Set<AggregateTableField>().LongCount((AggregateTableField p) => !string.IsNullOrEmpty(p.Formula));
		}
		return DbContext.Set<AggregateTableField>().LongCount();
	}

	public long GetMultipleLanguageAggregateTableFieldCount()
	{
		return DbContext.Set<AggregateTableField>().LongCount((AggregateTableField p) => p.IsMultipleLanguage);
	}
}
