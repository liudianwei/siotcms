using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Alarm.Abstractions.Repository;
using CMS.Unit.Alarm.Models;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Alarm.Repository;

public class AlarmPointProcessValueRepository<TDbContext> : RepositoryBase<AlarmPointProcessValue>, IAlarmPointProcessValueRepository, IRepository<AlarmPointProcessValue> where TDbContext : DbContext
{
	public AlarmPointProcessValueRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
