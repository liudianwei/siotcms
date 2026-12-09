using CMS.Framework.UnitOfWork;
using CMS.RuntimeDB;
using Microsoft.EntityFrameworkCore;

namespace CMS.RuntimeDb.UnitOfWork;

public class RuntimeDbUnitOfWork : UnitOfWorkBase
{
	private readonly RuntimeDbContext _dbContext;

	public RuntimeDbUnitOfWork(RuntimeDbContext dbContext)
		: base((DbContext)(object)dbContext)
	{
		_dbContext = dbContext;
	}
}
