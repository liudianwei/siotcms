using CMS.Framework.UnitOfWork;

namespace CMS.ConfigDb.UnitOfWork;

public class ConfigDbUnitOfWork : UnitOfWorkBase
{
	private readonly ConfigDbContext _dbContext;

	public ConfigDbUnitOfWork(ConfigDbContext dbContext)
		: base(dbContext)
	{
		_dbContext = dbContext;
	}
}
