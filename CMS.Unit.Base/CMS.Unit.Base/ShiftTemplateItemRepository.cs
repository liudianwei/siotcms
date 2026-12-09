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

public class ShiftTemplateItemRepository<TDbContext> : RepositoryBase<ShiftTemplateItem>, IShiftTemplateItemRepository, IRepository<ShiftTemplateItem> where TDbContext : DbContext
{
	public ShiftTemplateItemRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public async Task<IEnumerable<ShiftTemplateItem>> GetByTemplateAsync(Guid templateId)
	{
		return await EntityFrameworkQueryableExtensions.ToArrayAsync(from x in AsQueryable().AsNoTracking()
			where x.TemplateId == templateId
			select x);
	}

	public async Task DeleteByTemplateAsync(Guid templateId)
	{
		ShiftTemplateItem[] entities = await EntityFrameworkQueryableExtensions.ToArrayAsync(from x in AsQueryable()
			where x.TemplateId == templateId
			select x);
		DbContext.Set<ShiftTemplateItem>().RemoveRange(entities);
		await DbContext.SaveChangesAsync();
	}
}
