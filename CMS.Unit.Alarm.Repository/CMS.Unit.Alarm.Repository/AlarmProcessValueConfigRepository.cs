using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Alarm.Abstractions.Repository;
using CMS.Unit.Alarm.Models;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Alarm.Repository;

public class AlarmProcessValueConfigRepository<TDbContext> : TimeRepositoryBase<AlarmProcessValueConfig>, IAlarmProcessValueConfigRepository, IRepository<AlarmProcessValueConfig> where TDbContext : DbContext
{
	public AlarmProcessValueConfigRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
