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

public class RoleClaimRepository : RepositoryBase<CMSRoleClaim>, IRoleClaimRepository, IRepository<CMSRoleClaim>
{
	private readonly RuntimeDbContext _dbContext;

	public RoleClaimRepository(RuntimeDbContext dbContext)
		: base((DbContext)dbContext)
	{
		_dbContext = dbContext;
	}

	public async Task<IEnumerable<CMSRoleClaim>> GetByRoleIdAsync(Guid id)
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync(from l in _dbContext.RoleClaims.AsNoTracking()
			where l.RoleId == id
			select l);
	}

	public async Task<IEnumerable<CMSRoleClaim>> GetByRoleIdAsync(IEnumerable<Guid> ids)
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync(from l in _dbContext.RoleClaims.AsNoTracking()
			where ids.Contains(l.RoleId)
			select l);
	}

	public async Task<IEnumerable<CMSRoleClaim>> GetByRoleIdsAndClaimTypesAsync(IEnumerable<Guid> roleIds, IEnumerable<string> claimTypes)
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync(from l in _dbContext.RoleClaims.AsNoTracking()
			where roleIds.Contains(l.RoleId) && claimTypes.Contains(l.ClaimType)
			select l);
	}

	public async Task<IEnumerable<CMSRoleClaim>> GetByOtherRoleAsync(Guid id)
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync(from l in _dbContext.RoleClaims.AsNoTracking()
			where l.RoleId != id
			select l);
	}

	public async Task DeleteByRoleIdAsync(Guid id)
	{
		List<CMSRoleClaim> list = await EntityFrameworkQueryableExtensions.ToListAsync(from l in _dbContext.RoleClaims.AsNoTracking()
			where l.RoleId == id
			select l);
		if (list.Count > 0)
		{
			_dbContext.RoleClaims.RemoveRange(list);
			await _dbContext.SaveChangesAsync();
		}
	}

	public async Task UpdateAsync(IEnumerable<CMSRoleClaim> addList, IEnumerable<CMSRoleClaim> deleteList)
	{
		if (addList.Count() > 0 || deleteList.Count() > 0)
		{
			_dbContext.RoleClaims.RemoveRange(deleteList);
			await _dbContext.RoleClaims.AddRangeAsync(addList);
			await _dbContext.SaveChangesAsync();
		}
	}
}
