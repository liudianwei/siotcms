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

public class UserRoleRepository : RepositoryBase<CMSUserRole>, IUserRoleRepository, IRepository<CMSUserRole>
{
	private readonly RuntimeDbContext _dbContext;

	public UserRoleRepository(RuntimeDbContext dbContext)
		: base((DbContext)dbContext)
	{
		_dbContext = dbContext;
	}

	public async Task DeleleByRoleIdAsync(Guid id)
	{
		List<CMSUserRole> list = await EntityFrameworkQueryableExtensions.ToListAsync(from l in _dbContext.UserRoles.AsNoTracking()
			where l.RoleId == id
			select l);
		if (list.Count > 0)
		{
			_dbContext.UserRoles.RemoveRange(list);
			await _dbContext.SaveChangesAsync();
		}
	}

	public async Task DeleleByUserIdAsync(Guid id)
	{
		List<CMSUserRole> list = await EntityFrameworkQueryableExtensions.ToListAsync(from l in _dbContext.UserRoles.AsNoTracking()
			where l.UserId == id
			select l);
		if (list.Count > 0)
		{
			_dbContext.UserRoles.RemoveRange(list);
			await _dbContext.SaveChangesAsync();
		}
	}

	public async Task<IEnumerable<CMSUserRole>> GetByUserIdAsync(Guid id)
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync(from l in _dbContext.UserRoles.AsNoTracking()
			where l.UserId == id
			select l);
	}

	public async Task UpdateAsync(IEnumerable<CMSUserRole> addList, IEnumerable<CMSUserRole> deleteList)
	{
		if (addList.Count() > 0 || deleteList.Count() > 0)
		{
			_dbContext.UserRoles.RemoveRange(deleteList);
			await _dbContext.UserRoles.AddRangeAsync(addList);
			await _dbContext.SaveChangesAsync();
		}
	}

	public async Task AddAsync(IEnumerable<CMSUserRole> list)
	{
		await _dbContext.UserRoles.AddRangeAsync(list);
		await _dbContext.SaveChangesAsync();
	}
}
