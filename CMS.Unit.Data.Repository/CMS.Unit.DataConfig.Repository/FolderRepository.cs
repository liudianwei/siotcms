using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.DataConfig.Repository;

public class FolderRepository<TDbContext> : RepositoryBase<Folder>, IFolderRepository, IRepository<Folder> where TDbContext : DbContext
{
	public FolderRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public override async Task<Folder?> FindAsync(object primaryKey)
	{
		return await DbContext.Set<Folder>().FindAsync(primaryKey);
	}

	public Task<List<Folder>> FindChildrenAsync(Guid parentId)
	{
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<Folder>()
			where o.ParentId == parentId
			select o);
	}

	public Task<List<Folder>> GetFoldersFuzzyAsync(string folderName)
	{
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<Folder>()
			where EF.Functions.Like(o.Name, $"{folderName}%")
			select o);
	}
}
