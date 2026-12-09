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

public class OrganizationClaimRepository : RepositoryBase<OrganizationClaim>, IOrganizationClaimRepository, IRepository<OrganizationClaim>
{
	private readonly RuntimeDbContext _dbContext;

	public OrganizationClaimRepository(RuntimeDbContext dbContext)
		: base((DbContext)dbContext)
	{
		_dbContext = dbContext;
	}

	public async Task DeleteByOrganizationIdAsync(Guid orgId)
	{
		List<OrganizationClaim> list = await EntityFrameworkQueryableExtensions.ToListAsync(_dbContext.OrganizationClaim.Where((OrganizationClaim o) => o.OrganizationId == orgId));
		if (list.Any())
		{
			_dbContext.OrganizationClaim.RemoveRange(list);
			await _dbContext.SaveChangesAsync();
		}
	}

	public async Task DeleteByOrganizationIdsAsync(IEnumerable<Guid> orgIds)
	{
		List<OrganizationClaim> list = await EntityFrameworkQueryableExtensions.ToListAsync(_dbContext.OrganizationClaim.Where((OrganizationClaim o) => orgIds.Contains(o.OrganizationId)));
		if (list.Any())
		{
			_dbContext.OrganizationClaim.RemoveRange(list);
			await _dbContext.SaveChangesAsync();
		}
	}

	public async Task<IEnumerable<OrganizationClaim>> GetByOrganizationIdAsync(Guid orgId)
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync(from o in _dbContext.OrganizationClaim.AsNoTracking()
			where o.OrganizationId == orgId
			select o);
	}

	public async Task<IEnumerable<OrganizationClaim>> GetByOrganizationIdsAndClaimTypesAsync(IEnumerable<Guid> orgIds, IEnumerable<string> claimTypes)
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync(from o in _dbContext.OrganizationClaim.AsNoTracking()
			where orgIds.Contains(o.OrganizationId) && claimTypes.Contains(o.ClaimType)
			select o);
	}
}
