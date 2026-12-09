using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Base.Core;
using CMS.Unit.Base.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Base;

public class ShiftTemplateRepository<TDbContext> : TimeRepositoryBase<ShiftTemplate>, IShiftTemplateRepository, IRepository<ShiftTemplate> where TDbContext : DbContext
{
	public ShiftTemplateRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public async Task<int> GetMaxSortAsync()
	{
		return (await (from x in AsQueryable()
			orderby x.Sort descending
			select x).FirstOrDefaultAsync())?.Sort ?? 0;
	}

	public async Task<bool> IsNameExistsAsync(string name, Guid? excludeId = null)
	{
		IQueryable<ShiftTemplate> source = from x in AsQueryable()
			where x.Name == name
			select x;
		if (excludeId.HasValue)
		{
			source = source.Where((ShiftTemplate x) => x.Id != ((Guid?)excludeId).Value);
		}
		return await source.AnyAsync();
	}

	public override IEnumerable<ShiftTemplate> GetAll()
	{
		return (from x in DbContext.Set<ShiftTemplate>().AsNoTracking()
			orderby x.Sort
			select x).ToArray();
	}

	public override async Task<IEnumerable<ShiftTemplate>> GetAllAsync()
	{
		return await EntityFrameworkQueryableExtensions.ToArrayAsync(from x in DbContext.Set<ShiftTemplate>().AsNoTracking()
			orderby x.Sort
			select x);
	}
}
