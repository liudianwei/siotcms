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

public class PasswordHistoryRepository : RepositoryBase<PasswordHistory>, IPasswordHistoryRepository, IRepository<PasswordHistory>
{
	private readonly RuntimeDbContext _dbContext;

	public PasswordHistoryRepository(RuntimeDbContext dbContext)
		: base((DbContext)dbContext)
	{
		_dbContext = dbContext;
	}

	public async Task<List<PasswordHistory>> GetLatestListAsync(Guid userId, int count)
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync((from l in _dbContext.PasswordHistory
			where l.UserId == userId
			orderby l.UpdateTime descending
			select l).Take(count));
	}

	public async Task DeleteByUserAsync(Guid userId)
	{
		List<PasswordHistory> list = await EntityFrameworkQueryableExtensions.ToListAsync(_dbContext.PasswordHistory.Where((PasswordHistory l) => l.UserId == userId));
		if (list.Count > 0)
		{
			_dbContext.PasswordHistory.RemoveRange(list);
			await _dbContext.SaveChangesAsync();
		}
	}
}
