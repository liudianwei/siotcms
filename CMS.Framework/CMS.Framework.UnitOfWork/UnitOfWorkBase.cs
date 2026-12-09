using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace CMS.Framework.UnitOfWork;

public class UnitOfWorkBase : IUnitOfWork
{
	private readonly DbContext _dbContext;

	public UnitOfWorkBase(DbContext dbContext)
	{
		_dbContext = dbContext;
	}

	public virtual void Begin()
	{
		if (_dbContext.Database.CurrentTransaction == null)
		{
			_dbContext.Database.BeginTransaction();
		}
	}

	public virtual async Task BeginAsync()
	{
		if (_dbContext.Database.CurrentTransaction == null)
		{
			await _dbContext.Database.BeginTransactionAsync();
		}
	}

	public virtual void Commit()
	{
		if (_dbContext.Database.CurrentTransaction != null)
		{
			_dbContext.Database.CommitTransaction();
		}
	}

	public virtual async Task CommitAsync()
	{
		if (_dbContext.Database.CurrentTransaction != null)
		{
			await _dbContext.Database.CommitTransactionAsync();
		}
	}

	public virtual void RollBack()
	{
		if (_dbContext.Database.CurrentTransaction != null)
		{
			_dbContext.Database.RollbackTransaction();
		}
	}

	public virtual async Task RollBackAsync()
	{
		if (_dbContext.Database.CurrentTransaction != null)
		{
			await _dbContext.Database.RollbackTransactionAsync();
		}
	}
}
