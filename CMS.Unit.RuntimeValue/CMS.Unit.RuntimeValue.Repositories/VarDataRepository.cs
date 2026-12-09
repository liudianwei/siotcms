using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.RuntimeValue.Repositories;

public class VarDataRepository<TDbContext> : TimeRepositoryBase<VarData>, IVarDataRepository, IRepository<VarData> where TDbContext : DbContext
{
	private readonly TDbContext _dbContext;

	public VarDataRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
		_dbContext = dbContext;
	}

	public ValueTask<VarData?> GetByIdAsync(int id)
	{
		return DbContext.Set<VarData>().FindAsync(id);
	}

	public async ValueTask<Dictionary<int, VarData?>> GetByIdsAsync(int[] ids)
	{
		Dictionary<int, VarData> result = ids.ToDictionary((int id) => id, (int id) => (VarData)null);
		foreach (VarData item in await EntityFrameworkQueryableExtensions.ToListAsync(from x in DbContext.Set<VarData>()
			where Enumerable.Contains(ids, x.Id)
			select x))
		{
			result[item.Id] = item;
		}
		return result;
	}
}
