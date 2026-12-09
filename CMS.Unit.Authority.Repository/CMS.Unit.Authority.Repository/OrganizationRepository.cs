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

public class OrganizationRepository : RepositoryBase<Organization>, IOrganizationRepository, IRepository<Organization>
{
	private readonly RuntimeDbContext _dbContext;

	public OrganizationRepository(RuntimeDbContext dbContext)
		: base((DbContext)dbContext)
	{
		_dbContext = dbContext;
	}

	public async Task<bool> ExistIdAsync(Guid id)
	{
		return await _dbContext.Organization.AsNoTracking().AnyAsync((Organization l) => l.Id == id);
	}

	public async Task<bool> ExistNameAsync(string name, Guid parentId)
	{
		return await _dbContext.Organization.AsNoTracking().AnyAsync((Organization l) => l.Name == name && l.ParentId == parentId);
	}

	public async Task<bool> ExistNameAsync(string name, Guid parentId, Guid id)
	{
		return await _dbContext.Organization.AsNoTracking().AnyAsync((Organization l) => l.Name == name && l.ParentId == parentId && l.Id != id);
	}

	public async Task<int> GetMaxSortAsync(Guid parentId)
	{
		Organization organization = await (from l in _dbContext.Organization.AsNoTracking()
			where l.ParentId == parentId
			orderby l.Sort descending
			select l).FirstOrDefaultAsync();
		if (organization == null)
		{
			return 1;
		}
		return organization.Sort + 1;
	}

	public async Task UpdateAsync(Organization model, DateTime updateTime)
	{
		Organization organization = await _dbContext.Organization.FindAsync(model.Id);
		if (organization != null)
		{
			organization.Name = model.Name;
			organization.RoleId = model.RoleId;
			organization.UpdateTime = updateTime;
			await _dbContext.SaveChangesAsync();
		}
	}

	public async Task DeleteAsync(IList<Organization> models)
	{
		_dbContext.Organization.RemoveRange(models);
		await _dbContext.SaveChangesAsync();
	}

	public async Task UpdateParentIdAsync(Guid id, Guid destinationId)
	{
		Organization organization = await _dbContext.Organization.FindAsync(id);
		if (organization != null)
		{
			organization.ParentId = destinationId;
			await _dbContext.SaveChangesAsync();
		}
	}
}
