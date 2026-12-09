using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.RuntimeDB;
using CMS.RuntimeDb.Models.Entities;
using CMS.Unit.Authority.Repository.Abstracstions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Authority.Repository;

public class RoleRepository : RepositoryBase<CMSRole>, IRoleRepository, IRepository<CMSRole>
{
	private readonly RuntimeDbContext _dbContext;

	public RoleRepository(RuntimeDbContext dbContext)
		: base((DbContext)dbContext)
	{
		_dbContext = dbContext;
	}

	public async Task<bool> ExistIdAsync(Guid id)
	{
		return await _dbContext.Roles.AsNoTracking().AnyAsync((CMSRole l) => l.Id == id);
	}

	public async Task<bool> ExistNameAsync(string name)
	{
		return await _dbContext.Roles.AsNoTracking().AnyAsync((CMSRole l) => l.Name == name);
	}

	public async Task<bool> ExistNameAsync(string name, Guid id)
	{
		return await _dbContext.Roles.AsNoTracking().AnyAsync((CMSRole l) => l.Name == name && l.Id != id);
	}

	public async Task<int> GetMaxSortAsync(Guid? orgId = null)
	{
		CMSRole cMSRole = await (from l in _dbContext.Roles.AsNoTracking()
			where l.OrganizationId == orgId
			orderby l.Sort descending
			select l).FirstOrDefaultAsync();
		if (cMSRole == null)
		{
			return 1;
		}
		return cMSRole.Sort + 1;
	}

	public async Task UpdateAsync(CMSRole model, DateTime updateTime)
	{
		CMSRole cMSRole = await _dbContext.Roles.FindAsync(model.Id);
		if (cMSRole != null)
		{
			cMSRole.Name = model.Name;
			cMSRole.Remark = model.Remark;
			cMSRole.UpdateTime = updateTime;
			cMSRole.OrganizationId = model.OrganizationId;
			await _dbContext.SaveChangesAsync();
		}
	}

	public async Task<IEnumerable<CMSRole>> GetByOrganizationAsync(Guid orgId)
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync(from l in _dbContext.Roles.AsNoTracking()
			where l.OrganizationId == orgId
			orderby l.Sort
			select l);
	}

	public async Task<IEnumerable<CMSRole>> GetByOrganizationsAsync(IEnumerable<Guid> orgIds)
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync(from l in _dbContext.Roles.AsNoTracking()
			where l.OrganizationId != null && orgIds.Contains(l.OrganizationId.Value)
			select l);
	}
}
