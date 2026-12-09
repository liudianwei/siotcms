using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Base.Core;
using CMS.Unit.Base.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Base;

public class ShiftRepository<TDbContext> : RepositoryBase<Shift>, IShiftRepository, IRepository<Shift> where TDbContext : DbContext
{
	public ShiftRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
